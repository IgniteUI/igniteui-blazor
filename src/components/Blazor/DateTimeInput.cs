using System.Linq.Expressions;
using Microsoft.AspNetCore.Components;

namespace IgniteUI.Blazor.Controls
{
    /// <summary>
    /// A date time input is an input field that lets you set and edit the date and time in a chosen input element
    /// using customizable display and input formats.
    /// </summary>
    /// <typeparam name="TValue"><see cref="DateTime"/>, <c>DateTime?</c> or an ISO 8601 <c>string</c>.</typeparam>
    public partial class IgbDateTimeInput<TValue> : IgbDateTimeInputBase<TValue>
    {
        /// <inheritdoc />
        internal override string RendererType { get { return "WebDateTimeInput"; } }

        internal override Type GenericType => Nullable.GetUnderlyingType(typeof(TValue)) ?? typeof(TValue);

        /// <summary>
        /// Constructs an instance of <see cref="IgbDateTimeInput{TValue}"/>.
        /// </summary>
        public IgbDateTimeInput()
        {
            if (GenericType != typeof(DateTime) &&
                GenericType != typeof(string))
            {
                throw new InvalidOperationException($"Unsupported {GetType()} type param '{GenericType}'.");
            }
        }

        /// <inheritdoc />
        protected override void EnsureModulesLoaded()
        {
            if (!IgbDateTimeInputModule.IsLoadRequested(IgBlazor))
            {
                IgbDateTimeInputModule.Register(IgBlazor);
            }
        }

        /// <inheritdoc />
        private protected override string DirectRenderElementName
        {
            get
            {
                return "igc-date-time-input";
            }
        }

        private TValue? _value = default!;

        /// <summary>
        /// The value of the input.
        /// </summary>
        [Parameter]
        public TValue? Value
        {
            get { return this._value; }
            set
            {
                if (!EqualityComparer<TValue?>.Default.Equals(this._value, value) || !IsPropDirty("Value"))
                {
                    MarkPropDirty("Value");
                }
                this._value = value;

            }
        }

        /// <summary>
        /// Returns the current value of the input.
        /// </summary>
        public async Task<TValue?> GetCurrentValueAsync()
        {
            var iv = await InvokeMethod("p:Value", [], []);
            return GenericValueFromEventJson<TValue>(iv);
        }

        /// <summary>
        /// Returns the current value of the input.
        /// </summary>
        public TValue? GetCurrentValue()
        {
            var iv = InvokeMethodSync("p:Value", [], []);
            return GenericValueFromEventJson<TValue>(iv);
        }

        /// <summary>
        /// Increments a date/time portion.
        /// </summary>
        public async Task StepUpAsync(DatePart? datePart = null, double delta = -1)
        {
            await InvokeMethod("stepUp", new object?[] { ObjectToParam(datePart, typeof(DatePart)), delta }, new string[] { "Json", "Number" });
        }

        /// <summary>
        /// Increments a date/time portion.
        /// </summary>
        public void StepUp(DatePart? datePart = null, double delta = -1)
        {
            InvokeMethodSync("stepUp", new object?[] { ObjectToParam(datePart, typeof(DatePart)), delta }, new string[] { "Json", "Number" });
        }

        /// <summary>
        /// Decrements a date/time portion.
        /// </summary>
        public async Task StepDownAsync(DatePart? datePart = null, double delta = -1)
        {
            await InvokeMethod("stepDown", new object?[] { ObjectToParam(datePart, typeof(DatePart)), delta }, new string[] { "Json", "Number" });
        }

        /// <summary>
        /// Decrements a date/time portion.
        /// </summary>
        public void StepDown(DatePart? datePart = null, double delta = -1)
        {
            InvokeMethodSync("stepDown", new object?[] { ObjectToParam(datePart, typeof(DatePart)), delta }, new string[] { "Json", "Number" });
        }

        /// <summary>
        /// Set by <c>@bind-Value</c>, to notify an enclosing <c>EditForm</c> of changes.
        /// </summary>
        [Parameter]
        public Expression<Func<TValue?>>? ValueExpression { get; set; }

        private EventCallback<TValue?>? _valueChanged = null;

        /// <summary>
        /// Emitted when the Value property changes.
        /// Enables two-way binding through <c>@bind-Value</c>.
        /// </summary>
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

        private string? _inputOcurredRef = null;
        private string? _inputOcurredScript = null;

        /// <summary>
        /// Name of a client-side function that handles the <see cref="InputOcurred"/> event in the browser instead.
        /// </summary>
        /// <remarks>
        /// Register the function on the client like<br/>
        /// <c>import { registerScript } from './_content/IgniteUI.Blazor/api.js';</c><br/>
        /// <c>registerScript("MyHandler", (args) => { })</c>.
        /// </remarks>
        [Parameter]
        public string? InputOcurredScript
        {

            set
            {
                if (value != this._inputOcurredScript)
                {
                    this._inputOcurredScript = value;
                    this.OnRefChanged("InputOcurred", null, value, true, false, (string refName, object? oldValue, object? newValue) =>
                    {
                        this._inputOcurredRef = refName;
                        this.MarkPropDirty("InputOcurredRef");
                    });
                }
            }
            get
            {
                return this._inputOcurredScript;
            }
        }

        private EventCallback<IgbComponentValueChangedEventArgs>? _inputOcurred = null;

        /// <summary>
        /// Emitted when the control input receives user input.
        /// </summary>
        [Parameter]
        public EventCallback<IgbComponentValueChangedEventArgs> InputOcurred
        {
            get
            {
                return this._inputOcurred != null ? this._inputOcurred.Value : EventCallback<IgbComponentValueChangedEventArgs>.Empty;
            }
            set
            {
                if (value.HasHandler())
                {
                    if (!value.EqualsCompat(_inputOcurred))
                    {
                        _inputOcurred = value;
                        this.SetHandler<IgbComponentValueChangedEventArgs>(this.RendererName, "InputOcurred", value);
                        this.OnRefChanged("InputOcurred", null, "event:::InputOcurred", true, false, (refName, oldValue, newValue) =>
                        {
                            this._inputOcurredRef = refName;
                            this.MarkPropDirty("InputOcurredRef");
                        });
                    }
                }
                else
                {
                    _inputOcurred = null;
                    this.SetHandler<IgbComponentValueChangedEventArgs>(this.RendererName, "InputOcurred", null);
                    this.OnRefChanged("InputOcurred", null, null, true, false, (refName, oldValue, newValue) =>
                    {
                        this._inputOcurredRef = null;
                        this.MarkPropDirty("InputOcurredRef");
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

        private EventCallback<IgbComponentDateValueChangedEventArgs<TValue?>>? _change = null;

        /// <summary>
        /// Emitted when the user modifies and commits the component's value.
        /// </summary>
        [Parameter]
        public EventCallback<IgbComponentDateValueChangedEventArgs<TValue?>> Change
        {
            get
            {
                return this._change != null ? this._change.Value : EventCallback<IgbComponentDateValueChangedEventArgs<TValue?>>.Empty;
            }
            set
            {
                if (value.HasHandler())
                {
                    if (!value.EqualsCompat(_change))
                    {
                        _change = value;
                        this.SetHandler<IgbComponentDateValueChangedEventArgs<TValue?>>(this.RendererName, "Change", value, (args) =>
                        {
                            var newValueValue = default(TValue);

                            {
                                newValueValue = args.Detail;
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

                            if (!EventCallback<TValue?>.Empty.Equals(ValueChanged))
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
                    this.SetHandler<IgbComponentDateValueChangedEventArgs<TValue?>>(this.RendererName, "Change", null);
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
            if (EventCallback<IgbComponentDateValueChangedEventArgs<TValue?>>.Empty.Equals(this.Change))
            {
                this.Change = new EventCallback<IgbComponentDateValueChangedEventArgs<TValue?>>(null, (Action<IgbComponentDateValueChangedEventArgs<TValue?>>)((e) => { }));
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

        internal override void SerializeCore(RendererSerializer ser)
        {
            base.SerializeCore(ser);

            if (IsPropDirty("Value"))
            { AddGenericValue(ser, "value", this._value); }
            if (IsPropDirty("InputOcurredRef"))
            { ser.AddStringProp("inputOcurredRef", this._inputOcurredRef); }
            if (IsPropDirty("ChangeRef"))
            { ser.AddStringProp("changeRef", this._changeRef); }
            if (IsPropDirty("FocusRef"))
            { ser.AddStringProp("focusRef", this._focusRef); }
            if (IsPropDirty("BlurRef"))
            { ser.AddStringProp("blurRef", this._blurRef); }

        }

    }
}
