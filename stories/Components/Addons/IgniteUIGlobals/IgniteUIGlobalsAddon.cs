using BlazingStory.Addons;

namespace IgniteUI.Blazor.Stories.Components.Addons.IgniteUIGlobals;

/// <summary>
/// Adds the toolbar menus that switch the theme, the theme variant, the direction, and the language of the Ignite UI
/// components in the preview frames.
/// </summary>
public class IgniteUIGlobalsAddon : IAddon
{
    /// <inheritdoc />
    public void Initialize(IAddonBuilder builder)
    {
        builder.AddToolbarContent<IgniteUIGlobalsToolbarContent>(order: 1000,
            match: viewMode => viewMode is ViewMode.Story or ViewMode.Docs);
        builder.AddPreviewDecorator<IgniteUIGlobalsPreviewDecorator>();
    }
}
