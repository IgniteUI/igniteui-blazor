# BlazingStory.ToolKit components

Use these components to make the addon look like the built-in addons. The stories project already has them (through the `BlazingStory` package). If the addon lives in a separate class library, add the `BlazingStory.ToolKit` package to it.

| Component | Namespace | Parameters | Use for |
|---|---|---|---|
| `<IconButton>` | `BlazingStory.ToolKit.Buttons` | `Icon`, `Title`, `Text`, `Active`, `OnClick`, `Href`, `Target`, `Class`, `FlagStyle` | Toolbar buttons and toggles |
| `<PopupMenu>` | `BlazingStory.ToolKit.Menus` | `Trigger`, `MenuItems`, `MarginTop`, `Class` | Dropdown menus in the toolbar |
| `<MenuItem>` | `BlazingStory.ToolKit.Menus` | `OnClick`, `Active`, child content | Items inside `<PopupMenu>` |
| `<MenuItemDivider />` | `BlazingStory.ToolKit.Menus` | | A line between groups of menu items |
| `<Badge>` | `BlazingStory.ToolKit.Icons` | `Text` | Count badges, usually inside `<PanelTitle>` |
| `<ColorBadge>` | `BlazingStory.ToolKit.Icons` | `Text` (required), `Color`, `Title` | Small colored status labels, such as in an item label (since v1.0.0-preview.104) |
| `<ImportStyleSheet>` | `BlazingStory.ToolKit.Styles` | `Href`, `Disabled` | Loading or unloading a stylesheet |
| `<ToolBar>`, `<TabButtonGroup>`, `<TabButton>` | `BlazingStory.ToolKit.ToolBar` | `TabButton` has `Active`, `OnClick` | Tab UIs inside a panel |
| `<Separator />`, `<Spacer />` | `BlazingStory.ToolKit.ToolBar` | | Spacing in a toolbar |

`SvgIconType` (in `BlazingStory.ToolKit.Icons`) is the icon of `IconButton` and `SvgIcon`. This is the **complete list** of its values. Do not invent other names.

`Folder`, `Component`, `Document`, `BookmarkHollow`, `ExpandAll`, `CollapseAll`, `Gear`, `Find`, `NavigationBack`, `TrashCan`, `Reload`, `ZoomIn`, `ZoomOut`, `ZoomReset`, `Background`, `Grid`, `ChangeSize`, `Swap`, `Measure`, `Outlines`, `Accessibility`, `ResetOption`, `Reset`, `Chevron`, `Exchange`, `Close`, `CircleClose`, `RightSidePane`, `BottomSidePane`, `OpenNewTab`, `Link`, `FullScreen`, `Check`, `Sidebar`, `CircleInfo`, `ReleaseNotes`, `KeyboardShortcuts`, `GitHub`

If no icon fits, use `IconButton` with `Text`, or write your own button markup.

## Popup menu example

This is how the built-in Background addon builds its menu.

```razor
@using BlazingStory.ToolKit.Buttons
@using BlazingStory.ToolKit.Icons
@using BlazingStory.ToolKit.Menus

<PopupMenu MarginTop="6">
    <Trigger>
        <IconButton Icon="SvgIconType.Background"
                    Title="Choose a background"
                    Active="@(_selected != "none")" />
    </Trigger>
    <MenuItems>
        <MenuItem Active="@(_selected == "light")" OnClick="() => Select("light")">Light</MenuItem>
        <MenuItem Active="@(_selected == "dark")" OnClick="() => Select("dark")">Dark</MenuItem>
        <MenuItemDivider />
        <MenuItem OnClick="() => Select("none")">Clear</MenuItem>
    </MenuItems>
</PopupMenu>

@code {
    private string _selected = "none";
    private void Select(string value) => _selected = value;
}
```

The menu closes by itself when an item is clicked.

## Badge in a panel title

```razor
@using BlazingStory.Addons
@using BlazingStory.ToolKit.Icons

<PanelTitle>My Log <Badge Text="@_count.ToString()" /></PanelTitle>
```

## Color badge

`ColorBadge` (since v1.0.0-preview.104) is a small rounded label with a colored background. It is not the same as `Badge`, which shows a count in a panel title. The built-in tag badges in the sidebar and the toolbar use `ColorBadge`.

- `Text` is the text of the badge.
- `Color` is a `BadgeColor` (in `BlazingStory.ToolKit.Icons`). This is the **complete list** of its values. `Grey`, `Green`, `Turquoise`, `Blue`, `Purple`, `Pink`, `Red`, `Orange`, `Yellow`. The default is `Grey`.
- `Title` is the tooltip, or `null` for no tooltip.
- The badge changes its colors for the light and the dark color schemes by itself, so you do not need to style it.
- Several `ColorBadge`s in a row have no space between them. Put them in a container with a gap.

```razor
@using BlazingStory.ToolKit.Icons

<span style="display: inline-flex; gap: 4px;">
    <ColorBadge Text="Beta" Color="BadgeColor.Purple" />
    <ColorBadge Text="Internal" Color="BadgeColor.Grey" Title="Only for the team" />
</span>
```
