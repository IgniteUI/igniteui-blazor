using System.Globalization;
using Microsoft.AspNetCore.Components;

namespace IgniteUI.Blazor.Controls
{
    /// <summary>
    /// Groups a series of <see cref="IgbToggleButton"/> components together, exposing features
    /// such as layout and selection.
    /// </summary>
    /// <typeparam name="TValue">The type of <see cref="Value"/>: the type of the buttons' values (<c>string</c>, <c>char</c>, <c>bool</c>, an enum or a numeric type, or a nullable form) in the single selection modes, an array of it in <see cref="ButtonGroupSelection.Multiple"/>.</typeparam>
    public partial class IgbButtonGroup<TValue> : IgbComponentBase
    {
        /// <inheritdoc />
        internal override string RendererType { get { return "WebButtonGroup"; } }

        private static readonly bool isArray = typeof(TValue).IsArray;

        // The type of one button's value, without the array or the nullable around it.
        private static readonly Type itemType = UnderlyingItemType();

        // A value type that cannot hold an empty selection.
        private static readonly bool isNonNullableValueType = typeof(TValue).IsValueType && Nullable.GetUnderlyingType(typeof(TValue)) == null;

        /// <summary>Constructs a button group for a supported TValue.</summary>
        public IgbButtonGroup()
        {
            // nint and nuint are primitive, but a string does not convert to them.
            var isPrimitive = itemType.IsPrimitive && itemType != typeof(nint) && itemType != typeof(nuint);
            if (itemType != typeof(string) && !itemType.IsEnum && !isPrimitive && itemType != typeof(decimal))
            {
                throw new InvalidOperationException($"Unsupported {GetType()} type param '{typeof(TValue)}'.");
            }
        }

        /// <inheritdoc />
        protected override void EnsureModulesLoaded()
        {
            if (!IgbButtonGroupModule.IsLoadRequested(IgBlazor))
            {
                IgbButtonGroupModule.Register(IgBlazor);
            }
        }

        /// <inheritdoc />
        private protected override bool UseDirectRender
        {
            get
            {
                return true;
            }
        }

        /// <inheritdoc />
        private protected override string DirectRenderElementName
        {
            get
            {
                return "igc-button-group";
            }
        }

        /// <inheritdoc />
        private protected override ControlEventBehavior DefaultEventBehavior
        {
            get { return ControlEventBehavior.Immediate; }
        }

        private bool _disabled = false;

        /// <summary>
        /// Disables all buttons inside the group.
        /// </summary>
        [Parameter]
        public bool Disabled
        {
            get { return this._disabled; }
            set
            {
                if (this._disabled != value || !IsPropDirty("Disabled"))
                {
                    MarkPropDirty("Disabled");
                }
                this._disabled = value;

            }
        }
        private ContentOrientation _alignment = ContentOrientation.Horizontal;

        /// <summary>
        /// Sets the orientation of the buttons in the group.
        /// </summary>
        [Parameter]
        public ContentOrientation Alignment
        {
            get { return this._alignment; }
            set
            {
                if (this._alignment != value || !IsPropDirty("Alignment"))
                {
                    MarkPropDirty("Alignment");
                }
                this._alignment = value;

            }
        }
        private ButtonGroupSelection _selection = ButtonGroupSelection.Single;

        /// <summary>
        /// Controls the mode of selection for the button group.
        /// </summary>
        [Parameter]
        public ButtonGroupSelection Selection
        {
            get { return this._selection; }
            set
            {
                if (this._selection != value || !IsPropDirty("Selection"))
                {
                    MarkPropDirty("Selection");
                }
                this._selection = value;

            }
        }
        private string[] _selectedItems = Array.Empty<string>();

        /// <summary>
        /// Gets or sets the values of the currently selected buttons.
        /// </summary>
        [Obsolete("Use Value instead.")]
        [Parameter]
        public string[] SelectedItems
        {
            get { return this._selectedItems; }
            set
            {
                if (this._selectedItems != value || !IsPropDirty("SelectedItems"))
                {
                    MarkPropDirty("SelectedItems");
                }
                this._selectedItems = value;

            }
        }

        private TValue? _value;

        // The selected buttons' values as the client holds them.
        private string[] _items = [];

        /// <summary>
        /// Gets or sets the selection: the selected button's value in the <see cref="ButtonGroupSelection.Single"/> and
        /// <see cref="ButtonGroupSelection.SingleRequired"/> modes, an array of the selected buttons' values in the
        /// <see cref="ButtonGroupSelection.Multiple"/> mode.
        /// </summary>
        /// <remarks>
        /// Bind it with <c>@bind-Value</c>. <typeparamref name="TValue"/> must fit the <see cref="Selection"/> mode.
        /// Each change assigns a new value, so a bound array is replaced, not modified.
        /// <para>
        /// With no button selected an array is empty and a single value is the default of <typeparamref name="TValue"/>. In the
        /// <see cref="ButtonGroupSelection.Single"/> mode bind a nullable <typeparamref name="TValue"/>; use
        /// <see cref="ButtonGroupSelection.SingleRequired"/> for a non-nullable one.
        /// </para>
        /// <para>
        /// Requires a unique <see cref="IgbToggleButton.Value"/> on every button. Set the initial selection here, not
        /// through the buttons' <see cref="IgbToggleButton.Selected"/>.
        /// </para>
        /// <para>Changing <see cref="Selection"/> after the first render clears the selection without updating a bound value.</para>
        /// </remarks>
        [Parameter]
        [WCWidgetMemberName("SelectedItems")]
        public TValue? Value
        {
            get { return this._value; }
            set
            {
                var items = ToItems(value);
                if (!this._items.SequenceEqual(items) || !IsPropDirty("Value"))
                {
                    MarkPropDirty("Value");
                }
                this._items = items;
                this._value = value;
            }
        }

        private EventCallback<TValue?>? _valueChanged = null;

        /// <summary>
        /// Emitted when the user changes the selection.
        /// Enables two-way binding through <c>@bind-Value</c>.
        /// </summary>
        /// <remarks>Programmatic changes do not raise it.</remarks>
        [Parameter]
        public EventCallback<TValue?> ValueChanged
        {
            get
            {
                return this._valueChanged != null ? this._valueChanged.Value : EventCallback<TValue?>.Empty;
            }
            set
            {
                if (value.HasHandler())
                {
                    if (!value.EqualsCompat(_valueChanged))
                    {
                        this.EnsureSelectHandled();
                        this.EnsureDeselectHandled();

                        _valueChanged = value;
                    }
                }
                else
                {
                    _valueChanged = null;
                }
            }
        }

        /// <inheritdoc />
        protected override void OnParametersSet()
        {
            base.OnParametersSet();

            // The mode decides the kind of Value, once Value is bound or set.
            if (this._valueChanged == null && !IsPropDirty("Value"))
            {
                return;
            }
            if (this._selection == ButtonGroupSelection.Multiple)
            {
                if (!isArray)
                {
                    throw new InvalidOperationException($"{nameof(IgbButtonGroup<TValue>)}: {nameof(Value)} must be an array in the {nameof(ButtonGroupSelection.Multiple)} selection mode.");
                }
            }
            else if (isArray)
            {
                throw new InvalidOperationException($"{nameof(IgbButtonGroup<TValue>)}: {nameof(Value)} must be a single value in the {this._selection} selection mode.");
            }
            else if (this._selection == ButtonGroupSelection.Single && this._valueChanged != null && isNonNullableValueType)
            {
                throw new InvalidOperationException($"{nameof(IgbButtonGroup<TValue>)}: a bound {nameof(Value)} must be nullable in the {nameof(ButtonGroupSelection.Single)} selection mode; use a nullable {nameof(TValue)} or the {nameof(ButtonGroupSelection.SingleRequired)} mode.");
            }
        }

        private string? _selectRef = null;
        private string? _selectScript = null;

        /// <summary>
        /// Name of a client-side function that handles the <see cref="Select"/> event in the browser instead.
        /// </summary>
        /// <remarks>
        /// Register the function on the client like<br/>
        /// <c>import { registerScript } from './_content/IgniteUI.Blazor/api.js';</c><br/>
        /// <c>registerScript("MyHandler", (args) => { })</c>.
        /// </remarks>
        [Parameter]
        public string? SelectScript
        {

            set
            {
                if (value != this._selectScript)
                {
                    this._selectScript = value;
                    this.OnRefChanged("Select", null, value, true, false, (string refName, object? oldValue, object? newValue) =>
                    {
                        this._selectRef = refName;
                        this.MarkPropDirty("SelectRef");
                    });
                }
            }
            get
            {
                return this._selectScript;
            }
        }

        private EventCallback<IgbComponentValueChangedEventArgs>? _select = null;

        /// <summary>
        /// Emitted when a button is selected through user interaction.
        /// </summary>
        [Parameter]
        public EventCallback<IgbComponentValueChangedEventArgs> Select
        {
            get
            {
                return this._select != null ? this._select.Value : EventCallback<IgbComponentValueChangedEventArgs>.Empty;
            }
            set
            {
                if (value.HasHandler())
                {
                    if (!value.EqualsCompat(_select))
                    {
                        _select = value;
                        this.SetHandler<IgbComponentValueChangedEventArgs>(this.RendererName, "Select", value, this.OnSelect);
                        this.OnRefChanged("Select", null, "event:::Select", true, false, (refName, oldValue, newValue) =>
                        {
                            this._selectRef = refName;
                            this.MarkPropDirty("SelectRef");
                        });
                    }
                }
                else
                {
                    _select = null;
                    this.SetHandler<IgbComponentValueChangedEventArgs>(this.RendererName, "Select", null);
                    this.OnRefChanged("Select", null, null, true, false, (refName, oldValue, newValue) =>
                    {
                        this._selectRef = null;
                        this.MarkPropDirty("SelectRef");
                    });
                }
            }
        }
        internal void EnsureSelectHandled()
        {
            if (EventCallback<IgbComponentValueChangedEventArgs>.Empty.Equals(this.Select))
            {
                this.Select = new EventCallback<IgbComponentValueChangedEventArgs>(null, (Action<IgbComponentValueChangedEventArgs>)((e) => { }));
                this._select = null;
            }
        }

        private string? _deselectRef = null;
        private string? _deselectScript = null;

        /// <summary>
        /// Name of a client-side function that handles the <see cref="Deselect"/> event in the browser instead.
        /// </summary>
        /// <remarks>
        /// Register the function on the client like<br/>
        /// <c>import { registerScript } from './_content/IgniteUI.Blazor/api.js';</c><br/>
        /// <c>registerScript("MyHandler", (args) => { })</c>.
        /// </remarks>
        [Parameter]
        public string? DeselectScript
        {

            set
            {
                if (value != this._deselectScript)
                {
                    this._deselectScript = value;
                    this.OnRefChanged("Deselect", null, value, true, false, (string refName, object? oldValue, object? newValue) =>
                    {
                        this._deselectRef = refName;
                        this.MarkPropDirty("DeselectRef");
                    });
                }
            }
            get
            {
                return this._deselectScript;
            }
        }

        private EventCallback<IgbComponentValueChangedEventArgs>? _deselect = null;

        /// <summary>
        /// Emitted when a button is deselected through user interaction.
        /// </summary>
        [Parameter]
        public EventCallback<IgbComponentValueChangedEventArgs> Deselect
        {
            get
            {
                return this._deselect != null ? this._deselect.Value : EventCallback<IgbComponentValueChangedEventArgs>.Empty;
            }
            set
            {
                if (value.HasHandler())
                {
                    if (!value.EqualsCompat(_deselect))
                    {
                        _deselect = value;
                        this.SetHandler<IgbComponentValueChangedEventArgs>(this.RendererName, "Deselect", value, this.OnDeselect);
                        this.OnRefChanged("Deselect", null, "event:::Deselect", true, false, (refName, oldValue, newValue) =>
                        {
                            this._deselectRef = refName;
                            this.MarkPropDirty("DeselectRef");
                        });
                    }
                }
                else
                {
                    _deselect = null;
                    this.SetHandler<IgbComponentValueChangedEventArgs>(this.RendererName, "Deselect", null);
                    this.OnRefChanged("Deselect", null, null, true, false, (refName, oldValue, newValue) =>
                    {
                        this._deselectRef = null;
                        this.MarkPropDirty("DeselectRef");
                    });
                }
            }
        }
        internal void EnsureDeselectHandled()
        {
            if (EventCallback<IgbComponentValueChangedEventArgs>.Empty.Equals(this.Deselect))
            {
                this.Deselect = new EventCallback<IgbComponentValueChangedEventArgs>(null, (Action<IgbComponentValueChangedEventArgs>)((e) => { }));
                this._deselect = null;
            }
        }

        // Counts the Select events, so a Deselect waiting to be applied can tell whether one followed it.
        private int _selects = 0;

        private void OnSelect(IgbComponentValueChangedEventArgs args)
        {
            // A button without a value has nothing to report.
            if (this._valueChanged == null || string.IsNullOrEmpty(args.Detail))
            {
                return;
            }
            this._selects++;

            if (this._selection != ButtonGroupSelection.Multiple)
            {
                this.ApplySelection([args.Detail]);
            }
            else if (!this._items.Contains(args.Detail))
            {
                this.ApplySelection([.. this._items, args.Detail]);
            }
        }

        private void OnDeselect(IgbComponentValueChangedEventArgs args)
        {
            if (this._valueChanged == null || string.IsNullOrEmpty(args.Detail))
            {
                return;
            }

            // SingleRequired deselects a button only on the way to another, whose Select carries the change.
            if (this._selection == ButtonGroupSelection.Multiple)
            {
                this.ApplySelection([.. this._items.Except([args.Detail])]);
            }
            else if (this._selection == ButtonGroupSelection.Single)
            {
                ObserveHandlerTask(this.DeselectUnlessSelectFollowsAsync(args.Detail));
            }
        }

        private async Task DeselectUnlessSelectFollowsAsync(string item)
        {
            // Single mode raises Deselect alone for a toggle-off, but Deselect then Select for a switch, both before the
            // client answers a call. Once it answers, a Select that followed has been counted and the Deselect is dropped.
            var selects = this._selects;
            await this.InvokeMethod("p:Selection", [], []);
            if (selects == this._selects)
            {
                this.ApplySelection([.. this._items.Except([item])]);
            }
        }

        /// <summary>Adopts a selection reduced from the events and reports it, when it differs from the current one.</summary>
        private void ApplySelection(string[] items)
        {
            if (this._items.SequenceEqual(items))
            {
                return;
            }
            var previous = this._items;
            // Rendered as the client shows it, so a selection that is then not adopted is a change to send back.
            this._items = items;
            MarkPropDirty("Value");
            OnPropertyPropagatedOut(RendererName, "Value");
            StateHasChanged();
            try
            {
                this._value = FromItems(items);
            }
            catch
            {
                this._items = previous;
                MarkPropDirty("Value");
                StateHasChanged();
                throw;
            }

            ObserveHandlerTask(this.ValueChanged.InvokeAsync(this._value));
        }

        private static Type UnderlyingItemType()
        {
            var type = isArray ? typeof(TValue).GetElementType()! : typeof(TValue);
            return Nullable.GetUnderlyingType(type) ?? type;
        }

        private static string[] ToItems(TValue? value)
        {
            if (value is null)
            {
                return [];
            }
            if (value is Array array)
            {
                return [.. array.Cast<object?>().Where(item => item is not null).Select(item => GenericValueToString(item) ?? string.Empty)];
            }
            return [GenericValueToString(value) ?? string.Empty];
        }

        private static TValue? FromItems(string[] items)
        {
            if (!isArray)
            {
                return items.Length == 0 ? default : (TValue)ParseItem(items[0]);
            }
            var array = Array.CreateInstanceFromArrayType(typeof(TValue), items.Length);
            for (var i = 0; i < items.Length; i++)
            {
                array.SetValue(ParseItem(items[i]), i);
            }
            return (TValue)(object)array;
        }

        // The inverse of GenericValueToString.
        private static object ParseItem(string item)
        {
            if (itemType == typeof(string))
            {
                return item;
            }
            // An enum crosses as its member name, which Convert.ChangeType cannot convert.
            return itemType.IsEnum ? Enum.Parse(itemType, item) : Convert.ChangeType(item, itemType, CultureInfo.InvariantCulture);
        }

        internal override void SerializeCore(RendererSerializer ser)
        {
            base.SerializeCore(ser);

            if (IsPropDirty("Disabled"))
            { ser.AddBooleanProp("disabled", this._disabled); }
            if (IsPropDirty("Alignment"))
            { ser.AddEnumProp("alignment", this._alignment); }
            if (IsPropDirty("Selection"))
            { ser.AddEnumProp("selection", this._selection); }
            // Value wins when both are set.
            if (IsPropDirty("SelectedItems") && !IsPropDirty("Value"))
            { ser.AddArrayProp("selectedItems", this._selectedItems); }
            if (IsPropDirty("Value"))
            { ser.AddArrayProp("value", this._items); }
            if (IsPropDirty("SelectRef"))
            { ser.AddStringProp("selectRef", this._selectRef); }
            if (IsPropDirty("DeselectRef"))
            { ser.AddStringProp("deselectRef", this._deselectRef); }

        }

    }
}
