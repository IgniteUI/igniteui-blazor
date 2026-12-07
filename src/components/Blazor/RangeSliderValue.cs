namespace IgniteUI.Blazor.Controls
{
    /// <summary>
    /// The pair of thumb values carried by the <see cref="IgbRangeSlider{TValue}"/> value events.
    /// </summary>
    [Obsolete("Use IgbRangeSliderValue<TValue>, with the TValue of the range slider.")]
    public partial class IgbRangeSliderValue : BaseJsonSerializable
    {
        /// <inheritdoc />
        internal override string RendererType { get { return "WebRangeSliderValue"; } }

        private double _lower = 0;

        /// <summary>
        /// The value of the lower thumb.
        /// </summary>
        public double Lower
        {
            get { return this._lower; }
            set
            {
                if (this._lower != value || !IsPropDirty("Lower"))
                {
                    MarkPropDirty("Lower");
                }
                this._lower = value;

            }
        }
        private double _upper = 0;

        /// <summary>
        /// The value of the upper thumb.
        /// </summary>
        public double Upper
        {
            get { return this._upper; }
            set
            {
                if (this._upper != value || !IsPropDirty("Upper"))
                {
                    MarkPropDirty("Upper");
                }
                this._upper = value;

            }
        }

        internal override void SerializeCore(RendererSerializer ser)
        {
            base.SerializeCore(ser);

            if (IsPropDirty("Lower"))
            { ser.AddNumberProp("lower", this._lower); }
            if (IsPropDirty("Upper"))
            { ser.AddNumberProp("upper", this._upper); }

        }

        /// <inheritdoc />
        internal override void ToEventJson(IgbComponentBase control, Dictionary<string, object?> args)
        {
            base.ToEventJson(control, args);

            if (IsPropDirty("Lower"))
            { args["lower"] = (this._lower).ToString(); }
            if (IsPropDirty("Upper"))
            { args["upper"] = (this._upper).ToString(); }

        }

        /// <inheritdoc />
        internal override void FromEventJson(IgbComponentBase control, Dictionary<string, object?>? args)
        {
            base.FromEventJson(control, args);
            this.SuppressParentNotify = true;

            if (args != null && args.TryGetValue("lower", out var lowerObj))
            { this.Lower = ReturnToDouble(lowerObj); }
            if (args != null && args.TryGetValue("upper", out var upperObj))
            { this.Upper = ReturnToDouble(upperObj); }

            this.SuppressParentNotify = false;
        }

    }

#pragma warning disable CS0618 // The obsolete base is what IgbRangeSliderValueEventArgs.Detail returns to handlers written against it.
    /// <summary>
    /// The pair of thumb values in the <c>TValue</c> of the <see cref="IgbRangeSlider{TValue}"/> that raises the event.
    /// </summary>
    /// <typeparam name="TValue">The <c>TValue</c> of the range slider.</typeparam>
    public partial class IgbRangeSliderValue<TValue> : IgbRangeSliderValue
#pragma warning restore CS0618
    {
        private static readonly Type genericType = Nullable.GetUnderlyingType(typeof(TValue)) ?? typeof(TValue);

        /// <summary>
        /// The value of the lower thumb.
        /// </summary>
        public new TValue Lower
        {
            get { return ToValue(base.Lower); }
            set { base.Lower = ToDouble(value); }
        }

        /// <summary>
        /// The value of the upper thumb.
        /// </summary>
        public new TValue Upper
        {
            get { return ToValue(base.Upper); }
            set { base.Upper = ToDouble(value); }
        }

        private static TValue ToValue(double value)
        {
            return (TValue)Convert.ChangeType(value, genericType, System.Globalization.CultureInfo.InvariantCulture);
        }

        private static double ToDouble(TValue value)
        {
            return value is null ? 0 : Convert.ToDouble(value, System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}
