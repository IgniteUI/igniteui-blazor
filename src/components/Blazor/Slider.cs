using System.Linq.Expressions;
using Microsoft.AspNetCore.Components;

namespace IgniteUI.Blazor.Controls
{
    /// <summary>
    /// A slider component used to select numeric value within a range.
    /// </summary>
    /// <typeparam name="TValue"><c>int</c>, <c>long</c>, <c>short</c>, <c>float</c>, <c>double</c> or <c>decimal</c>.</typeparam>
    public partial class IgbSlider<TValue> : IgbSliderBase
    {
        private readonly Type genericType = Nullable.GetUnderlyingType(typeof(TValue)) ?? typeof(TValue);

        /// <summary>Constructs a slider for a supported numeric TValue.</summary>
        public IgbSlider()
        {
            if (genericType != typeof(int) &&
                genericType != typeof(long) &&
                genericType != typeof(short) &&
                genericType != typeof(float) &&
                genericType != typeof(double) &&
                genericType != typeof(decimal))
            {
                throw new InvalidOperationException($"Unsupported {GetType()} type param '{genericType}'.");
            }
        }

        /// <inheritdoc />
        internal override string RendererType { get { return "WebSlider"; } }

        /// <inheritdoc />
        protected override void EnsureModulesLoaded()
        {
            if (!IgbSliderModule.IsLoadRequested(IgBlazor))
            {
                IgbSliderModule.Register(IgBlazor);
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
                return "igc-slider";
            }
        }

        private TValue _value = default!;

        /// <summary>
        /// The current value of the component.
        /// </summary>
        [Parameter]
        public TValue Value
        {
            get { return this._value; }
            set
            {
                if (!EqualityComparer<TValue>.Default.Equals(this._value, value) || !IsPropDirty("Value"))
                {
                    MarkPropDirty("Value");
                }
                this._value = value;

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

        /// <summary>
        /// Gets the current value of the component.
        /// </summary>
        public async Task<TValue> GetCurrentValueAsync()
        {
            var iv = await InvokeMethod("p:Value", new object?[] { }, new string[] { });
            return ConvertToNumericValue<TValue>(iv, genericType)!;
        }

        /// <summary>
        /// Gets the current value of the component.
        /// </summary>
        public TValue GetCurrentValue()
        {
            var iv = InvokeMethodSync("p:Value", new object?[] { }, new string[] { });
            return ConvertToNumericValue<TValue>(iv, genericType)!;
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

        /// <summary>
        /// Increments the value of the slider by <c>stepIncrement * step</c>, where
        /// <paramref name="stepIncrement"/> defaults to 1.
        /// </summary>
        /// <param name="stepIncrement">Optional step increment. If no parameter is passed, it defaults to 1.</param>
        public async Task StepUpAsync(double stepIncrement = 1)
        {
            await InvokeMethod("stepUp", new object?[] { stepIncrement }, new string[] { "Number" });
        }

        /// <summary>
        /// Increments the value of the slider by <c>stepIncrement * step</c>, where
        /// <paramref name="stepIncrement"/> defaults to 1.
        /// </summary>
        /// <param name="stepIncrement">Optional step increment. If no parameter is passed, it defaults to 1.</param>
        public void StepUp(double stepIncrement = 1)
        {
            InvokeMethodSync("stepUp", new object?[] { stepIncrement }, new string[] { "Number" });
        }
        /// <summary>
        /// Decrements the value of the slider by <c>stepDecrement * step</c>, where
        /// <paramref name="stepDecrement"/> defaults to 1.
        /// </summary>
        /// <param name="stepDecrement">Optional step decrement. If no parameter is passed, it defaults to 1.</param>
        public async Task StepDownAsync(double stepDecrement = 1)
        {
            await InvokeMethod("stepDown", new object?[] { stepDecrement }, new string[] { "Number" });
        }

        /// <summary>
        /// Decrements the value of the slider by <c>stepDecrement * step</c>, where
        /// <paramref name="stepDecrement"/> defaults to 1.
        /// </summary>
        /// <param name="stepDecrement">Optional step decrement. If no parameter is passed, it defaults to 1.</param>
        public void StepDown(double stepDecrement = 1)
        {
            InvokeMethodSync("stepDown", new object?[] { stepDecrement }, new string[] { "Number" });
        }
        /// <summary>
        /// Checks the validity of the control and shows the browser message if it is invalid.
        /// </summary>
        public async Task<bool> ReportValidityAsync()
        {
            var iv = await InvokeMethod("reportValidity", new object?[] { }, new string[] { });
            return ReturnToBoolean(iv);
        }

        /// <summary>
        /// Checks the validity of the control and shows the browser message if it is invalid.
        /// </summary>
        public bool ReportValidity()
        {
            var iv = InvokeMethodSync("reportValidity", new object?[] { }, new string[] { });
            return ReturnToBoolean(iv);
        }
        /// <summary>
        /// Checks the validity of the control and emits the invalid event if it is invalid.
        /// </summary>
        public async Task<bool> CheckValidityAsync()
        {
            var iv = await InvokeMethod("checkValidity", new object?[] { }, new string[] { });
            return ReturnToBoolean(iv);
        }

        /// <summary>
        /// Checks the validity of the control and emits the invalid event if it is invalid.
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
        public Expression<Func<TValue>>? ValueExpression { get; set; }

        private EventCallback<TValue>? _valueChanged = null;

        /// <summary>
        /// Emitted when the Value property changes.
        /// Enables two-way binding through <c>@bind-Value</c>.
        /// </summary>
        [Parameter]
        public EventCallback<TValue> ValueChanged
        {
            get
            {
                return this._valueChanged != null ? this._valueChanged.Value : EventCallback<TValue>.Empty;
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

        private string? _inputRef = null;
        private string? _inputScript = null;

        /// <summary>
        /// Name of a client-side function that handles the <see cref="Input"/> event in the browser instead.
        /// </summary>
        /// <remarks>
        /// Register the function on the client like<br/>
        /// <c>import { registerScript } from './_content/IgniteUI.Blazor/api.js';</c><br/>
        /// <c>registerScript("MyHandler", (args) => { })</c>.
        /// </remarks>
        [Parameter]
        public string? InputScript
        {

            set
            {
                if (value != this._inputScript)
                {
                    this._inputScript = value;
                    this.OnRefChanged("Input", null, value, true, false, (string refName, object? oldValue, object? newValue) =>
                    {
                        this._inputRef = refName;
                        this.MarkPropDirty("InputRef");
                    });
                }
            }
            get
            {
                return this._inputScript;
            }
        }

        private EventCallback<IgbNumberEventArgs<TValue>>? _input = null;

        /// <summary>
        /// Emitted when a value is changed via thumb drag or keyboard interaction.
        /// </summary>
        [Parameter]
        public EventCallback<IgbNumberEventArgs<TValue>> Input
        {
            get
            {
                return this._input != null ? this._input.Value : EventCallback<IgbNumberEventArgs<TValue>>.Empty;
            }
            set
            {
                if (value.HasHandler())
                {
                    if (!value.EqualsCompat(_input))
                    {
                        _input = value;
                        this.SetHandler<IgbNumberEventArgs<TValue>>(this.RendererName, "Input", value);
                        this.OnRefChanged("Input", null, "event:::Input", true, false, (refName, oldValue, newValue) =>
                        {
                            this._inputRef = refName;
                            this.MarkPropDirty("InputRef");
                        });
                    }
                }
                else
                {
                    _input = null;
                    this.SetHandler<IgbNumberEventArgs<TValue>>(this.RendererName, "Input", null);
                    this.OnRefChanged("Input", null, null, true, false, (refName, oldValue, newValue) =>
                    {
                        this._inputRef = null;
                        this.MarkPropDirty("InputRef");
                    });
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

        private EventCallback<IgbNumberEventArgs<TValue>>? _change = null;

        /// <summary>
        /// Emitted when a value change is committed on a thumb drag end or keyboard interaction.
        /// </summary>
        [Parameter]
        public EventCallback<IgbNumberEventArgs<TValue>> Change
        {
            get
            {
                return this._change != null ? this._change.Value : EventCallback<IgbNumberEventArgs<TValue>>.Empty;
            }
            set
            {
                if (value.HasHandler())
                {
                    if (!value.EqualsCompat(_change))
                    {
                        _change = value;
                        this.SetHandler<IgbNumberEventArgs<TValue>>(this.RendererName, "Change", value, (args) =>
                        {
                            var newValueValue = args.Detail;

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

                            if (!EventCallback<TValue>.Empty.Equals(ValueChanged))
                            {
                                var task = ValueChanged.InvokeAsync(newValueValue);
                                ObserveHandlerTask(task);
                                NotifyFieldChanged(ValueExpression);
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
                    this.SetHandler<IgbNumberEventArgs<TValue>>(this.RendererName, "Change", null);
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
            if (EventCallback<IgbNumberEventArgs<TValue>>.Empty.Equals(this.Change))
            {
                this.Change = new EventCallback<IgbNumberEventArgs<TValue>>(null, (Action<IgbNumberEventArgs<TValue>>)((e) => { }));
                this._change = null;
            }
        }

        internal override void SerializeCore(RendererSerializer ser)
        {
            base.SerializeCore(ser);

            if (IsPropDirty("Value"))
            { AddNumericValue(ser, "value", this._value); }
            if (IsPropDirty("Name"))
            { ser.AddStringProp("formName", this._name); }
            if (IsPropDirty("Invalid"))
            { ser.AddBooleanProp("invalid", this._invalid); }
            if (IsPropDirty("InputRef"))
            { ser.AddStringProp("inputRef", this._inputRef); }
            if (IsPropDirty("ChangeRef"))
            { ser.AddStringProp("changeRef", this._changeRef); }

        }

    }

}
