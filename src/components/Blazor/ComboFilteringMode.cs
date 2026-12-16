namespace IgniteUI.Blazor.Controls
{
    /// <summary>
    /// Where the data operations of an <see cref="IgbCombo{TValue, TItem}"/> run: filtering and loading.
    /// </summary>
    public enum ComboFilteringMode
    {
        /// <summary>The combo holds all its data and filters it as the user types.</summary>
        Local,
        /// <summary>
        /// The application filters and loads the data. Handle <see cref="IgbCombo{TValue, TItem}.SearchInput"/> to search
        /// on the server and set <see cref="IgbCombo{TValue, TItem}.Data"/> to the results, and handle
        /// <see cref="IgbCombo{TValue, TItem}.DataRequest"/> to append more items when the user scrolls near the end.
        /// </summary>
        Remote

    }
}
