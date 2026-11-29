using Microsoft.AspNetCore.Components;

namespace IgniteUI.Blazor.Controls
{
    /// <summary>
    /// Groups a series of <see cref="IgbToggleButton{TValue}"/> components together, exposing features
    /// such as layout and selection.
    /// </summary>
    /// <typeparam name="TValue">The type of the buttons' values: <c>string</c>, <c>char</c>, <c>bool</c>, an enum, or a numeric type such as <c>int</c> or <c>double</c>, or their nullable forms.</typeparam>
    [CascadingTypeParameter(nameof(TValue))]
    public partial class IgbButtonGroup<TValue> : IgbComponentBase
    {
        /// <inheritdoc />
        internal override string RendererType { get { return "WebButtonGroup"; } }

        internal override Type GenericType => Nullable.GetUnderlyingType(typeof(TValue)) ?? typeof(TValue);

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
        /// <remarks>
        /// Changing the mode after the group has rendered clears its selection on the client without raising
        /// <see cref="Select"/> or <see cref="Deselect"/>, so a bound <see cref="Values"/> or
        /// <see cref="Value"/> keeps reporting the previous selection.
        /// </remarks>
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
        private TValue[] _values = [];

        /// <summary>
        /// Gets or sets the values of the currently selected buttons.
        /// </summary>
        /// <remarks>
        /// Bind it with <c>@bind-Values</c> to have it follow the user's selection in any
        /// <see cref="Selection"/> mode. Each change hands <see cref="ValuesChanged"/> a new array.
        /// </remarks>
        [Parameter]
        [WCWidgetMemberName("SelectedItems")]
        public TValue[] Values
        {
            get { return this._values; }
            set
            {
                if (this._values != value || !IsPropDirty("Values"))
                {
                    MarkPropDirty("Values");
                }
                this._values = value ?? [];

            }
        }

        /// <summary>
        /// Gets or sets the value of the selected button: the first of <see cref="Values"/>.
        /// Setting it selects the button with a matching value, or clears the selection for <see langword="null"/>.
        /// </summary>
        /// <remarks>
        /// Meant for the <see cref="ButtonGroupSelection.Single"/> and <see cref="ButtonGroupSelection.SingleRequired"/>
        /// modes, where it enables <c>@bind-Value</c>; use <see cref="Values"/> with
        /// <see cref="ButtonGroupSelection.Multiple"/>. It is a view of <see cref="Values"/> rather than a separate
        /// state, so set or bind one of the two, not both.
        /// <para>
        /// With no button selected it is the default of <typeparamref name="TValue"/>. Where the selection can be empty,
        /// as in the <see cref="ButtonGroupSelection.Single"/> mode, use a nullable <typeparamref name="TValue"/> to tell
        /// that apart from a button whose value is the default.
        /// </para>
        /// </remarks>
        [Parameter]
        public TValue? Value
        {
            get { return this._values.FirstOrDefault(); }
            set
            {
                TValue[] items = value is null ? [] : [value];
                // An unchanged value keeps the current array, so a bound null does not render an empty selection
                // over the buttons' own Selected.
                if (!this._values.SequenceEqual(items))
                {
                    this.Values = items;
                }
            }
        }

        private EventCallback<TValue[]>? _valuesChanged = null;

        /// <summary>
        /// Emitted when the user changes the selected buttons.
        /// Enables two-way binding through <c>@bind-Values</c>.
        /// </summary>
        /// <remarks>
        /// Raised from the <see cref="Select"/> and <see cref="Deselect"/> events, so programmatic changes do not raise it.
        /// Switching from one button to another raises it once, with the new button only. In the
        /// <see cref="ButtonGroupSelection.Single"/> mode, deselecting the selected button raises it after a client
        /// round trip, which confirms the deselect was not the first half of such a switch.
        /// </remarks>
        [Parameter]
        public EventCallback<TValue[]> ValuesChanged
        {
            get
            {
                return this._valuesChanged != null ? this._valuesChanged.Value : EventCallback<TValue[]>.Empty;
            }
            set
            {
                if (value.HasHandler())
                {
                    if (!value.EqualsCompat(_valuesChanged))
                    {
                        this.EnsureSelectHandled();
                        this.EnsureDeselectHandled();

                        _valuesChanged = value;
                    }
                }
                else
                {
                    _valuesChanged = null;
                }
            }
        }

        private EventCallback<TValue?>? _valueChanged = null;

        /// <summary>
        /// Emitted when the user changes the selected button.
        /// Enables two-way binding through <c>@bind-Value</c>.
        /// </summary>
        /// <remarks>
        /// Raised together with <see cref="ValuesChanged"/>; see <see cref="Value"/> for the selection modes it is meant for.
        /// </remarks>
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

        private EventCallback<IgbComponentValueChangedEventArgs<TValue>>? _select = null;

        /// <summary>
        /// Emitted when a button is selected through user interaction.
        /// </summary>
        [Parameter]
        public EventCallback<IgbComponentValueChangedEventArgs<TValue>> Select
        {
            get
            {
                return this._select != null ? this._select.Value : EventCallback<IgbComponentValueChangedEventArgs<TValue>>.Empty;
            }
            set
            {
                if (value.HasHandler())
                {
                    if (!value.EqualsCompat(_select))
                    {
                        _select = value;
                        this.SetHandler<IgbComponentValueChangedEventArgs<TValue>>(this.RendererName, "Select", value, this.OnSelect);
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
                    this.SetHandler<IgbComponentValueChangedEventArgs<TValue>>(this.RendererName, "Select", null);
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
            if (EventCallback<IgbComponentValueChangedEventArgs<TValue>>.Empty.Equals(this.Select))
            {
                this.Select = new EventCallback<IgbComponentValueChangedEventArgs<TValue>>(null, (Action<IgbComponentValueChangedEventArgs<TValue>>)((e) => { }));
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

        private EventCallback<IgbComponentValueChangedEventArgs<TValue>>? _deselect = null;

        /// <summary>
        /// Emitted when a button is deselected through user interaction.
        /// </summary>
        [Parameter]
        public EventCallback<IgbComponentValueChangedEventArgs<TValue>> Deselect
        {
            get
            {
                return this._deselect != null ? this._deselect.Value : EventCallback<IgbComponentValueChangedEventArgs<TValue>>.Empty;
            }
            set
            {
                if (value.HasHandler())
                {
                    if (!value.EqualsCompat(_deselect))
                    {
                        _deselect = value;
                        this.SetHandler<IgbComponentValueChangedEventArgs<TValue>>(this.RendererName, "Deselect", value, this.OnDeselect);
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
                    this.SetHandler<IgbComponentValueChangedEventArgs<TValue>>(this.RendererName, "Deselect", null);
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
            if (EventCallback<IgbComponentValueChangedEventArgs<TValue>>.Empty.Equals(this.Deselect))
            {
                this.Deselect = new EventCallback<IgbComponentValueChangedEventArgs<TValue>>(null, (Action<IgbComponentValueChangedEventArgs<TValue>>)((e) => { }));
                this._deselect = null;
            }
        }

        private bool IsBound
        {
            get { return this._valuesChanged != null || this._valueChanged != null; }
        }

        // Counts the Select events, so a Deselect waiting to be applied can tell whether one followed it.
        private int _selects = 0;

        private void OnSelect(IgbComponentValueChangedEventArgs<TValue> args)
        {
            if (!this.IsBound || args.Detail is not { } value)
            {
                return;
            }
            this._selects++;

            if (this._selection != ButtonGroupSelection.Multiple)
            {
                this.ApplySelection([value]);
            }
            else if (!this._values.Contains(value))
            {
                this.ApplySelection([.. this._values, value]);
            }
        }

        private void OnDeselect(IgbComponentValueChangedEventArgs<TValue> args)
        {
            if (!this.IsBound || args.Detail is not { } value)
            {
                return;
            }

            // SingleRequired deselects a button only on the way to another, whose Select carries the change.
            if (this._selection == ButtonGroupSelection.Multiple)
            {
                this.ApplySelection([.. this._values.Except([value])]);
            }
            else if (this._selection == ButtonGroupSelection.Single)
            {
                ObserveHandlerTask(this.DeselectUnlessSelectFollowsAsync(value));
            }
        }

        private async Task DeselectUnlessSelectFollowsAsync(TValue value)
        {
            // The single mode raises Deselect alone when the selected button is toggled off, but Deselect and then
            // Select when another button is picked. The client raises both before it answers a call, so once it has
            // answered, the Select of a switch has been counted and the Deselect is dropped. That keeps a switch from
            // reporting an empty selection in between.
            var selects = this._selects;
            await this.InvokeMethod("p:Selection", [], []);
            if (selects == this._selects)
            {
                this.ApplySelection([.. this._values.Except([value])]);
            }
        }

        /// <summary>Adopts a selection reduced from the events and reports it, when it differs from the current one.</summary>
        private void ApplySelection(TValue[] items)
        {
            if (this._values.SequenceEqual(items))
            {
                return;
            }
            // Through the property, so the new selection is marked for the client like any other change.
            this.Values = items;
            OnPropertyPropagatedOut(RendererName, "Values");

            ObserveHandlerTask(this.ValuesChanged.InvokeAsync(items));
            ObserveHandlerTask(this.ValueChanged.InvokeAsync(this.Value));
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
            if (IsPropDirty("Values"))
            { ser.AddArrayProp("values", this._values.Select(GenericValueToString)); }
            if (IsPropDirty("SelectRef"))
            { ser.AddStringProp("selectRef", this._selectRef); }
            if (IsPropDirty("DeselectRef"))
            { ser.AddStringProp("deselectRef", this._deselectRef); }

        }

    }
}
