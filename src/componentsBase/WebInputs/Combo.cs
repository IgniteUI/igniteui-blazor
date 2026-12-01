using System.Globalization;
using System.Text.Json;
using Microsoft.AspNetCore.Components;

namespace IgniteUI.Blazor.Controls
{
    public partial class IgbCombo<TValue, TItem>
    {
        // The combo exposes RenderFragment templates (ItemTemplate / GroupHeaderTemplate)
        // that are hosted client-side through an <igc-lite-template-content> element. That
        // hosting routes back into the Blazor renderer via AdjustDynamicContent, which
        // requires the DynamicContentHolder to be present. Like the grid and charts, the
        // combo therefore needs dynamic content enabled so the holder is created.
        private protected override bool NeedsDynamicContent
        {
            get
            {
                return true;
            }
        }

        // The client keeps selected items of a replaced Data and names them by their old uuid, which
        // .NET drops with the data. Old items stay here by uuid: all until the next replacement
        // (a selection can still be in flight), then only the selected and pending ones.
        private readonly Dictionary<Guid, TItem> _retainedItems = new();
        private System.Reflection.PropertyInfo? _valueKeyProperty;
        // Remote mode without an application Change handler: the combo handles Change itself and
        // keeps the selection here, not in Value, so a one-way Value is not seen as changed.
        private bool _followsChange;
        private TValue[]? _followedValue;
        // Confirm mode: the pending selection, which is not in Value, from PendingChange.
        private bool _followsPending;
        private TValue[]? _pendingValue;

        private bool FollowsSelection => _followsChange && _change == null && _valueChanged == null;

        /// <inheritdoc />
        protected override void OnParametersSet()
        {
            base.OnParametersSet();
            // A PendingChangeScript is left alone.
            if (SelectionCommit == ComboSelectionCommit.Confirm && !_followsPending && _pendingChange == null && _pendingChangeScript == null)
            {
                PendingChange = new EventCallback<IgbComboChangeEventArgs<TValue, TItem>>(null, (Action<IgbComboChangeEventArgs<TValue, TItem>>)(_ => { }));
                _pendingChange = null;
                _followsPending = true;
            }
#pragma warning disable IGB0001 // The experimental remote data API, which the combo reads itself here.
            var remote = FilteringOptions?.Mode == ComboFilteringMode.Remote;
#pragma warning restore IGB0001
            if (!remote)
            {
                return;
            }
            // Remote data returns new instances, so items need a key to stay selected.
            if (string.IsNullOrEmpty(ValueKey) && !typeof(TItem).IsValueType && typeof(TItem) != typeof(string) && typeof(TItem) != typeof(object))
            {
                throw new InvalidOperationException(
                    $"{GetType()} requires {nameof(ValueKey)} when {nameof(FilteringOptions)}.Mode is {nameof(ComboFilteringMode.Remote)}.");
            }
            // Retention needs the selection. A ChangeScript is left alone.
            if (!_followsChange && _change == null && _valueChanged == null && _changeScript == null)
            {
                EnsureChangeHandled();
                _followsChange = true;
            }
        }

        private void RetainItems(IEnumerable<TItem>? oldData, IEnumerable<TItem>? newData)
        {
            var manager = DataSourceManager;
            if (manager == null || oldData == null || ReferenceEquals(oldData, newData))
            {
                return;
            }
            // Without Change, the selection is not known.
            if (_change == null && _valueChanged == null && !_followsChange)
            {
                _retainedItems.Clear();
                return;
            }
            PruneRetainedItems();
            foreach (var item in oldData)
            {
                // Primitive items cross by value, not as uuid refs, so they need no mapping.
                if (item is null || Type.GetTypeCode(item.GetType()) != TypeCode.Object)
                {
                    continue;
                }
                var id = manager.FindItemId(item);
                if (id != Guid.Empty)
                {
                    _retainedItems[id] = item;
                }
            }
        }

        // Drops the retained items whose value is not selected or pending.
        private void PruneRetainedItems()
        {
            if (_retainedItems.Count == 0)
            {
                return;
            }
            var selected = (_value ?? [])
                .Concat(_pendingValue ?? [])
                .Concat(FollowsSelection ? _followedValue ?? [] : [])
                .Where(value => value is not null).Select(value => Comparable(value!)).ToHashSet();
            foreach (var id in _retainedItems.Where(entry => ValueOf(entry.Value) is not { } value || !selected.Contains(value)).Select(entry => entry.Key).ToList())
            {
                _retainedItems.Remove(id);
            }
        }

        private protected override object? FindRetainedItem(Guid id)
        {
            return _retainedItems.TryGetValue(id, out var item) ? item : null;
        }

        // The value that selects an item: its ValueKey property, or the item without a ValueKey.
        private object? ValueOf(TItem item)
        {
            var valueKey = ValueKey;
            if (string.IsNullOrEmpty(valueKey))
            {
                return item;
            }
            if (_valueKeyProperty?.Name != valueKey)
            {
                _valueKeyProperty = typeof(TItem).GetProperty(valueKey);
            }
            var value = _valueKeyProperty?.GetValue(item);
            return value == null ? null : Comparable(value);
        }

        // Numbers compare as doubles, so that the int of a property matches a combo of long values.
        private static object Comparable(object value)
        {
            return value is decimal || (value.GetType().IsPrimitive && value is not (bool or char))
                ? Convert.ToDouble(value, CultureInfo.InvariantCulture)
                : value;
        }

        // The web component calls the item template with a plain { item } context and the group
        // header template with { key, item }, which arrive here as property bags whose entries
        // are still unresolved.
        private protected override object? ConvertTemplateContext(string? templateId, object? context)
        {
            if (context is not Dictionary<string, object?> args)
            {
                return base.ConvertTemplateContext(templateId, context);
            }

            if (templateId != null && templateId == _groupHeaderTemplateTemplateId)
            {
                // The web component gives the group value as key; "Other" stands for the items
                // without a value in the GroupKey field. Its deprecated synthetic item is ignored.
                return new IgbComboGroupHeaderContext
                {
                    Key = args.TryGetValue("key", out var keyValue) ? ToKey(ConvertReturnValue(keyValue)) : null,
                };
            }

            if (templateId != null && templateId == _itemTemplateTemplateId && args.TryGetValue("item", out var item))
            {
                // A data item crosses as a uuid ref; resolve it against the combo's data source.
                // Primitive items cross by value instead, so coerce those to TItem. Anything that is
                // still no TItem becomes null, which the template content never renders.
                return ToItem(ConvertReturnValue(item)) is TItem typed ? typed : null;
            }

            return base.ConvertTemplateContext(templateId, context);
        }

        private static object? ToKey(object? key)
        {
            if (key is JsonElement { ValueKind: JsonValueKind.True or JsonValueKind.False } boolKey)
            {
                return boolKey.GetBoolean();
            }
            if (key is JsonElement { ValueKind: JsonValueKind.Null })
            {
                return null;
            }
            return key;
        }

        private static object? ToItem(object? value)
        {
            if (value == null || value is TItem)
            {
                return value;
            }
            if (value is JsonElement { ValueKind: JsonValueKind.True or JsonValueKind.False } boolValue)
            {
                value = boolValue.GetBoolean();
            }
            var target = Nullable.GetUnderlyingType(typeof(TItem)) ?? typeof(TItem);
            if (value is IConvertible && typeof(IConvertible).IsAssignableFrom(target) && !target.IsEnum)
            {
                try
                {
                    return Convert.ChangeType(value, target, CultureInfo.InvariantCulture);
                }
                catch (Exception e) when (e is InvalidCastException or FormatException or OverflowException)
                {
                    return null;
                }
            }
            return value;
        }
    }
}
