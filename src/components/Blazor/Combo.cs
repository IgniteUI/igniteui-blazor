using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Components;

namespace IgniteUI.Blazor.Controls
{
    /// <summary>
    /// The Combo component is similar to <see cref="IgbSelect{TValue}"/> in that it provides a list of options
    /// from which the user can make a selection.
    /// In contrast to the Select component, the Combo component displays all options in a virtualized
    /// list of items, meaning the combo box can simultaneously show thousands of options, where one or
    /// more options can be selected.
    /// Additionally, users can create custom item templates, allowing for robust data visualization.
    /// The Combo component features case-sensitive filtering, grouping, complex data binding,
    /// dynamic addition of values and more.
    /// </summary>
    /// <typeparam name="TValue">The type of the selected values: the <c>ValueKey</c> field of the data items, or the items themselves when <c>ValueKey</c> is not set.</typeparam>
    /// <typeparam name="TItem">The type of the items in the data; <c>object</c> with <see cref="DataJson"/>, whose items arrive as <see cref="System.Text.Json.JsonElement"/> values.</typeparam>
    public partial class IgbCombo<
        TValue,
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] TItem> : IgbBaseComboBox, IDataSourceNotifications, IJsonDataBinding
    {
        /// <inheritdoc />
        internal override string RendererType { get { return "WebCombo"; } }

        /// <inheritdoc />
        protected override void EnsureModulesLoaded()
        {
            if (!IgbComboModule.IsLoadRequested(IgBlazor))
            {
                IgbComboModule.Register(IgBlazor);
            }
        }

        /// <inheritdoc />
        private protected override string DirectRenderElementName
        {
            get
            {
                return "igc-combo";
            }
        }

        private string? _dataRef;
        private IEnumerable<TItem>? _data;

        /// <summary>
        /// The data source used to generate the list of options.
        /// For data that is already JSON, or that the client fetches itself, see <see cref="DataJson"/>.
        /// </summary>
        [Parameter]
        public IEnumerable<TItem>? Data
        {
            get { return this._data; }

            set
            {
                var oldValue = this._data;

                if (oldValue != value || !IsPropDirty("Data"))
                {
                    // Before the old data source goes: its selected items stay resolvable.
                    RetainItems(oldValue, value);
                    MarkPropDirty("Data");
                    this._data = value;
                    this.OnRefChanged("Data", oldValue, value, false, false, (string refName, object? old, object? newValue) =>
                    {
                        this._dataRef = refName;
                        this.MarkPropDirty("DataRef");
                    });
                }
            }
        }

        private string? _dataScript;

        ///<summary>Provides a means of setting Data in the JavaScript environment.</summary>
        [Parameter]
        public string? DataScript
        {
            get { return _dataScript; }

            set
            {
                var oldValue = this._dataScript;
                if (oldValue != value || !IsPropDirty("Data"))
                {
                    this._dataScript = value;
                    MarkPropDirty("Data");
                    this.OnRefChanged("Data", oldValue, value, true, false, (string refName, object? old, object? newValue) =>
                    {
                        this._dataRef = refName;
                        this.MarkPropDirty("DataRef");
                    });
                }
            }
        }

        private IJsonData? _dataJson;

        /// <inheritdoc />
        [Parameter]
        public IJsonData? DataJson
        {
            get { return _dataJson; }

            set
            {
                var oldValue = this._dataJson;
                if (oldValue != value || !IsPropDirty("Data"))
                {
                    this._dataJson = value;
                    MarkPropDirty("Data");
                    this.OnRefChanged("Data", oldValue, value, false, false, (string refName, object? old, object? newValue) =>
                    {
                        this._dataRef = refName;
                        this.MarkPropDirty("DataRef");
                    });
                }
            }
        }
        private bool _outlined = false;

        /// <summary>
        /// Whether the control has an outlined appearance.
        /// </summary>
        [Parameter]
        public bool Outlined
        {
            get { return this._outlined; }
            set
            {
                if (this._outlined != value || !IsPropDirty("Outlined"))
                {
                    MarkPropDirty("Outlined");
                }
                this._outlined = value;

            }
        }
        private bool _singleSelect = false;

        /// <summary>
        /// Enables single selection mode and moves item filtering to the main input.
        /// </summary>
        [Parameter]
        public bool SingleSelect
        {
            get { return this._singleSelect; }
            set
            {
                if (this._singleSelect != value || !IsPropDirty("SingleSelect"))
                {
                    MarkPropDirty("SingleSelect");
                }
                this._singleSelect = value;

            }
        }
        private bool _autofocus = false;

        /// <summary>
        /// The autofocus attribute of the control.
        /// </summary>
        [Parameter]
        public bool Autofocus
        {
            get { return this._autofocus; }
            set
            {
                if (this._autofocus != value || !IsPropDirty("Autofocus"))
                {
                    MarkPropDirty("Autofocus");
                }
                this._autofocus = value;

            }
        }
        private bool _autofocusList = false;

        /// <summary>
        /// Focuses the list of options when the menu opens.
        /// </summary>
        [Parameter]
        public bool AutofocusList
        {
            get { return this._autofocusList; }
            set
            {
                if (this._autofocusList != value || !IsPropDirty("AutofocusList"))
                {
                    MarkPropDirty("AutofocusList");
                }
                this._autofocusList = value;

            }
        }
        private string? _locale;

        /// <summary>
        /// Gets/Sets the locale used for getting language, affecting resource strings.
        /// </summary>
        [Parameter]
        public string? Locale
        {
            get { return this._locale; }
            set
            {
                if (this._locale != value || !IsPropDirty("Locale"))
                {
                    MarkPropDirty("Locale");
                }
                this._locale = value;

            }
        }
        private string? _label;

        /// <summary>
        /// The label of the control.
        /// </summary>
        [Parameter]
        public string? Label
        {
            get { return this._label; }
            set
            {
                if (this._label != value || !IsPropDirty("Label"))
                {
                    MarkPropDirty("Label");
                }
                this._label = value;

            }
        }
        private string? _name;

        /// <summary>
        /// The name of the control, under which its value is submitted with its form. Forms posted to the server, as in static server rendering, bind fields by this name.
        /// </summary>
        [Parameter]
        public string? Name
        {
            get { return this._name; }
            set
            {
                if (this._name != value || !IsPropDirty("Name"))
                {
                    MarkPropDirty("Name");
                }
                this._name = value;

            }
        }
        private string? _placeholder;

        /// <summary>
        /// The placeholder text of the control.
        /// </summary>
        [Parameter]
        public string? Placeholder
        {
            get { return this._placeholder; }
            set
            {
                if (this._placeholder != value || !IsPropDirty("Placeholder"))
                {
                    MarkPropDirty("Placeholder");
                }
                this._placeholder = value;

            }
        }
        private string? _placeholderSearch;

        /// <summary>
        /// The placeholder text of the search input.
        /// </summary>
        [Parameter]
        public string? PlaceholderSearch
        {
            get { return this._placeholderSearch; }
            set
            {
                if (this._placeholderSearch != value || !IsPropDirty("PlaceholderSearch"))
                {
                    MarkPropDirty("PlaceholderSearch");
                }
                this._placeholderSearch = value;

            }
        }
        private string? _valueKey;

        /// <summary>
        /// The key in the data source used when selecting items.
        /// </summary>
        [Parameter]
        public string? ValueKey
        {
            get { return this._valueKey; }
            set
            {
                if (this._valueKey != value || !IsPropDirty("ValueKey"))
                {
                    MarkPropDirty("ValueKey");
                }
                this._valueKey = value;

            }
        }
        private string? _displayKey;

        /// <summary>
        /// The key in the data source used to display items in the list.
        /// </summary>
        [Parameter]
        public string? DisplayKey
        {
            get { return this._displayKey; }
            set
            {
                if (this._displayKey != value || !IsPropDirty("DisplayKey"))
                {
                    MarkPropDirty("DisplayKey");
                }
                this._displayKey = value;

            }
        }
        private string? _groupKey;

        /// <summary>
        /// The key in the data source used to group items in the list.
        /// </summary>
        [Parameter]
        public string? GroupKey
        {
            get { return this._groupKey; }
            set
            {
                if (this._groupKey != value || !IsPropDirty("GroupKey"))
                {
                    MarkPropDirty("GroupKey");
                }
                this._groupKey = value;

            }
        }
        private GroupingDirection _groupSorting = GroupingDirection.Asc;

        /// <summary>
        /// Sorts the items in each group by ascending or descending order.
        /// </summary>
        [Parameter]
        public GroupingDirection GroupSorting
        {
            get { return this._groupSorting; }
            set
            {
                if (this._groupSorting != value || !IsPropDirty("GroupSorting"))
                {
                    MarkPropDirty("GroupSorting");
                }
                this._groupSorting = value;

            }
        }
        private IgbFilteringOptions _filteringOptions = new IgbFilteringOptions();

        /// <summary>
        /// An object that configures the filtering of the combo.
        /// </summary>
        [Parameter]
        public IgbFilteringOptions FilteringOptions
        {
            get { return this._filteringOptions; }
            set
            {
                MarkPropDirty("FilteringOptions");
                if (this._filteringOptions != null)
                {
                    this.DetachChild(this._filteringOptions);
                }
                this._filteringOptions = value;
                if (value != null)
                {
                    this.AttachChild(value);
                }
            }

        }
        private bool _caseSensitiveIcon = false;

        /// <summary>
        /// Enables the case sensitive search icon in the filtering input.
        /// </summary>
        [Parameter]
        public bool CaseSensitiveIcon
        {
            get { return this._caseSensitiveIcon; }
            set
            {
                if (this._caseSensitiveIcon != value || !IsPropDirty("CaseSensitiveIcon"))
                {
                    MarkPropDirty("CaseSensitiveIcon");
                }
                this._caseSensitiveIcon = value;

            }
        }
        private bool _disableFiltering = false;

        /// <summary>
        /// Disables the filtering of the list of options.
        /// </summary>
        [Parameter]
        public bool DisableFiltering
        {
            get { return this._disableFiltering; }
            set
            {
                if (this._disableFiltering != value || !IsPropDirty("DisableFiltering"))
                {
                    MarkPropDirty("DisableFiltering");
                }
                this._disableFiltering = value;

            }
        }
        private bool _disableClear = false;

        /// <summary>
        /// Hides the clear button.
        /// </summary>
        [Parameter]
        public bool DisableClear
        {
            get { return this._disableClear; }
            set
            {
                if (this._disableClear != value || !IsPropDirty("DisableClear"))
                {
                    MarkPropDirty("DisableClear");
                }
                this._disableClear = value;

            }
        }
        private double? _totalItemCount;

        /// <summary>
        /// The number of all the items of a remote source, when the source knows it.
        /// In <see cref="ComboFilteringMode.Remote"/> filtering mode, the list shows a placeholder for each item
        /// that <see cref="Data"/> does not hold yet, so the scrollbar shows the full list.
        /// </summary>
        /// <remarks>Experimental (<c>IGB0001</c>): may change in a minor release.</remarks>
        [Experimental(ExperimentalDiagnostics.ComboRemoteData)]
        [Parameter]
        public double? TotalItemCount
        {
            get { return this._totalItemCount; }
            set
            {
                if (this._totalItemCount != value || !IsPropDirty("TotalItemCount"))
                {
                    MarkPropDirty("TotalItemCount");
                }
                this._totalItemCount = value;

            }
        }
        private bool _loading = false;

        /// <summary>
        /// Whether the combo loads options. A spinner, which the <c>loading</c> slot can replace, then takes the
        /// place of the toggle icon, and an empty list shows a loading message instead of the empty message.
        /// </summary>
        /// <remarks>Experimental (<c>IGB0001</c>): may change in a minor release.</remarks>
        [Experimental(ExperimentalDiagnostics.ComboRemoteData)]
        [Parameter]
        public bool Loading
        {
            get { return this._loading; }
            set
            {
                if (this._loading != value || !IsPropDirty("Loading"))
                {
                    MarkPropDirty("Loading");
                }
                this._loading = value;

            }
        }
        private bool _showSelectAll = false;

        /// <summary>
        /// Whether the list starts with an option that selects all the items that it shows, or deselects them
        /// when all of them are selected. Only in multiple selection mode.
        /// </summary>
        [Parameter]
        public bool ShowSelectAll
        {
            get { return this._showSelectAll; }
            set
            {
                if (this._showSelectAll != value || !IsPropDirty("ShowSelectAll"))
                {
                    MarkPropDirty("ShowSelectAll");
                }
                this._showSelectAll = value;

            }
        }
        private bool _groupSelection = false;

        /// <summary>
        /// Whether a group header is an option that selects the items of its group that the list shows, or
        /// deselects them when all of them are selected. Only in multiple selection mode with <see cref="GroupKey"/>.
        /// </summary>
        [Parameter]
        public bool GroupSelection
        {
            get { return this._groupSelection; }
            set
            {
                if (this._groupSelection != value || !IsPropDirty("GroupSelection"))
                {
                    MarkPropDirty("GroupSelection");
                }
                this._groupSelection = value;

            }
        }
        private ComboSelectionCommit _selectionCommit = ComboSelectionCommit.Immediate;

        /// <summary>
        /// When the user's changes of the selection apply in multiple selection mode.
        /// With <see cref="ComboSelectionCommit.Confirm"/>, they change a pending selection while the list is open,
        /// and Enter or the Apply button applies it with one <see cref="Change"/>. Any other close drops it.
        /// While it exists, the selection methods change it too.
        /// </summary>
        [Parameter]
        public ComboSelectionCommit SelectionCommit
        {
            get { return this._selectionCommit; }
            set
            {
                if (this._selectionCommit != value || !IsPropDirty("SelectionCommit"))
                {
                    MarkPropDirty("SelectionCommit");
                }
                this._selectionCommit = value;

            }
        }
        private TValue[] _value = Array.Empty<TValue>();

        /// <summary>
        /// The value of the control, that is the currently selected items.
        /// If the data source is an array of complex objects, <see cref="ValueKey"/> must be set.
        /// Note that when <see cref="DisplayKey"/> is not explicitly set, it falls back to the value
        /// of <see cref="ValueKey"/>.
        /// </summary>
        [Parameter]
        public TValue[] Value
        {
            get { return this._value; }
            set
            {
                if (this._value != value || !IsPropDirty("Value"))
                {
                    MarkPropDirty("Value");
                }
                this._value = value;

            }
        }

        /// <summary>
        /// Returns the current value of the combo.
        /// </summary>
        /// <returns>The selected values, represented by <see cref="ValueKey"/> when provided.</returns>
        public async Task<TValue[]> GetCurrentValueAsync()
        {
            var iv = await InvokeMethod("p:Value", new object?[] { }, new string[] { });
            return ReturnToObjectArray<TValue>(iv);
        }

        /// <summary>
        /// Returns the current value of the combo.
        /// </summary>
        /// <returns>The selected values, represented by <see cref="ValueKey"/> when provided.</returns>
        public TValue[] GetCurrentValue()
        {
            var iv = InvokeMethodSync("p:Value", new object?[] { }, new string[] { });
            return ReturnToObjectArray<TValue>(iv);
        }

        /// <summary>
        /// Returns the current selection of the combo.
        /// </summary>
        /// <returns>The selected items as provided in the <see cref="Data"/> source.</returns>
        public async Task<TItem[]> GetSelectionAsync()
        {
            var iv = await InvokeMethod("p:Selection", new object?[] { }, new string[] { });
            return ReturnToObjectArray<TItem>(iv);
        }

        /// <summary>
        /// Returns the current selection of the combo.
        /// </summary>
        /// <returns>The selected items as provided in the <see cref="Data"/> source.</returns>
        public TItem[] GetSelection()
        {
            var iv = InvokeMethodSync("p:Selection", new object?[] { }, new string[] { });
            return ReturnToObjectArray<TItem>(iv);
        }

        /// <summary>
        /// Returns the values of the pending selection in <see cref="ComboSelectionCommit.Confirm"/> mode, which
        /// Enter, the Apply button or <see cref="CommitSelectionAsync"/> applies. Without a pending selection, the same as the value.
        /// </summary>
        /// <returns>The pending values, represented by <see cref="ValueKey"/> when provided.</returns>
        public async Task<TValue[]> GetPendingValueAsync()
        {
            var iv = await InvokeMethod("p:PendingValue", new object?[] { }, new string[] { });
            return ReturnToObjectArray<TValue>(iv);
        }

        /// <summary>
        /// Returns the values of the pending selection in <see cref="ComboSelectionCommit.Confirm"/> mode, which
        /// Enter, the Apply button or <see cref="CommitSelection"/> applies. Without a pending selection, the same as the value.
        /// </summary>
        /// <returns>The pending values, represented by <see cref="ValueKey"/> when provided.</returns>
        public TValue[] GetPendingValue()
        {
            var iv = InvokeMethodSync("p:PendingValue", new object?[] { }, new string[] { });
            return ReturnToObjectArray<TValue>(iv);
        }
        private bool _disabled = false;

        /// <summary>
        /// The disabled state of the component.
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
        private bool _required = false;

        /// <summary>
        /// Makes the control a required field in a form context.
        /// </summary>
        [Parameter]
        public bool Required
        {
            get { return this._required; }
            set
            {
                if (this._required != value || !IsPropDirty("Required"))
                {
                    MarkPropDirty("Required");
                }
                this._required = value;

            }
        }
        private bool _invalid = false;

        /// <summary>
        /// Sets the control into invalid state (visual state only).
        /// </summary>
        [Parameter]
        public bool Invalid
        {
            get { return this._invalid; }
            set
            {
                if (this._invalid != value || !IsPropDirty("Invalid"))
                {
                    MarkPropDirty("Invalid");
                }
                this._invalid = value;

            }
        }
        private string? _itemTemplateRef;
        private RenderFragment<TItem>? _itemTemplate;

        /// <summary>
        /// The template used for the content of each combo item.
        /// </summary>
        [Parameter]
        public RenderFragment<TItem>? ItemTemplate
        {
            get { return this._itemTemplate; }

            set
            {
                var oldValue = this._itemTemplate;
                if (oldValue != value || !IsPropDirty("ItemTemplate"))
                {
                    MarkPropDirty("ItemTemplate");
                    this._itemTemplate = value;
                    this._itemTemplateTemplateId = Guid.NewGuid().ToString();
                    this.UpdateTemplate(this._itemTemplateTemplateId, this._itemTemplate);
                    this.OnRefChanged("ItemTemplate", null, "template:::" + this._itemTemplateTemplateId, true, false, (string refName, object? old, object? newValue) =>
                    {
                        this._itemTemplateRef = refName;
                        this.MarkPropDirty("ItemTemplateRef");
                    });
                }
            }
        }

        private string? _itemTemplateTemplateId;
        private string? _itemTemplateScript;

        /// <summary>
        /// Name of a client-side function that renders the template used for the content of each combo item.
        /// </summary>
        /// <remarks>
        /// Register the function on the client like<br/>
        /// <c>import { registerScript, html } from './_content/IgniteUI.Blazor/api.js';</c><br/>
        /// <c>registerScript("MyTemplate", (ctx) => html`...`)</c>.
        /// </remarks>
        [Parameter]
        public string? ItemTemplateScript
        {
            get { return _itemTemplateScript; }

            set
            {
                var oldValue = this._itemTemplateScript;
                if (oldValue != value || !IsPropDirty("ItemTemplate"))
                {
                    this._itemTemplateScript = value;
                    MarkPropDirty("ItemTemplate");
                    this.OnRefChanged("ItemTemplate", oldValue, value, true, false, (string refName, object? old, object? newValue) =>
                    {
                        this._itemTemplateRef = refName;
                        this.MarkPropDirty("ItemTemplateRef");
                    });
                }
            }
        }
        private string? _groupHeaderTemplateRef;
        private RenderFragment<IgbComboGroupHeaderContext>? _groupHeaderTemplate;

        /// <summary>
        /// The template used for the content of each combo group header.
        /// </summary>
        [Parameter]
        public RenderFragment<IgbComboGroupHeaderContext>? GroupHeaderTemplate
        {
            get { return this._groupHeaderTemplate; }

            set
            {
                var oldValue = this._groupHeaderTemplate;
                if (oldValue != value || !IsPropDirty("GroupHeaderTemplate"))
                {
                    MarkPropDirty("GroupHeaderTemplate");
                    this._groupHeaderTemplate = value;
                    this._groupHeaderTemplateTemplateId = Guid.NewGuid().ToString();
                    this.UpdateTemplate(this._groupHeaderTemplateTemplateId, this._groupHeaderTemplate);
                    this.OnRefChanged("GroupHeaderTemplate", null, "template:::" + this._groupHeaderTemplateTemplateId, true, false, (string refName, object? old, object? newValue) =>
                    {
                        this._groupHeaderTemplateRef = refName;
                        this.MarkPropDirty("GroupHeaderTemplateRef");
                    });
                }
            }
        }

        private string? _groupHeaderTemplateTemplateId;
        private string? _groupHeaderTemplateScript;

        /// <summary>
        /// Name of a client-side function that renders the template used for the content of each combo group header.
        /// </summary>
        /// <remarks>
        /// Register the function on the client like<br/>
        /// <c>import { registerScript, html } from './_content/IgniteUI.Blazor/api.js';</c><br/>
        /// <c>registerScript("MyTemplate", (ctx) => html`...`)</c>.
        /// </remarks>
        [Parameter]
        public string? GroupHeaderTemplateScript
        {
            get { return _groupHeaderTemplateScript; }

            set
            {
                var oldValue = this._groupHeaderTemplateScript;
                if (oldValue != value || !IsPropDirty("GroupHeaderTemplate"))
                {
                    this._groupHeaderTemplateScript = value;
                    MarkPropDirty("GroupHeaderTemplate");
                    this.OnRefChanged("GroupHeaderTemplate", oldValue, value, true, false, (string refName, object? old, object? newValue) =>
                    {
                        this._groupHeaderTemplateRef = refName;
                        this.MarkPropDirty("GroupHeaderTemplateRef");
                    });
                }
            }
        }

        /// <summary>
        /// Sets focus on the component.
        /// </summary>

        [WCWidgetMemberName("Focus")]
        public async Task FocusComponentAsync(IgbFocusOptions options)
        {
            await InvokeMethod("focus", new object?[] { ObjectToParam(options) }, new string[] { "Json" });
        }

        /// <summary>
        /// Sets focus on the component.
        /// </summary>
        [WCWidgetMemberName("Focus")]
        public void FocusComponent(IgbFocusOptions options)
        {
            InvokeMethodSync("focus", new object?[] { ObjectToParam(options) }, new string[] { "Json" });
        }
        /// <summary>
        /// Removes focus from the component.
        /// </summary>

        [WCWidgetMemberName("Blur")]
        public async Task BlurComponentAsync()
        {
            await InvokeMethod("blur", new object?[] { }, new string[] { });
        }

        /// <summary>
        /// Removes focus from the component.
        /// </summary>
        [WCWidgetMemberName("Blur")]
        public void BlurComponent()
        {
            InvokeMethodSync("blur", new object?[] { }, new string[] { });
        }

        /// <summary>
        /// Selects one or more options in the list by either reference or <see cref="ValueKey"/>.
        /// If no items are provided all items are selected.
        /// </summary>
        /// <param name="items">One or more items to be selected: their <see cref="ValueKey"/> values when it is set, otherwise the items themselves.</param>
        public async Task SelectAsync(TValue[] items)
        {
            await InvokeMethod("select", new object?[] { ObjectArrayToParam(items) }, new string[] { "" });
        }

        /// <summary>
        /// Selects one or more options in the list by either reference or <see cref="ValueKey"/>.
        /// If no items are provided all items are selected.
        /// </summary>
        /// <param name="items">One or more items to be selected: their <see cref="ValueKey"/> values when it is set, otherwise the items themselves.</param>
        public void Select(TValue[] items)
        {
            InvokeMethodSync("select", new object?[] { ObjectArrayToParam(items) }, new string[] { "" });
        }

        /// <summary>
        /// Deselects one or more options in the list by either reference or <see cref="ValueKey"/>.
        /// If no items are provided all items are deselected.
        /// </summary>
        /// <param name="items">One or more items to be deselected: their <see cref="ValueKey"/> values when it is set, otherwise the items themselves.</param>
        public async Task DeselectAsync(TValue[] items)
        {
            await InvokeMethod("deselect", new object?[] { ObjectArrayToParam(items) }, new string[] { "" });
        }

        /// <summary>
        /// Deselects one or more options in the list by either reference or <see cref="ValueKey"/>.
        /// If no items are provided all items are deselected.
        /// </summary>
        /// <param name="items">One or more items to be deselected: their <see cref="ValueKey"/> values when it is set, otherwise the items themselves.</param>
        public void Deselect(TValue[] items)
        {
            InvokeMethodSync("deselect", new object?[] { ObjectArrayToParam(items) }, new string[] { "" });
        }

        /// <summary>
        /// Selects all the items that the list shows. It does not emit <see cref="Change"/>,
        /// and does nothing in single selection mode.
        /// </summary>
        /// <param name="ignoreFilter">Whether to select all the items of the data, not only the ones that the filter shows.</param>
        public async Task SelectAllItemsAsync(bool ignoreFilter = false)
        {
            await InvokeMethod("selectAllItems", new object?[] { ignoreFilter }, new string[] { "Boolean" });
        }

        /// <summary>
        /// Selects all the items that the list shows. It does not emit <see cref="Change"/>,
        /// and does nothing in single selection mode.
        /// </summary>
        /// <param name="ignoreFilter">Whether to select all the items of the data, not only the ones that the filter shows.</param>
        public void SelectAllItems(bool ignoreFilter = false)
        {
            InvokeMethodSync("selectAllItems", new object?[] { ignoreFilter }, new string[] { "Boolean" });
        }

        /// <summary>
        /// Deselects all the items that the list shows. It does not emit <see cref="Change"/>.
        /// </summary>
        /// <param name="ignoreFilter">Whether to deselect all the items, not only the ones that the filter shows.</param>
        public async Task DeselectAllItemsAsync(bool ignoreFilter = false)
        {
            await InvokeMethod("deselectAllItems", new object?[] { ignoreFilter }, new string[] { "Boolean" });
        }

        /// <summary>
        /// Deselects all the items that the list shows. It does not emit <see cref="Change"/>.
        /// </summary>
        /// <param name="ignoreFilter">Whether to deselect all the items, not only the ones that the filter shows.</param>
        public void DeselectAllItems(bool ignoreFilter = false)
        {
            InvokeMethodSync("deselectAllItems", new object?[] { ignoreFilter }, new string[] { "Boolean" });
        }

        /// <summary>
        /// Applies the pending selection of <see cref="ComboSelectionCommit.Confirm"/> mode to the value.
        /// It does not emit <see cref="Change"/> or close the list.
        /// </summary>
        public async Task CommitSelectionAsync()
        {
            await InvokeMethod("commitSelection", new object?[] { }, new string[] { });
        }

        /// <summary>
        /// Applies the pending selection of <see cref="ComboSelectionCommit.Confirm"/> mode to the value.
        /// It does not emit <see cref="Change"/> or close the list.
        /// </summary>
        public void CommitSelection()
        {
            InvokeMethodSync("commitSelection", new object?[] { }, new string[] { });
        }

        /// <summary>
        /// Puts the value back as the pending selection of <see cref="ComboSelectionCommit.Confirm"/> mode.
        /// It does not close the list.
        /// </summary>
        public async Task CancelSelectionAsync()
        {
            await InvokeMethod("cancelSelection", new object?[] { }, new string[] { });
        }

        /// <summary>
        /// Puts the value back as the pending selection of <see cref="ComboSelectionCommit.Confirm"/> mode.
        /// It does not close the list.
        /// </summary>
        public void CancelSelection()
        {
            InvokeMethodSync("cancelSelection", new object?[] { }, new string[] { });
        }

        /// <summary>
        /// Checks for validity of the control and shows the browser message if it's invalid.
        /// </summary>
        public async Task<bool> ReportValidityAsync()
        {
            var iv = await InvokeMethod("reportValidity", new object?[] { }, new string[] { });
            return ReturnToBoolean(iv);
        }

        /// <summary>
        /// Checks for validity of the control and shows the browser message if it's invalid.
        /// </summary>
        public bool ReportValidity()
        {
            var iv = InvokeMethodSync("reportValidity", new object?[] { }, new string[] { });
            return ReturnToBoolean(iv);
        }
        /// <summary>
        /// Checks for validity of the control and emits the invalid event if it's invalid.
        /// </summary>
        public async Task<bool> CheckValidityAsync()
        {
            var iv = await InvokeMethod("checkValidity", new object?[] { }, new string[] { });
            return ReturnToBoolean(iv);
        }

        /// <summary>
        /// Checks for validity of the control and emits the invalid event if it's invalid.
        /// </summary>
        public bool CheckValidity()
        {
            var iv = InvokeMethodSync("checkValidity", new object?[] { }, new string[] { });
            return ReturnToBoolean(iv);
        }
        /// <summary>
        /// Sets a custom validation message for the control.
        /// As long as <paramref name="message"/> is not empty, the control is considered invalid.
        /// </summary>
        public async Task SetCustomValidityAsync(String message)
        {
            await InvokeMethod("setCustomValidity", new object?[] { StringToString(message) }, new string[] { "String" });
        }

        /// <summary>
        /// Sets a custom validation message for the control.
        /// As long as <paramref name="message"/> is not empty, the control is considered invalid.
        /// </summary>
        public void SetCustomValidity(String message)
        {
            InvokeMethodSync("setCustomValidity", new object?[] { StringToString(message) }, new string[] { "String" });
        }

        /// <summary>
        /// Set by <c>@bind-Value</c>, to notify an enclosing <c>EditForm</c> of changes.
        /// </summary>
        [Parameter]
        public Expression<Func<TValue[]>>? ValueExpression { get; set; }

        private EventCallback<TValue[]>? _valueChanged = null;

        /// <summary>
        /// Emitted when the Value property changes.
        /// Enables two-way binding through <c>@bind-Value</c>.
        /// </summary>
        [Parameter]
        public EventCallback<TValue[]> ValueChanged
        {
            get
            {
                return this._valueChanged != null ? this._valueChanged.Value : EventCallback<TValue[]>.Empty;
            }
            set
            {
                if (value.HasHandler())
                {
                    if (!value.EqualsCompat(_valueChanged))
                    {
                        this.EnsureChangeHandled();

                        _valueChanged = value;
                    }
                }
                else
                {
                    _valueChanged = null;
                }
            }
        }

        private string? _changeRef = null;
        private string? _changeScript = null;

        /// <summary>
        /// Name of a client-side function that handles the <see cref="Change"/> event in the browser instead.
        /// </summary>
        /// <remarks>
        /// Register the function on the client like<br/>
        /// <c>import { registerScript } from './_content/IgniteUI.Blazor/api.js';</c><br/>
        /// <c>registerScript("MyHandler", (args) => { })</c>.
        /// </remarks>
        [Parameter]
        public string? ChangeScript
        {

            set
            {
                if (value != this._changeScript)
                {
                    this._changeScript = value;
                    this.OnRefChanged("Change", null, value, true, false, (string refName, object? oldValue, object? newValue) =>
                    {
                        this._changeRef = refName;
                        this.MarkPropDirty("ChangeRef");
                    });
                }
            }
            get
            {
                return this._changeScript;
            }
        }

        private EventCallback<IgbComboChangeEventArgs<TValue, TItem>>? _change = null;

        /// <summary>
        /// Emitted when the control's selection has changed.
        /// </summary>
        [Parameter]
        public EventCallback<IgbComboChangeEventArgs<TValue, TItem>> Change
        {
            get
            {
                return this._change != null ? this._change.Value : EventCallback<IgbComboChangeEventArgs<TValue, TItem>>.Empty;
            }
            set
            {
                if (value.HasHandler())
                {
                    if (!value.EqualsCompat(_change))
                    {
                        _change = value;
                        this.SetHandler<IgbComboChangeEventArgs<TValue, TItem>>(this.RendererName, "Change", value, (args) =>
                        {
                            var newValueValue = default(TValue[]);

                            {
                                newValueValue = (TValue[])(DowncastArray<TValue>(args.Detail.NewValue));
                                if (FollowsSelection)
                                {
                                    this._followedValue = newValueValue;
                                }
                                else
                                {
                                    if (UseDirectRender)
                                    {
                                        //TODO: maybe we should be doing this for everything. Need to make sure we don't infinity bounce though.
                                        this.Value = newValueValue;
                                    }
                                    else
                                    {
                                        this._value = newValueValue;
                                    }
                                    OnPropertyPropagatedOut(RendererName, "Value");
                                }
                                this._pendingValue = null;
                                PruneRetainedItems();
                            }

                            if (!EventCallback<TValue[]>.Empty.Equals(ValueChanged))
                            {
                                var task = ValueChanged.InvokeAsync(newValueValue);
                                NotifyFieldChanged(ValueExpression);
                                ObserveHandlerTask(task);
                            }

                        });
                        this.OnRefChanged("Change", null, "event:::Change", true, false, (refName, oldValue, newValue) =>
                        {
                            this._changeRef = refName;
                            this.MarkPropDirty("ChangeRef");
                        });
                    }
                }
                else
                {
                    _change = null;
                    this.SetHandler<IgbComboChangeEventArgs<TValue, TItem>>(this.RendererName, "Change", null);
                    this.OnRefChanged("Change", null, null, true, false, (refName, oldValue, newValue) =>
                    {
                        this._changeRef = null;
                        this.MarkPropDirty("ChangeRef");
                    });
                }
            }
        }
        internal void EnsureChangeHandled()
        {
            if (EventCallback<IgbComboChangeEventArgs<TValue, TItem>>.Empty.Equals(this.Change))
            {
                this.Change = new EventCallback<IgbComboChangeEventArgs<TValue, TItem>>(null, (Action<IgbComboChangeEventArgs<TValue, TItem>>)((e) => { }));
                this._change = null;
            }
        }

        private string? _focusRef = null;
        private string? _focusScript = null;

        /// <summary>
        /// Name of a client-side function that handles the <see cref="Focus"/> event in the browser instead.
        /// </summary>
        /// <remarks>
        /// Register the function on the client like<br/>
        /// <c>import { registerScript } from './_content/IgniteUI.Blazor/api.js';</c><br/>
        /// <c>registerScript("MyHandler", (args) => { })</c>.
        /// </remarks>
        [Parameter]
        public string? FocusScript
        {

            set
            {
                if (value != this._focusScript)
                {
                    this._focusScript = value;
                    this.OnRefChanged("Focus", null, value, true, false, (string refName, object? oldValue, object? newValue) =>
                    {
                        this._focusRef = refName;
                        this.MarkPropDirty("FocusRef");
                    });
                }
            }
            get
            {
                return this._focusScript;
            }
        }

        private EventCallback<IgbVoidEventArgs>? _focus = null;

        /// <summary>
        /// Emitted when the component gains focus.
        /// </summary>
        [Parameter]
        public EventCallback<IgbVoidEventArgs> Focus
        {
            get
            {
                return this._focus != null ? this._focus.Value : EventCallback<IgbVoidEventArgs>.Empty;
            }
            set
            {
                if (value.HasHandler())
                {
                    if (!value.EqualsCompat(_focus))
                    {
                        _focus = value;
                        this.SetHandler<IgbVoidEventArgs>(this.RendererName, "Focus", value);
                        this.OnRefChanged("Focus", null, "nativeEvent:::Focus", true, false, (refName, oldValue, newValue) =>
                        {
                            this._focusRef = refName;
                            this.MarkPropDirty("FocusRef");
                        });
                    }
                }
                else
                {
                    _focus = null;
                    this.SetHandler<IgbVoidEventArgs>(this.RendererName, "Focus", null);
                    this.OnRefChanged("Focus", null, null, true, false, (refName, oldValue, newValue) =>
                    {
                        this._focusRef = null;
                        this.MarkPropDirty("FocusRef");
                    });
                }
            }
        }

        private string? _blurRef = null;
        private string? _blurScript = null;

        /// <summary>
        /// Name of a client-side function that handles the <see cref="Blur"/> event in the browser instead.
        /// </summary>
        /// <remarks>
        /// Register the function on the client like<br/>
        /// <c>import { registerScript } from './_content/IgniteUI.Blazor/api.js';</c><br/>
        /// <c>registerScript("MyHandler", (args) => { })</c>.
        /// </remarks>
        [Parameter]
        public string? BlurScript
        {

            set
            {
                if (value != this._blurScript)
                {
                    this._blurScript = value;
                    this.OnRefChanged("Blur", null, value, true, false, (string refName, object? oldValue, object? newValue) =>
                    {
                        this._blurRef = refName;
                        this.MarkPropDirty("BlurRef");
                    });
                }
            }
            get
            {
                return this._blurScript;
            }
        }

        private EventCallback<IgbVoidEventArgs>? _blur = null;

        /// <summary>
        /// Emitted when the component loses focus.
        /// </summary>
        [Parameter]
        public EventCallback<IgbVoidEventArgs> Blur
        {
            get
            {
                return this._blur != null ? this._blur.Value : EventCallback<IgbVoidEventArgs>.Empty;
            }
            set
            {
                if (value.HasHandler())
                {
                    if (!value.EqualsCompat(_blur))
                    {
                        _blur = value;
                        this.SetHandler<IgbVoidEventArgs>(this.RendererName, "Blur", value);
                        this.OnRefChanged("Blur", null, "nativeEvent:::Blur", true, false, (refName, oldValue, newValue) =>
                        {
                            this._blurRef = refName;
                            this.MarkPropDirty("BlurRef");
                        });
                    }
                }
                else
                {
                    _blur = null;
                    this.SetHandler<IgbVoidEventArgs>(this.RendererName, "Blur", null);
                    this.OnRefChanged("Blur", null, null, true, false, (refName, oldValue, newValue) =>
                    {
                        this._blurRef = null;
                        this.MarkPropDirty("BlurRef");
                    });
                }
            }
        }

        private string? _openingRef = null;
        private string? _openingScript = null;

        /// <summary>
        /// Name of a client-side function that handles the <see cref="Opening"/> event in the browser instead.
        /// </summary>
        /// <remarks>
        /// Register the function on the client like<br/>
        /// <c>import { registerScript } from './_content/IgniteUI.Blazor/api.js';</c><br/>
        /// <c>registerScript("MyHandler", (args) => { })</c>.
        /// </remarks>
        [Parameter]
        public string? OpeningScript
        {

            set
            {
                if (value != this._openingScript)
                {
                    this._openingScript = value;
                    this.OnRefChanged("Opening", null, value, true, false, (string refName, object? oldValue, object? newValue) =>
                    {
                        this._openingRef = refName;
                        this.MarkPropDirty("OpeningRef");
                    });
                }
            }
            get
            {
                return this._openingScript;
            }
        }

        private EventCallback<IgbVoidEventArgs>? _opening = null;

        /// <summary>
        /// Emitted just before the list of options is opened.
        /// </summary>
        [Parameter]
        public EventCallback<IgbVoidEventArgs> Opening
        {
            get
            {
                return this._opening != null ? this._opening.Value : EventCallback<IgbVoidEventArgs>.Empty;
            }
            set
            {
                if (value.HasHandler())
                {
                    if (!value.EqualsCompat(_opening))
                    {
                        _opening = value;
                        this.SetHandler<IgbVoidEventArgs>(this.RendererName, "Opening", value);
                        this.OnRefChanged("Opening", null, "event:::Opening", true, false, (refName, oldValue, newValue) =>
                        {
                            this._openingRef = refName;
                            this.MarkPropDirty("OpeningRef");
                        });
                    }
                }
                else
                {
                    _opening = null;
                    this.SetHandler<IgbVoidEventArgs>(this.RendererName, "Opening", null);
                    this.OnRefChanged("Opening", null, null, true, false, (refName, oldValue, newValue) =>
                    {
                        this._openingRef = null;
                        this.MarkPropDirty("OpeningRef");
                    });
                }
            }
        }

        private string? _openedRef = null;
        private string? _openedScript = null;

        /// <summary>
        /// Name of a client-side function that handles the <see cref="Opened"/> event in the browser instead.
        /// </summary>
        /// <remarks>
        /// Register the function on the client like<br/>
        /// <c>import { registerScript } from './_content/IgniteUI.Blazor/api.js';</c><br/>
        /// <c>registerScript("MyHandler", (args) => { })</c>.
        /// </remarks>
        [Parameter]
        public string? OpenedScript
        {

            set
            {
                if (value != this._openedScript)
                {
                    this._openedScript = value;
                    this.OnRefChanged("Opened", null, value, true, false, (string refName, object? oldValue, object? newValue) =>
                    {
                        this._openedRef = refName;
                        this.MarkPropDirty("OpenedRef");
                    });
                }
            }
            get
            {
                return this._openedScript;
            }
        }

        private EventCallback<IgbVoidEventArgs>? _opened = null;

        /// <summary>
        /// Emitted after the list of options is opened.
        /// </summary>
        [Parameter]
        public EventCallback<IgbVoidEventArgs> Opened
        {
            get
            {
                return this._opened != null ? this._opened.Value : EventCallback<IgbVoidEventArgs>.Empty;
            }
            set
            {
                if (value.HasHandler())
                {
                    if (!value.EqualsCompat(_opened))
                    {
                        _opened = value;
                        this.SetHandler<IgbVoidEventArgs>(this.RendererName, "Opened", value);
                        this.OnRefChanged("Opened", null, "event:::Opened", true, false, (refName, oldValue, newValue) =>
                        {
                            this._openedRef = refName;
                            this.MarkPropDirty("OpenedRef");
                        });
                    }
                }
                else
                {
                    _opened = null;
                    this.SetHandler<IgbVoidEventArgs>(this.RendererName, "Opened", null);
                    this.OnRefChanged("Opened", null, null, true, false, (refName, oldValue, newValue) =>
                    {
                        this._openedRef = null;
                        this.MarkPropDirty("OpenedRef");
                    });
                }
            }
        }

        private string? _closingRef = null;
        private string? _closingScript = null;

        /// <summary>
        /// Name of a client-side function that handles the <see cref="Closing"/> event in the browser instead.
        /// </summary>
        /// <remarks>
        /// Register the function on the client like<br/>
        /// <c>import { registerScript } from './_content/IgniteUI.Blazor/api.js';</c><br/>
        /// <c>registerScript("MyHandler", (args) => { })</c>.
        /// </remarks>
        [Parameter]
        public string? ClosingScript
        {

            set
            {
                if (value != this._closingScript)
                {
                    this._closingScript = value;
                    this.OnRefChanged("Closing", null, value, true, false, (string refName, object? oldValue, object? newValue) =>
                    {
                        this._closingRef = refName;
                        this.MarkPropDirty("ClosingRef");
                    });
                }
            }
            get
            {
                return this._closingScript;
            }
        }

        private EventCallback<IgbComboClosingEventArgs>? _closing = null;

        /// <summary>
        /// Emitted just before the user closes the list of options.
        /// <see cref="IgbComboClosingEventArgsDetail.Trigger"/> gives the user action that closes it.
        /// </summary>
        /// <remarks>
        /// The web component event is cancelable, but a .NET handler runs after it has been dispatched and
        /// cannot keep the list open. To cancel the close, handle it on the client with <see cref="ClosingScript"/>
        /// and call <c>preventDefault()</c>, for example when <c>args.detail.trigger</c> is <c>'outside-click'</c>.
        /// </remarks>
        [Parameter]
        public EventCallback<IgbComboClosingEventArgs> Closing
        {
            get
            {
                return this._closing != null ? this._closing.Value : EventCallback<IgbComboClosingEventArgs>.Empty;
            }
            set
            {
                if (value.HasHandler())
                {
                    if (!value.EqualsCompat(_closing))
                    {
                        _closing = value;
                        this.SetHandler<IgbComboClosingEventArgs>(this.RendererName, "Closing", value);
                        this.OnRefChanged("Closing", null, "event:::Closing", true, false, (refName, oldValue, newValue) =>
                        {
                            this._closingRef = refName;
                            this.MarkPropDirty("ClosingRef");
                        });
                    }
                }
                else
                {
                    _closing = null;
                    this.SetHandler<IgbComboClosingEventArgs>(this.RendererName, "Closing", null);
                    this.OnRefChanged("Closing", null, null, true, false, (refName, oldValue, newValue) =>
                    {
                        this._closingRef = null;
                        this.MarkPropDirty("ClosingRef");
                    });
                }
            }
        }

        private string? _closedRef = null;
        private string? _closedScript = null;

        /// <summary>
        /// Name of a client-side function that handles the <see cref="Closed"/> event in the browser instead.
        /// </summary>
        /// <remarks>
        /// Register the function on the client like<br/>
        /// <c>import { registerScript } from './_content/IgniteUI.Blazor/api.js';</c><br/>
        /// <c>registerScript("MyHandler", (args) => { })</c>.
        /// </remarks>
        [Parameter]
        public string? ClosedScript
        {

            set
            {
                if (value != this._closedScript)
                {
                    this._closedScript = value;
                    this.OnRefChanged("Closed", null, value, true, false, (string refName, object? oldValue, object? newValue) =>
                    {
                        this._closedRef = refName;
                        this.MarkPropDirty("ClosedRef");
                    });
                }
            }
            get
            {
                return this._closedScript;
            }
        }

        private EventCallback<IgbComboClosingEventArgs>? _closed = null;

        /// <summary>
        /// Emitted after the user closes the list of options.
        /// <see cref="IgbComboClosingEventArgsDetail.Trigger"/> gives the user action that closed it.
        /// </summary>
        [Parameter]
        public EventCallback<IgbComboClosingEventArgs> Closed
        {
            get
            {
                return this._closed != null ? this._closed.Value : EventCallback<IgbComboClosingEventArgs>.Empty;
            }
            set
            {
                if (value.HasHandler())
                {
                    if (!value.EqualsCompat(_closed))
                    {
                        _closed = value;
                        this.SetHandler<IgbComboClosingEventArgs>(this.RendererName, "Closed", value);
                        this.OnRefChanged("Closed", null, "event:::Closed", true, false, (refName, oldValue, newValue) =>
                        {
                            this._closedRef = refName;
                            this.MarkPropDirty("ClosedRef");
                        });
                    }
                }
                else
                {
                    _closed = null;
                    this.SetHandler<IgbComboClosingEventArgs>(this.RendererName, "Closed", null);
                    this.OnRefChanged("Closed", null, null, true, false, (refName, oldValue, newValue) =>
                    {
                        this._closedRef = null;
                        this.MarkPropDirty("ClosedRef");
                    });
                }
            }
        }

        private string? _pendingChangeRef = null;
        private string? _pendingChangeScript = null;

        /// <summary>
        /// Name of a client-side function that handles the <see cref="PendingChange"/> event in the browser instead.
        /// A client handler can call <c>preventDefault()</c> to keep the pending selection.
        /// </summary>
        /// <remarks>
        /// Register the function on the client like<br/>
        /// <c>import { registerScript } from './_content/IgniteUI.Blazor/api.js';</c><br/>
        /// <c>registerScript("MyHandler", (args) => { })</c>.
        /// </remarks>
        [Parameter]
        public string? PendingChangeScript
        {

            set
            {
                if (value != this._pendingChangeScript)
                {
                    this._pendingChangeScript = value;
                    this.OnRefChanged("PendingChange", null, value, true, false, (string refName, object? oldValue, object? newValue) =>
                    {
                        this._pendingChangeRef = refName;
                        this.MarkPropDirty("PendingChangeRef");
                    });
                }
            }
            get
            {
                return this._pendingChangeScript;
            }
        }

        private EventCallback<IgbComboChangeEventArgs<TValue, TItem>>? _pendingChange = null;

        /// <summary>
        /// Emitted in <see cref="ComboSelectionCommit.Confirm"/> mode when the user changes the pending selection.
        /// </summary>
        [Parameter]
        public EventCallback<IgbComboChangeEventArgs<TValue, TItem>> PendingChange
        {
            get
            {
                return this._pendingChange != null ? this._pendingChange.Value : EventCallback<IgbComboChangeEventArgs<TValue, TItem>>.Empty;
            }
            set
            {
                if (value.HasHandler())
                {
                    if (!value.EqualsCompat(_pendingChange))
                    {
                        _pendingChange = value;
                        this.SetHandler<IgbComboChangeEventArgs<TValue, TItem>>(this.RendererName, "PendingChange", value, (args) => this._pendingValue = (TValue[])(DowncastArray<TValue>(args.Detail.NewValue)));
                        this.OnRefChanged("PendingChange", null, "event:::PendingChange", true, false, (refName, oldValue, newValue) =>
                        {
                            this._pendingChangeRef = refName;
                            this.MarkPropDirty("PendingChangeRef");
                        });
                    }
                }
                else
                {
                    _pendingChange = null;
                    this.SetHandler<IgbComboChangeEventArgs<TValue, TItem>>(this.RendererName, "PendingChange", null);
                    this.OnRefChanged("PendingChange", null, null, true, false, (refName, oldValue, newValue) =>
                    {
                        this._pendingChangeRef = null;
                        this.MarkPropDirty("PendingChangeRef");
                    });
                }
            }
        }

        private string? _searchInputRef = null;
        private string? _searchInputScript = null;

        /// <summary>
        /// Name of a client-side function that handles the <see cref="SearchInput"/> event in the browser instead.
        /// </summary>
        /// <remarks>
        /// Experimental (<c>IGB0001</c>): may change in a minor release.<br/>
        /// Register the function on the client like<br/>
        /// <c>import { registerScript } from './_content/IgniteUI.Blazor/api.js';</c><br/>
        /// <c>registerScript("MyHandler", (args) => { })</c>.
        /// </remarks>
        [Experimental(ExperimentalDiagnostics.ComboRemoteData)]
        [Parameter]
        public string? SearchInputScript
        {

            set
            {
                if (value != this._searchInputScript)
                {
                    this._searchInputScript = value;
                    this.OnRefChanged("SearchInput", null, value, true, false, (string refName, object? oldValue, object? newValue) =>
                    {
                        this._searchInputRef = refName;
                        this.MarkPropDirty("SearchInputRef");
                    });
                }
            }
            get
            {
                return this._searchInputScript;
            }
        }

        private EventCallback<IgbComboSearchInputEventArgs>? _searchInput = null;

        /// <summary>
        /// Emitted when the user changes the text of the search input, or of the main input in single selection
        /// mode, and when a selection, a blur or the clear button clears the text. Also emitted with the same text
        /// when the case-sensitive icon changes the case of a search text.
        /// In <see cref="ComboFilteringMode.Remote"/> filtering mode, search on the server and set <see cref="Data"/> to the results.
        /// </summary>
        /// <remarks>
        /// Experimental (<c>IGB0001</c>): may change in a minor release.
        /// The args do not include the <see cref="CaseSensitiveIcon"/> state.
        /// </remarks>
        [Experimental(ExperimentalDiagnostics.ComboRemoteData)]
        [Parameter]
        public EventCallback<IgbComboSearchInputEventArgs> SearchInput
        {
            get
            {
                return this._searchInput != null ? this._searchInput.Value : EventCallback<IgbComboSearchInputEventArgs>.Empty;
            }
            set
            {
                if (value.HasHandler())
                {
                    if (!value.EqualsCompat(_searchInput))
                    {
                        _searchInput = value;
                        this.SetHandler<IgbComboSearchInputEventArgs>(this.RendererName, "SearchInput", value);
                        this.OnRefChanged("SearchInput", null, "event:::SearchInput", true, false, (refName, oldValue, newValue) =>
                        {
                            this._searchInputRef = refName;
                            this.MarkPropDirty("SearchInputRef");
                        });
                    }
                }
                else
                {
                    _searchInput = null;
                    this.SetHandler<IgbComboSearchInputEventArgs>(this.RendererName, "SearchInput", null);
                    this.OnRefChanged("SearchInput", null, null, true, false, (refName, oldValue, newValue) =>
                    {
                        this._searchInputRef = null;
                        this.MarkPropDirty("SearchInputRef");
                    });
                }
            }
        }

        private string? _dataRequestRef = null;
        private string? _dataRequestScript = null;

        /// <summary>
        /// Name of a client-side function that handles the <see cref="DataRequest"/> event in the browser instead.
        /// </summary>
        /// <remarks>
        /// Experimental (<c>IGB0001</c>): may change in a minor release.<br/>
        /// Register the function on the client like<br/>
        /// <c>import { registerScript } from './_content/IgniteUI.Blazor/api.js';</c><br/>
        /// <c>registerScript("MyHandler", (args) => { })</c>.
        /// </remarks>
        [Experimental(ExperimentalDiagnostics.ComboRemoteData)]
        [Parameter]
        public string? DataRequestScript
        {

            set
            {
                if (value != this._dataRequestScript)
                {
                    this._dataRequestScript = value;
                    this.OnRefChanged("DataRequest", null, value, true, false, (string refName, object? oldValue, object? newValue) =>
                    {
                        this._dataRequestRef = refName;
                        this.MarkPropDirty("DataRequestRef");
                    });
                }
            }
            get
            {
                return this._dataRequestScript;
            }
        }

        private EventCallback<IgbVirtualScrollDataRequestEventArgs>? _dataRequest = null;

        /// <summary>
        /// Emitted in <see cref="ComboFilteringMode.Remote"/> filtering mode when the user scrolls near the end of
        /// the options, or to a placeholder of <see cref="TotalItemCount"/>. Append the requested items to
        /// <see cref="Data"/>. It is not emitted again until the length of the data, the search text or its case
        /// changes, or the list opens again.
        /// </summary>
        /// <remarks>Experimental (<c>IGB0001</c>): may change in a minor release.</remarks>
        [Experimental(ExperimentalDiagnostics.ComboRemoteData)]
        [Parameter]
        public EventCallback<IgbVirtualScrollDataRequestEventArgs> DataRequest
        {
            get
            {
                return this._dataRequest != null ? this._dataRequest.Value : EventCallback<IgbVirtualScrollDataRequestEventArgs>.Empty;
            }
            set
            {
                if (value.HasHandler())
                {
                    if (!value.EqualsCompat(_dataRequest))
                    {
                        _dataRequest = value;
                        this.SetHandler<IgbVirtualScrollDataRequestEventArgs>(this.RendererName, "DataRequest", value);
                        this.OnRefChanged("DataRequest", null, "event:::DataRequest", true, false, (refName, oldValue, newValue) =>
                        {
                            this._dataRequestRef = refName;
                            this.MarkPropDirty("DataRequestRef");
                        });
                    }
                }
                else
                {
                    _dataRequest = null;
                    this.SetHandler<IgbVirtualScrollDataRequestEventArgs>(this.RendererName, "DataRequest", null);
                    this.OnRefChanged("DataRequest", null, null, true, false, (refName, oldValue, newValue) =>
                    {
                        this._dataRequestRef = null;
                        this.MarkPropDirty("DataRequestRef");
                    });
                }
            }
        }

        #region IDataSourceNotifications

        /// <inheritdoc />
        public void NotifyInsertItem(object dataSource, int index, object refItem)
        {
            if (TryGetDataSourceRef(dataSource, out var manager, out var refName))
            {
                manager.NotifyInsertItem(refName, index, refItem);
            }
        }

        /// <inheritdoc />
        public void NotifyRemoveItem(object dataSource, int index, object oldItem)
        {
            if (TryGetDataSourceRef(dataSource, out var manager, out var refName))
            {
                manager.NotifyRemoveItem(refName, index, oldItem);
            }
        }

        /// <inheritdoc />
        public void NotifyClearItems(object dataSource)
        {
            if (TryGetDataSourceRef(dataSource, out var manager, out var refName))
            {
                manager.NotifyClearItems(refName);
            }
        }

        /// <inheritdoc />
        public void NotifySetItem(object dataSource, int index, object oldItem, object newItem)
        {
            if (TryGetDataSourceRef(dataSource, out var manager, out var refName))
            {
                manager.NotifySetItem(refName, index, oldItem, newItem);
            }
        }

        /// <inheritdoc />
        public void NotifyUpdateItem(object dataSource, int index, object refItem, bool syncDataOnly = false)
        {
            if (TryGetDataSourceRef(dataSource, out var manager, out var refName))
            {
                manager.NotifyUpdateItem(refName, index, refItem, syncDataOnly);
            }
        }

        /// <inheritdoc />
        public void SuspendNotifications(object dataSource)
        {
            DataSourceManager?.SuspendNotifications(dataSource);
        }

        /// <inheritdoc />
        public void ResumeNotifications(object dataSource, bool notify = true)
        {
            DataSourceManager?.ResumeNotifications(dataSource, notify);
        }

        private bool TryGetDataSourceRef(object dataSource, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out DataSourceManager? manager, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out string? refName)
        {
            manager = DataSourceManager;
            if (manager == null || !manager.HasRefId(dataSource))
            {
                refName = null;
                return false;
            }
            refName = manager.GetRefId(dataSource);
            return true;
        }

        #endregion IDataSourceNotifications

        internal override void SerializeCore(RendererSerializer ser)
        {
            base.SerializeCore(ser);

            if (IsPropDirty("DataRef"))
            { ser.AddStringProp("dataRef", this._dataRef); }
            if (IsPropDirty("Outlined"))
            { ser.AddBooleanProp("outlined", this._outlined); }
            if (IsPropDirty("SingleSelect"))
            { ser.AddBooleanProp("singleSelect", this._singleSelect); }
            if (IsPropDirty("Autofocus"))
            { ser.AddBooleanProp("autofocus", this._autofocus); }
            if (IsPropDirty("AutofocusList"))
            { ser.AddBooleanProp("autofocusList", this._autofocusList); }
            if (IsPropDirty("Locale"))
            { ser.AddStringProp("locale", this._locale); }
            if (IsPropDirty("Label"))
            { ser.AddStringProp("label", this._label); }
            if (IsPropDirty("Name"))
            { ser.AddStringProp("formName", this._name); }
            if (IsPropDirty("Placeholder"))
            { ser.AddStringProp("placeholder", this._placeholder); }
            if (IsPropDirty("PlaceholderSearch"))
            { ser.AddStringProp("placeholderSearch", this._placeholderSearch); }
            if (IsPropDirty("ValueKey"))
            { ser.AddStringProp("valueKey", this._valueKey); }
            if (IsPropDirty("DisplayKey"))
            { ser.AddStringProp("displayKey", this._displayKey); }
            if (IsPropDirty("GroupKey"))
            { ser.AddStringProp("groupKey", this._groupKey); }
            if (IsPropDirty("GroupSorting"))
            { ser.AddEnumProp("groupSorting", this._groupSorting); }
            if (IsPropDirty("FilteringOptions"))
            { ser.AddSerializableProp("filteringOptions", this._filteringOptions); }
            if (IsPropDirty("CaseSensitiveIcon"))
            { ser.AddBooleanProp("caseSensitiveIcon", this._caseSensitiveIcon); }
            if (IsPropDirty("DisableFiltering"))
            { ser.AddBooleanProp("disableFiltering", this._disableFiltering); }
            if (IsPropDirty("DisableClear"))
            { ser.AddBooleanProp("disableClear", this._disableClear); }
            if (IsPropDirty("TotalItemCount"))
            { ser.AddNumberProp("totalItemCount", this._totalItemCount); }
            if (IsPropDirty("Loading"))
            { ser.AddBooleanProp("loading", this._loading); }
            if (IsPropDirty("ShowSelectAll"))
            { ser.AddBooleanProp("showSelectAll", this._showSelectAll); }
            if (IsPropDirty("GroupSelection"))
            { ser.AddBooleanProp("groupSelection", this._groupSelection); }
            if (IsPropDirty("SelectionCommit"))
            { ser.AddEnumProp("selectionCommit", this._selectionCommit); }
            if (IsPropDirty("Value"))
            { ser.AddArrayProp("value", this._value); }
            if (IsPropDirty("Disabled"))
            { ser.AddBooleanProp("disabled", this._disabled); }
            if (IsPropDirty("Required"))
            { ser.AddBooleanProp("required", this._required); }
            if (IsPropDirty("Invalid"))
            { ser.AddBooleanProp("invalid", this._invalid); }
            if (IsPropDirty("ItemTemplateRef"))
            { ser.AddStringProp("itemTemplateRef", this._itemTemplateRef); }
            if (IsPropDirty("GroupHeaderTemplateRef"))
            { ser.AddStringProp("groupHeaderTemplateRef", this._groupHeaderTemplateRef); }
            if (IsPropDirty("ChangeRef"))
            { ser.AddStringProp("changeRef", this._changeRef); }
            if (IsPropDirty("FocusRef"))
            { ser.AddStringProp("focusRef", this._focusRef); }
            if (IsPropDirty("BlurRef"))
            { ser.AddStringProp("blurRef", this._blurRef); }
            if (IsPropDirty("OpeningRef"))
            { ser.AddStringProp("openingRef", this._openingRef); }
            if (IsPropDirty("OpenedRef"))
            { ser.AddStringProp("openedRef", this._openedRef); }
            if (IsPropDirty("ClosingRef"))
            { ser.AddStringProp("closingRef", this._closingRef); }
            if (IsPropDirty("ClosedRef"))
            { ser.AddStringProp("closedRef", this._closedRef); }
            if (IsPropDirty("PendingChangeRef"))
            { ser.AddStringProp("pendingChangeRef", this._pendingChangeRef); }
            if (IsPropDirty("SearchInputRef"))
            { ser.AddStringProp("searchInputRef", this._searchInputRef); }
            if (IsPropDirty("DataRequestRef"))
            { ser.AddStringProp("dataRequestRef", this._dataRequestRef); }

        }

    }
}
