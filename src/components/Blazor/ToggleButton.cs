using Microsoft.AspNetCore.Components;

namespace IgniteUI.Blazor.Controls
{
    /// <summary>
    /// The <see cref="IgbToggleButton{TValue}"/> wraps a native button element and exposes additional
    /// <see cref="Value"/> and <see cref="Selected"/> properties.
    /// It is used in the context of an <see cref="IgbButtonGroup{TValue}"/> to facilitate the creation of
    /// group/toolbar like UX behaviors.
    /// </summary>
    /// <typeparam name="TValue">The type of the button's value, which inside an <see cref="IgbButtonGroup{TValue}"/> is the group's: <c>string</c>, <c>char</c>, <c>bool</c>, an enum, or a numeric type such as <c>int</c> or <c>double</c>, or their nullable forms.</typeparam>
    public partial class IgbToggleButton<TValue> : IgbComponentBase
    {
        /// <inheritdoc />
        internal override string RendererType { get { return "WebToggleButton"; } }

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
                return "igc-toggle-button";
            }
        }

        /// <inheritdoc />
        private protected override ControlEventBehavior DefaultEventBehavior
        {
            get { return ControlEventBehavior.Immediate; }
        }

        private TValue? _value;

        /// <summary>
        /// The value of the control.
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
        private bool _selected = false;

        /// <summary>
        /// Determines whether the button is selected.
        /// </summary>
        [Parameter]
        public bool Selected
        {
            get { return this._selected; }
            set
            {
                if (this._selected != value || !IsPropDirty("Selected"))
                {
                    MarkPropDirty("Selected");
                }
                this._selected = value;

            }
        }
        private bool _disabled = false;

        /// <summary>
        /// Determines whether the button is disabled.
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

        /// <summary>
        /// Sets focus on the button.
        /// </summary>

        [WCWidgetMemberName("Focus")]
        public async Task FocusComponentAsync(IgbFocusOptions options)
        {
            await InvokeMethod("focus", new object?[] { ObjectToParam(options) }, new string[] { "Json" });
        }

        /// <summary>
        /// Sets focus on the button.
        /// </summary>
        [WCWidgetMemberName("Focus")]
        public void FocusComponent(IgbFocusOptions options)
        {
            InvokeMethodSync("focus", new object?[] { ObjectToParam(options) }, new string[] { "Json" });
        }
        /// <summary>
        /// Removes focus from the button.
        /// </summary>

        [WCWidgetMemberName("Blur")]
        public async Task BlurComponentAsync()
        {
            await InvokeMethod("blur", new object?[] { }, new string[] { });
        }

        /// <summary>
        /// Removes focus from the button.
        /// </summary>
        [WCWidgetMemberName("Blur")]
        public void BlurComponent()
        {
            InvokeMethodSync("blur", new object?[] { }, new string[] { });
        }
        /// <summary>
        /// Simulates a mouse click on the button.
        /// </summary>
        public async Task ClickAsync()
        {
            await InvokeMethod("click", new object?[] { }, new string[] { });
        }

        /// <summary>
        /// Simulates a mouse click on the button.
        /// </summary>
        public void Click()
        {
            InvokeMethodSync("click", new object?[] { }, new string[] { });
        }

        internal override void SerializeCore(RendererSerializer ser)
        {
            base.SerializeCore(ser);

            if (IsPropDirty("Value"))
            { AddGenericValue(ser, "value", this._value); }
            if (IsPropDirty("Selected"))
            { ser.AddBooleanProp("selected", this._selected); }
            if (IsPropDirty("Disabled"))
            { ser.AddBooleanProp("disabled", this._disabled); }

        }

    }
}
