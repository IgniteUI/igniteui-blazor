namespace IgniteUI.Blazor.Controls
{
    /// <summary>
    /// Event arguments for the <see cref="IgbRangeSlider{TValue}"/> value events, such as
    /// <see cref="IgbRangeSlider{TValue}.Input"/> and <see cref="IgbRangeSlider{TValue}.Change"/>.
    /// </summary>
    [Obsolete("Use IgbRangeSliderValueEventArgs<TValue>, with the TValue of the range slider.")]
    public partial class IgbRangeSliderValueEventArgs : BaseJsonSerializable
    {
        /// <inheritdoc />
        internal override string RendererType { get { return "WebRangeSliderValueEventArgs"; } }

        private IgbRangeSliderValue _detail = new IgbRangeSliderValue();

        /// <summary>
        /// The lower and upper thumb values of the range slider.
        /// </summary>
        public IgbRangeSliderValue Detail
        {
            get { return this._detail; }
            set
            {
                MarkPropDirty("Detail");
                if (this._detail != null)
                {
                    this.DetachChild(this._detail);
                }
                this._detail = value;
                if (value != null)
                {
                    this.AttachChild(value);
                }
            }

        }

        internal override void SerializeCore(RendererSerializer ser)
        {
            base.SerializeCore(ser);

            if (IsPropDirty("Detail"))
            { ser.AddSerializableProp("detail", this._detail); }

        }

        /// <inheritdoc />
        internal override void ToEventJson(IgbComponentBase control, Dictionary<string, object?> args)
        {
            base.ToEventJson(control, args);

            if (IsPropDirty("Detail"))
            { args["detail"] = ObjectToParam(this._detail); }

        }

        /// <inheritdoc />
        internal override void FromEventJson(IgbComponentBase control, Dictionary<string, object?>? args)
        {
            base.FromEventJson(control, args);
            this.SuppressParentNotify = true;

            if (args != null && args.TryGetValue("detail", out var detailObj) && ConvertReturnValue(detailObj, "RangeSliderValue", true) is IgbRangeSliderValue detail)
            { this.Detail = detail; }

            this.SuppressParentNotify = false;
        }

    }

#pragma warning disable CS0618 // The obsolete base keeps handlers written against IgbRangeSliderValueEventArgs binding to the value events.
    /// <summary>
    /// Event arguments for the <see cref="IgbRangeSlider{TValue}"/> value events, with the thumb values in its <c>TValue</c>.
    /// </summary>
    /// <typeparam name="TValue">The <c>TValue</c> of the range slider.</typeparam>
    public partial class IgbRangeSliderValueEventArgs<TValue> : IgbRangeSliderValueEventArgs
    {
        /// <summary>Constructs the event arguments.</summary>
        public IgbRangeSliderValueEventArgs()
        {
            base.Detail = new IgbRangeSliderValue<TValue>();
        }

        /// <summary>
        /// The lower and upper thumb values of the range slider.
        /// </summary>
        public new IgbRangeSliderValue<TValue> Detail
        {
            get { return (IgbRangeSliderValue<TValue>)base.Detail; }
            set { base.Detail = value; }
        }

        /// <inheritdoc />
        internal override void FromEventJson(IgbComponentBase control, Dictionary<string, object?>? args)
        {
            base.FromEventJson(control, args);

            if (base.Detail is not IgbRangeSliderValue<TValue>)
            {
                var read = base.Detail;
                IgbRangeSliderValue typed = new IgbRangeSliderValue<TValue>();
                typed.Lower = read.Lower;
                typed.Upper = read.Upper;
                this.SuppressParentNotify = true;
                base.Detail = typed;
                this.SuppressParentNotify = false;
            }
        }
    }
#pragma warning restore CS0618
}
