using BlazingStory.ToolKit.Icons;

namespace IgniteUI.Blazor.Stories.Components.Addons.IgniteUIGlobals;

/// <summary>
/// One choice of a global setting, such as the "Bootstrap" theme.
/// </summary>
/// <param name="Value">The value sent to the preview frame.</param>
/// <param name="Title">The text shown in the toolbar and in the menu.</param>
internal record IgniteUIGlobalOption(string Value, string Title);

/// <summary>
/// A global setting of the Ignite UI components that the toolbar switches and the preview frame applies.
/// </summary>
/// <param name="Key">The key of the global argument.</param>
/// <param name="Title">The tooltip of the toolbar button.</param>
/// <param name="Icon">The icon of the toolbar button.</param>
/// <param name="Options">The choices, the first of which is the default.</param>
internal record IgniteUIGlobalSetting(string Key, string Title, SvgIconType Icon, IReadOnlyList<IgniteUIGlobalOption> Options)
{
    /// <summary>
    /// Gets the value of the default choice.
    /// </summary>
    public string DefaultValue => this.Options[0].Value;

    /// <summary>
    /// Gets the key of the local storage item that keeps the selected value.
    /// </summary>
    public string StorageKey => $"IgniteUI.Stories.{this.Key}";

    /// <summary>
    /// Gets the choice that has the given value, or the default choice when no choice has it.
    /// </summary>
    /// <param name="value">The value to look up.</param>
    public IgniteUIGlobalOption GetOption(string? value) =>
        this.Options.FirstOrDefault(option => option.Value == value) ?? this.Options[0];

    /// <summary>
    /// Gets the value of this setting from the global arguments, or the default value when it is missing or unknown.
    /// </summary>
    /// <param name="globals">The global arguments that the preview frame received.</param>
    public string GetValue(IReadOnlyDictionary<string, string>? globals) =>
        this.GetOption(globals?.GetValueOrDefault(this.Key)).Value;

    public static readonly IgniteUIGlobalSetting Theme = new("igniteui.theme", "Theme", SvgIconType.Gear,
    [
        new("bootstrap", "Bootstrap"),
        new("fluent", "Fluent"),
        new("indigo", "Indigo"),
        new("material", "Material"),
    ]);

    // Dark comes first to keep the look the stories had before this addon.
    public static readonly IgniteUIGlobalSetting Variant = new("igniteui.variant", "Theme variant", SvgIconType.Background,
    [
        new("dark", "Dark theme"),
        new("light", "Light theme"),
    ]);

    public static readonly IgniteUIGlobalSetting Direction = new("igniteui.direction", "Direction", SvgIconType.Accessibility,
    [
        new("ltr", "Left-to-right"),
        new("rtl", "Right-to-left"),
    ]);

    public static readonly IgniteUIGlobalSetting Language = new("igniteui.language", "Language", SvgIconType.Document,
    [
        new("en", "English"),
        new("de", "German"),
        new("fr", "French"),
        new("es", "Spanish"),
        new("ja", "Japanese"),
        new("bg", "Bulgarian"),
    ]);

    // "default" leaves --ig-size to each component.
    public static readonly IgniteUIGlobalSetting Size = new("igniteui.size", "Component size", SvgIconType.ChangeSize,
    [
        new("default", "Default"),
        new("small", "Small"),
        new("medium", "Medium"),
        new("large", "Large"),
    ]);

    /// <summary>
    /// Gets every setting, in the order of the toolbar.
    /// </summary>
    public static readonly IReadOnlyList<IgniteUIGlobalSetting> All = [Theme, Variant, Direction, Language, Size];
}
