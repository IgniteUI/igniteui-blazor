
using Microsoft.AspNetCore.Components;

namespace IgniteUI.Blazor.Controls
{
    /// <summary>
    /// A range slider component used to select two numeric values within a range.
    /// </summary>
    /// <typeparam name="TValue">
    /// The type of <see cref="Lower"/> and <see cref="Upper"/>: <c>int</c>, <c>long</c>, <c>short</c>, <c>float</c>,
    /// <c>double</c>, <c>decimal</c> or the nullable form of one.
    /// </typeparam>
    public partial class IgbRangeSlider<TValue> : IgbSliderBase
    {
        private readonly Type genericType = Nullable.GetUnderlyingType(typeof(TValue)) ?? typeof(TValue);

        /// <summary>Constructs a range slider for a supported numeric TValue.</summary>
        public IgbRangeSlider()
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
        internal override string RendererType { get { return "WebRangeSlider"; } }

        /// <inheritdoc />
        protected override void EnsureModulesLoaded()
        {
            if (!IgbRangeSliderModule.IsLoadRequested(IgBlazor))
            {
                IgbRangeSliderModule.Register(IgBlazor);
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
                return "igc-range-slider";
            }
        }

        private TValue _lower = default!;

        /// <summary>
        /// The current value of the lower thumb.
        /// </summary>
        /// <remarks>
        /// Until it is set, the lower thumb starts at <c>0</c>, clamped to <see cref="IgbSliderBase.LowerBound"/> or
        /// <see cref="IgbSliderBase.Min"/>; with a nullable <typeparamref name="TValue"/>, setting it back to <c>null</c>
        /// keeps the thumb where it is. A <see cref="Change"/> gives it the thumb's value.
        /// </remarks>
        [Parameter]
        public TValue Lower
        {
            get { return this._lower; }
            set
            {
                if (!EqualityComparer<TValue>.Default.Equals(this._lower, value) || !IsPropDirty("Lower"))
                {
                    MarkPropDirty("Lower");
                }
                this._lower = value;

            }
        }
        private TValue _upper = default!;

        /// <summary>
        /// The current value of the upper thumb.
        /// </summary>
        /// <remarks>
        /// Until it is set, and while it is <c>null</c> with a nullable <typeparamref name="TValue"/>, the upper thumb
        /// follows <see cref="IgbSliderBase.UpperBound"/>, or <see cref="IgbSliderBase.Max"/> without a bound.
        /// A <see cref="Change"/> gives it the thumb's value.
        /// </remarks>
        [Parameter]
        public TValue Upper
        {
            get { return this._upper; }
            set
            {
                if (!EqualityComparer<TValue>.Default.Equals(this._upper, value) || !IsPropDirty("Upper"))
                {
                    MarkPropDirty("Upper");
                }
                this._upper = value;

            }
        }

        private EventCallback<TValue>? _lowerChanged = null;

        /// <summary>
        /// Emitted when the user commits a new <see cref="Lower"/> value.
        /// Enables two-way binding through <c>@bind-Lower</c>.
        /// </summary>
        [Parameter]
        public EventCallback<TValue> LowerChanged
        {
            get
            {
                return this._lowerChanged != null ? this._lowerChanged.Value : EventCallback<TValue>.Empty;
            }
            set
            {
                if (value.HasHandler())
                {
                    if (!value.EqualsCompat(_lowerChanged))
                    {
                        this.EnsureChangeHandled();
                        _lowerChanged = value;
                    }
                }
                else
                {
                    _lowerChanged = null;
                }
            }
        }

        private EventCallback<TValue>? _upperChanged = null;

        /// <summary>
        /// Emitted when the user commits a new <see cref="Upper"/> value.
        /// Enables two-way binding through <c>@bind-Upper</c>.
        /// </summary>
        [Parameter]
        public EventCallback<TValue> UpperChanged
        {
            get
            {
                return this._upperChanged != null ? this._upperChanged.Value : EventCallback<TValue>.Empty;
            }
            set
            {
                if (value.HasHandler())
                {
                    if (!value.EqualsCompat(_upperChanged))
                    {
                        this.EnsureChangeHandled();
                        _upperChanged = value;
                    }
                }
                else
                {
                    _upperChanged = null;
                }
            }
        }

        internal void EnsureChangeHandled()
        {
            if (EventCallback<IgbRangeSliderValueEventArgs<TValue>>.Empty.Equals(this.Change))
            {
                this.Change = new EventCallback<IgbRangeSliderValueEventArgs<TValue>>(null, (Action<IgbRangeSliderValueEventArgs<TValue>>)((e) => { }));
                this._change = null;
            }
        }
        private string? _thumbLabelLower;

        /// <summary>
        /// The aria label for the lower thumb.
        /// </summary>
        [Parameter]
        public string? ThumbLabelLower
        {
            get { return this._thumbLabelLower; }
            set
            {
                if (this._thumbLabelLower != value || !IsPropDirty("ThumbLabelLower"))
                {
                    MarkPropDirty("ThumbLabelLower");
                }
                this._thumbLabelLower = value;

            }
        }
        private string? _thumbLabelUpper;

        /// <summary>
        /// The aria label for the upper thumb.
        /// </summary>
        [Parameter]
        public string? ThumbLabelUpper
        {
            get { return this._thumbLabelUpper; }
            set
            {
                if (this._thumbLabelUpper != value || !IsPropDirty("ThumbLabelUpper"))
                {
                    MarkPropDirty("ThumbLabelUpper");
                }
                this._thumbLabelUpper = value;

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

        private EventCallback<IgbRangeSliderValueEventArgs<TValue>>? _input = null;

        /// <summary>
        /// Emitted when a value is changed via thumb drag or keyboard interaction.
        /// </summary>
        [Parameter]
        public EventCallback<IgbRangeSliderValueEventArgs<TValue>> Input
        {
            get
            {
                return this._input != null ? this._input.Value : EventCallback<IgbRangeSliderValueEventArgs<TValue>>.Empty;
            }
            set
            {
                if (value.HasHandler())
                {
                    if (!value.EqualsCompat(_input))
                    {
                        _input = value;
                        this.SetHandler<IgbRangeSliderValueEventArgs<TValue>>(this.RendererName, "Input", value);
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
                    this.SetHandler<IgbRangeSliderValueEventArgs<TValue>>(this.RendererName, "Input", null);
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

        private EventCallback<IgbRangeSliderValueEventArgs<TValue>>? _change = null;

        /// <summary>
        /// Emitted when a value change is committed on a thumb drag end or keyboard interaction.
        /// </summary>
        [Parameter]
        public EventCallback<IgbRangeSliderValueEventArgs<TValue>> Change
        {
            get
            {
                return this._change != null ? this._change.Value : EventCallback<IgbRangeSliderValueEventArgs<TValue>>.Empty;
            }
            set
            {
                if (value.HasHandler())
                {
                    if (!value.EqualsCompat(_change))
                    {
                        _change = value;
                        this.SetHandler<IgbRangeSliderValueEventArgs<TValue>>(this.RendererName, "Change", value, (args) =>
                        {
                            // Copy the committed thumbs back, as IgbSlider does for Value, so Lower and
                            // Upper report where the user left them, not the bound or default values.
                            // Lower and Upper render as attributes, so a parent that passes them one-way
                            // and re-renders with its unchanged values diffs to no update and leaves the
                            // thumbs where the user put them; LowerChanged and UpperChanged let it bind.
                            var detail = args.Detail;
                            if (detail != null)
                            {
                                var lower = detail.Lower;
                                var upper = detail.Upper;
                                // An unset thumb has no value to compare with.
                                var lowerChanged = !IsPropDirty("Lower") || !EqualityComparer<TValue>.Default.Equals(this._lower, lower);
                                var upperChanged = !IsPropDirty("Upper") || !EqualityComparer<TValue>.Default.Equals(this._upper, upper);
                                this.Lower = lower;
                                this.Upper = upper;
                                OnPropertyPropagatedOut(RendererName, "Lower");
                                OnPropertyPropagatedOut(RendererName, "Upper");
                                if (lowerChanged && !EventCallback<TValue>.Empty.Equals(LowerChanged))
                                {
                                    ObserveHandlerTask(LowerChanged.InvokeAsync(lower));
                                }
                                if (upperChanged && !EventCallback<TValue>.Empty.Equals(UpperChanged))
                                {
                                    ObserveHandlerTask(UpperChanged.InvokeAsync(upper));
                                }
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
                    this.SetHandler<IgbRangeSliderValueEventArgs<TValue>>(this.RendererName, "Change", null);
                    this.OnRefChanged("Change", null, null, true, false, (refName, oldValue, newValue) =>
                    {
                        this._changeRef = null;
                        this.MarkPropDirty("ChangeRef");
                    });
                }
            }
        }

        internal override void SerializeCore(RendererSerializer ser)
        {
            base.SerializeCore(ser);

            if (IsPropDirty("Lower"))
            { AddNumericValue(ser, "lower", this._lower); }
            if (IsPropDirty("Upper"))
            { AddNumericValue(ser, "upper", this._upper); }
            if (IsPropDirty("ThumbLabelLower"))
            { ser.AddStringProp("thumbLabelLower", this._thumbLabelLower); }
            if (IsPropDirty("ThumbLabelUpper"))
            { ser.AddStringProp("thumbLabelUpper", this._thumbLabelUpper); }
            if (IsPropDirty("InputRef"))
            { ser.AddStringProp("inputRef", this._inputRef); }
            if (IsPropDirty("ChangeRef"))
            { ser.AddStringProp("changeRef", this._changeRef); }

        }

    }
}
