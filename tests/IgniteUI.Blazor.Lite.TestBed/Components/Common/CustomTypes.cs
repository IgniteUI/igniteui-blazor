using IgniteUI.Blazor.Controls;

#pragma warning disable BL0005
namespace IgniteUI.Blazor.Lite.TestBed.Components.Common
{
    public static class CustomTypes
    {

        public static readonly Dictionary<string, object> PredefinedTypes
    = new Dictionary<string, object> {
        {
            "IgbDateRangeDescriptor", new IgbDateRangeDescriptor(){
                DateRange = new DateTime[1] { DateTime.Now.ToUniversalTime() },
                RangeType = DateRangeType.Specific
            }
        },
        {
         "IgbChatOptions", new IgbChatOptions()
            {
                CurrentUserId = "user1",
                DisableAutoScroll = false,
                DisableInputAttachments = false,
                IsTyping = false,
                HeaderText = "Chat Header",
                InputPlaceholder = "Type a message...",
                Suggestions = new string[] { "Suggestion 1", "Suggestion 2" },
                SuggestionsPosition = ChatSuggestionsPosition.BelowMessages,
                StopTypingDelay = 2000,
                AdoptRootStyles = true,
                Renderers = new IgbChatRenderers()

            }
        },
        {
            // Intl.NumberFormat throws on values outside each option's range, and the comparison
            // includes every value-type option, so those are all set.
            "IgbNumberFormatOptions", new IgbNumberFormatOptions()
            {
                Style = "percent",
                UseGrouping = NumberFormatGrouping.Always,
                MinimumIntegerDigits = 1,
                MinimumFractionDigits = 0,
                MaximumFractionDigits = 1,
                MinimumSignificantDigits = 1,
                MaximumSignificantDigits = 3,
            }
        },
        };

        public static readonly Dictionary<string, object[]> PredefinedMethodArgs = new Dictionary<string, object[]>
        {
             { "RegisterIconAsync", ["customIcon", "filter-solid.svg", "collection"] },
             { "RegisterIconFromTextAsync", ["customIcon2", "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 512 512\"><!--!Font Awesome Free 6.7.1 by @fontawesome - https://fontawesome.com License - https://fontawesome.com/license/free Copyright 2024 Fonticons, Inc.--><path d=\"M3.9 54.9C10.5 40.9 24.5 32 40 32l432 0c15.5 0 29.5 8.9 36.1 22.9s4.6 30.5-5.2 42.5L320 320.9 320 448c0 12.1-6.8 23.2-17.7 28.6s-23.8 4.3-33.5-3l-64-48c-8.1-6-12.8-15.5-12.8-25.6l0-79.1L9 97.3C-.7 85.4-2.8 68.8 3.9 54.9z\"/></svg>", "collection"]},
             { "LoadLayoutAsync", ["[]"] },
             // Targets the index-only overload; the ScrollIntoViewOptions overload takes CSS enum
             // strings the generic sweep cannot generate, so it is covered by the unit contract.
             { "ScrollToIndexAsync", [1] },
        };

        /// <summary>
        /// Event details for events whose detail is an object the sweep cannot sample, keyed by
        /// "{Component}.{Event}". Without one the event is dispatched with an empty detail, which a
        /// wrapper that copies the detail back into its state reads as zeros.
        /// </summary>
        public static readonly Dictionary<string, object> PredefinedEventDetails = new Dictionary<string, object>
        {
            // The range slider copies the committed thumbs back into Lower and Upper. Report the
            // thumbs where they start (Min and Max), so the event does not pin Upper to 0 and make
            // the client clamp every later Lower to it.
            { "IgbRangeSlider.Change", new Dictionary<string, object> { { "lower", 0.0 }, { "upper", 100.0 } } },
        };

        public static readonly Dictionary<string, object> PredefinedPropertyValues = new Dictionary<string, object>
        {
            { "Step", 0.5 },
            { "Locale", "en" },
            { "VisibleMonths", 2.0 },
            // prompt needs to be a single symbol
            { "Prompt", "/" },
            { "StartMinSize", "100px" },
            { "StartMaxSize", "500px" },
            { "EndMinSize", "100px" },
            { "EndMaxSize", "500px" },
            { "StartSize", "50%" },
            { "EndSize", "50%" },
        };

        /// <summary>
        /// Predefined values for properties that only make sense on one component, keyed by
        /// "{Component}.{Property}". <see cref="PredefinedPropertyValues"/> matches on the property
        /// name alone, so a name shared by several components - Value, for one, is a string here but
        /// a double on the sliders and a DateTime on the pickers - has to be scoped to its component.
        /// </summary>
        public static readonly Dictionary<string, object> PredefinedComponentPropertyValues = new Dictionary<string, object>
        {
            // The generic sample string is not a valid CSS color and the component clears invalid
            // values by design. A full-alpha lowercase hex round-trips verbatim in the default format.
            { "IgbColorPicker.Value", "#875fc4" },
            { "IgbSelect.Value", "integration-value" },
            { "IgbSelectItem.Value", "integration-item-value" },
        };
    }
}
#pragma warning restore BL0005
