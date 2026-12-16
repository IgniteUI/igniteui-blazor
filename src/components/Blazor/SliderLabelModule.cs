namespace IgniteUI.Blazor.Controls
{
    /// <summary>
    /// Provides the module for the <see cref="IgbSliderLabel"/> child component of <see cref="IgbSlider{TValue}"/> or <see cref="IgbRangeSlider{TValue}"/>. The parent handles its resources, so registering this module has no effect and is no longer required.
    /// </summary>
    [Obsolete("Registering IgbSliderLabelModule is no longer required, has no effect and can be safely removed.")]
    [IgbModule<IgbSliderLabelModule>]
    public partial class IgbSliderLabelModule : IIgbModule
    {
        /// <summary>
        /// No-op.
        /// </summary>
        public static void Register(IIgniteUIBlazor runtime)
        {
        }

        internal static void MarkIsLoadRequested(IIgniteUIBlazor runtime)
        {
        }

        internal static bool IsLoadRequested(IIgniteUIBlazor runtime)
        {
            return true;
        }
    }
}
