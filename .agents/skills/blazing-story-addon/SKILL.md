---
allowed-tools: Glob Grep Read Write Edit
compatibility: Designed for Blazing Story projects (a Blazor-based Storybook clone for .NET). Requires a .Stories project referencing BlazingStory.Addons NuGet package. Covers features up to Blazing Story v1.0.0-preview.104, and skips features newer than the installed version.
description: Implement and register a custom addon for a Blazing Story application. Use when the user asks to create, add, or change an addon in a Blazing Story (.NET / Blazor / Storybook) project, such as a toolbar button or menu, a tab in the addon panel, a preview decorator that injects CSS or JavaScript into the story preview, or a label such as a badge next to the items of the sidebar (IAddon, GlobalArguments, IItemLabel, BlazingStory.ToolKit).
license: Unlicense
metadata:
    author: jsakamoto
    github-path: skills/blazing-story-addon
    github-ref: refs/tags/v1.0.9
    github-repo: https://github.com/BlazingStory/agent-skills
    github-repo-id: "1219072386"
    github-tree-sha: ca2ccf1d8421720a324f5bdb05479e8a86f71db4
name: blazing-story-addon
---
# Blazing Story Addon Implementation

Create and register a custom addon in the currently open Blazing Story project.

## Investigation policy

The main goal of this policy is to free the developer from approving "may I run this command?" prompts one by one. Many of those prompts come from operations that look around outside the project. Most of the knowledge needed to build an addon is already available without them.

Implement the addon relying primarily on the following.

- The guidance in this skill file, and the files in its `references/` folder when this file points to them
- Your own knowledge of C#, .NET, Blazor, and general web/UI development
- Other relevant skills available in this environment
- Already-configured MCP servers and tools
- Read-only exploration of the current project (listing, searching, and reading files)

**Avoid** operations that inspect the NuGet package cache folder, decompile Blazing Story DLLs, or otherwise probe the installed package contents. They are slow, need the developer's approval for each command, and break the flow of work.

If you need implementation details that the sources above do not cover, read the published source code on GitHub at https://github.com/jsakamoto/BlazingStory **instead of** the local NuGet cache or decompiled DLLs. The built-in addons in https://github.com/jsakamoto/BlazingStory/tree/main/BlazingStory.Addons.BuiltIns are good working examples. The documentation site is at https://blazingstory.github.io/docs/.

Relax this policy only when there is really no other way.

## How an addon works

Read this first. It explains where each part of an addon runs.

- A Blazing Story app has two windows. The **manager window** shows the sidebar, the toolbar, and the addon panel. The **preview frame** is an `<iframe>` inside it that renders the story. The canvas page shows one preview frame, and a Docs page shows one preview frame for each story.
- **Toolbar content**, **panels**, and **item labels** run in the manager window. An item label is a small component, such as a badge, next to the caption of an item in the sidebar.
- **Preview decorators** run in the preview frame, next to the story.
- The manager window and the preview frame do not share objects. A toolbar content component sends state to the preview frame through "global arguments". Blazing Story puts them into the URL of the preview frame, so every value arrives in the preview frame as a string.

```
[manager window]  Toolbar content writes Globals["myfeature.enabled"] = "true".
[manager window]  Blazing Story merges the global arguments of all toolbar contents
                  and puts them into the URL of each preview frame.
[preview frame]   Every preview decorator receives them as the read-only "Globals"
                  dictionary (IReadOnlyDictionary<string, string>) and re-renders.
```

A panel and a preview decorator cannot share a C# object or service either. On Blazor WebAssembly, the preview frame runs its own Blazor runtime. If a panel must show data from the preview frame, the two must talk with `postMessage`. The preview frame is not always there (for example, while the browser tab is hidden), so the panel must not wait for it or ask it again and again. Let the decorator send its data by itself when it renders, and let the panel ignore errors when the frame is missing. The built-in Accessibility addon works this way. See https://github.com/jsakamoto/BlazingStory/tree/main/BlazingStory.Addons.BuiltIns/Panel/Accessibility

## Step 1. Understand the requirements

From the user's request (or the argument, when the skill is run as a slash command), find out the following.

- **What UI to add.** A toolbar button or toggle, a popup menu, a panel tab, a preview decorator, a label next to the items of the sidebar, or a combination.
- **What behavior is needed.** Toggle state, CSS injection, JavaScript calls, panel content, and so on.
- **Which pages need it.** The canvas page of a story (`ViewMode.Story`), Docs pages (`ViewMode.Docs`), custom pages (`ViewMode.CustomPage`).
- **Whether the toolbar must affect the preview frame.** If so, you need a toolbar content component and a preview decorator that share global arguments.

## Step 2. Locate the stories project

Find the stories project (usually `*.Stories/`) and the file that contains `<BlazingStoryApp>`, usually `App.razor`. You register the addon there.

Also read `_Imports.razor` to see which namespaces are already imported. The project templates import `BlazingStory.Components`, `BlazingStory.Components.Layouts`, `BlazingStory.Configurations`, and `BlazingStory.Types`, but not the addon namespaces.

Check the version of the `BlazingStory` package in the project file of the stories project (or in `Directory.Packages.props` when the solution uses central package management). The addon mechanism needs v1.0.0-preview.68 or later. This skill notes "since v1.0.0-preview.N" for newer features, such as the cascaded `ViewMode` values. Do not use a feature that is newer than the installed version. Tell the developer which feature you left out and which version adds it.

## Step 3. Decide which components to create

An addon can have up to four kinds of Razor components.

| Component type | Runs in | Create it when |
|---|---|---|
| **Toolbar content** | Manager window | You need a button, toggle, or menu in the toolbar above the canvas |
| **Panel** | Manager window | You need a new tab in the addon panel below the canvas |
| **Preview decorator** | Preview frame | You need to inject CSS or JavaScript into the preview frame, or react to toolbar state there |
| **Item label** (since v1.0.0-preview.104) | Manager window | You need a badge or other small mark next to the caption of some items in the sidebar tree, the search results, and the history |

Create only the components you need. A simple toggle that adds CSS needs only toolbar content and a preview decorator.

## Step 4. Create the Razor components

### Folder convention

Put all files of one addon in its own folder in the stories project.

```
MyApp.Stories/
└── Addons/
    └── MyFeature/
        ├── MyFeatureAddon.cs
        ├── MyFeatureToolbarContent.razor
        ├── MyFeaturePanel.razor             (if needed)
        ├── MyFeaturePreviewDecorator.razor  (if needed)
        └── MyFeatureItemLabel.razor         (if needed)
```

A stylesheet for the addon goes under the `wwwroot` folder of the project, not into this folder (see "Styling").

---

### Toolbar content component

It receives a mutable `GlobalArguments` object as a cascading parameter (no name). Write to it to send state to the preview decorators.

```razor
@using BlazingStory.Addons
@using BlazingStory.ToolKit.Buttons
@using BlazingStory.ToolKit.Icons

<IconButton Icon="SvgIconType.Grid"
            Title="Toggle my feature"
            Active="@_enabled"
            OnClick="OnClick" />

@code {
    [CascadingParameter]
    public GlobalArguments Globals { get; set; } = default!;

    private bool _enabled = false;

    private void OnClick()
    {
        _enabled = !_enabled;
        Globals["myfeature.enabled"] = _enabled ? "true" : null;
    }
}
```

**Rules for toolbar content**

- The cascading parameter type is `GlobalArguments` (in `BlazingStory.Addons`).
- `Globals["key"] = value` sends a value to the preview decorators. The global arguments of all toolbar contents (yours and the built-in ones) are merged into one dictionary, and a key used by two toolbar contents makes Blazing Story throw. So use a unique prefix for your keys, such as `"myfeature.enabled"`.
- Only the toolbar contents shown on the current page send their global arguments. If a preview decorator must react on Docs pages too, the `match` of the toolbar content must include `ViewMode.Docs`.
- Every value arrives in the preview decorator as a string (`value.ToString()`, and `null` becomes `""`). A `bool` `true` arrives as `"True"`. The built-in addons write `"true"` or `null`, and read the value with `bool.TryParse`, which ignores case. Do the same.
- The values travel in the URL of the preview frame. Keep them short. Do not put large data into them.
- To keep the state after a page reload, save it in `localStorage` through `IJSRuntime`, as the built-in addons do.
- Use the ToolKit components (see below) so that the addon looks like the built-in ones.
- Since v1.0.0-preview.104, toolbar content can also receive the sidebar item of the current page with `[CascadingParameter] public INavigationItem? NavigationItem { get; set; }`. It is `null` on pages without an item. See [references/story-api.md](references/story-api.md) for `INavigationItem`.

---

### Panel component

It shows a tab in the addon panel. Use `<PanelTitle>` for the tab label.

```razor
@using BlazingStory.Abstractions
@using BlazingStory.Addons

<PanelTitle>
    My Panel
</PanelTitle>

<div class="my-panel">
    <!-- panel content here -->
</div>

@code {
    [CascadingParameter(Name = "Story")]
    public IStory? Story { get; set; }

    [CascadingParameter]
    public ViewMode ViewMode { get; set; }
}
```

**Cascading parameters for panels**

| Declaration | Type | Description |
|---|---|---|
| `[CascadingParameter(Name = "Story")]` | `IStory?` | The story that is shown now. On a Docs page, this is the first story of the component. |
| `[CascadingParameter]` | `ViewMode` | `ViewMode.Story` on the canvas page, `ViewMode.Docs` on a Docs page. |

**Rules for panels**

- `<PanelTitle>` is rendered as the tab label through a `SectionContent`. It does not appear where you write it.
- `Story` may be `null`. Always check for `null`.
- Scoped CSS (`*.razor.css`) is **not supported** in addon components. See "Styling" below.
- On the canvas page, Blazing Story wraps each panel in an `ErrorBoundary` (since v1.0.0-preview.101). An exception while rendering, in a lifecycle method, or in an event handler stops only that panel. The panel shows "This panel stopped because of an error." and a Retry button. Its tab title becomes the component type name. Selecting another story retries every stopped panel.
- Docs pages have **no** `ErrorBoundary` around panels. An exception there still stops the whole app.
- `ErrorBoundary` cannot catch exceptions from `Dispose` or `DisposeAsync`. Such an exception stops the whole app. So write `Dispose` and `DisposeAsync` so that they never throw, even when initialization failed (for example, when a JavaScript module failed to load).

---

### Preview decorator component

It is rendered **next to** the story in the preview frame. It does not wrap the story and does not receive the story content. It renders its own HTML, such as a `<style>` tag or an overlay, or nothing at all.

```razor
@using BlazingStory.Abstractions
@using BlazingStory.Addons

@code {
    [CascadingParameter(Name = "Globals")]
    public IReadOnlyDictionary<string, string>? Globals { get; set; }

    [CascadingParameter(Name = "Args")]
    public IReadOnlyDictionary<string, string>? Args { get; set; }

    [CascadingParameter(Name = "Story")]
    public IStory? Story { get; set; }

    [CascadingParameter]
    public ViewMode? HostViewMode { get; set; }
}
```

**Cascading parameters for preview decorators**

| Declaration | Type | Description |
|---|---|---|
| `[CascadingParameter(Name = "Globals")]` | `IReadOnlyDictionary<string, string>?` | The global arguments written by toolbar content, as strings |
| `[CascadingParameter(Name = "Args")]` | `IReadOnlyDictionary<string, string>?` | The current arguments of the story, as strings |
| `[CascadingParameter(Name = "Story")]` | `IStory?` | The story shown in this frame |
| `[CascadingParameter]` | `ViewMode?` | Which page shows the frame (since v1.0.0-preview.101). `ViewMode.Story` for the canvas page, `ViewMode.Docs` for a Docs page, `null` when no Blazing Story page shows it (for example, `iframe.html` opened in a new tab by visual regression tests). |

Example that injects a `<style>` when the toolbar toggle is on.

```razor
@if (_enabled)
{
    <style>* { outline: 1px solid red; }</style>
}

@code {
    [CascadingParameter(Name = "Globals")]
    public IReadOnlyDictionary<string, string>? Globals { get; set; }

    private bool _enabled = false;

    protected override void OnParametersSet()
    {
        _enabled = Globals?.TryGetValue("myfeature.enabled", out var v) == true
            && bool.TryParse(v, out var b) && b;
    }
}
```

**Rules for preview decorators**

- Values in `Globals` and `Args` are strings. Parse them yourself.
- `AddPreviewDecorator` has no `match` parameter. A decorator runs in every preview frame, both on the canvas page and on Docs pages (one frame for each story), and also in a frame opened in a new tab. Before heavy work, such as loading a large script or scanning the DOM, check `HostViewMode == ViewMode.Story` so that the work runs only on the canvas page.
- The same preview frame can move between a Docs page and the canvas page without reloading. `HostViewMode` then changes and the decorator renders again. React to the change in `OnParametersSet` or `OnParametersSetAsync`, not only in `OnInitialized`.
- The decorator renders again when the story, `Args`, `Globals`, or `HostViewMode` changes, and sometimes also when nothing changed. Do not assume that one render means one change. Keep the render cheap, start side effects only when the value you care about really changed, and debounce work that may be requested many times in a row.
- For side effects that need JavaScript, inject `IJSRuntime`, import an ES module with `import`, and call it from `OnAfterRenderAsync`. Dispose the module reference in `DisposeAsync`, and make that safe when the import failed.
- Scoped CSS is **not supported**. Use an inline `<style>` tag or `<ImportStyleSheet>`.

---

### Item label component

Since v1.0.0-preview.104. It is rendered next to the caption of each sidebar item for which its `match` function returns `true` (see Step 5). It implements `IItemLabel` (in `BlazingStory.Addons`), and receives the item and the place where it is rendered.

```razor
@using BlazingStory.Abstractions
@using BlazingStory.Addons
@using BlazingStory.ToolKit.Icons
@implements IItemLabel

<ColorBadge Text="Internal" Color="BadgeColor.Grey" />

@code {
    [Parameter] public INavigationItem Item { get; set; } = default!;
    [Parameter] public ItemLabelLocation Location { get; set; }
}
```

**Rules for item labels**

- Both `Item` and `Location` must have `[Parameter]`. The compiler does not check it, and a missing `[Parameter]` fails at run time.
- `Location` is `ItemLabelLocation.NavigationTree` in the sidebar tree, and `ItemLabelLocation.NavigationList` in the search results and the history.
- `Item` is an `INavigationItem`. It can be a folder, a component, a Docs page, a story, or a custom page. Read [references/story-api.md](references/story-api.md) for its members.
- Keep the label small, such as one `ColorBadge` (see [references/toolkit.md](references/toolkit.md)). Scoped CSS is **not supported**.
- The built-in Tag Badges addon uses an item label and a toolbar content that reads `INavigationItem`. See https://github.com/jsakamoto/BlazingStory/tree/main/BlazingStory.Addons.BuiltIns/TagBadges

### `IStory` reference

Panels and preview decorators receive the current story as `IStory?` (in `BlazingStory.Abstractions`). `Story.Title` and `Story.Name` are the title of the stories container and the story name. **Before you use any other member (for example `Tags`, `Context.Args`, `Context.Parameters`, or the argument change events), read [references/story-api.md](references/story-api.md).**

## Step 5. Create the addon class

Create a C# class that implements `IAddon`, in the same folder.

```csharp
using BlazingStory.Addons;

namespace MyApp.Stories.Addons.MyFeature;

public class MyFeatureAddon : IAddon
{
    public void Initialize(IAddonBuilder builder)
    {
        builder.AddToolbarContent<MyFeatureToolbarContent>(order: 1000,
            match: viewMode => viewMode is ViewMode.Story or ViewMode.Docs);
        builder.AddPanel<MyFeaturePanel>(order: 1000,
            match: viewMode => viewMode == ViewMode.Story);
        builder.AddPreviewDecorator<MyFeaturePreviewDecorator>();
        builder.AddItemLabel<MyFeatureItemLabel>(order: 1000,
            match: (item, location) => item.Tags.Contains("internal"));
    }
}
```

**Rules for the addon class**

- The class must have a public parameterless constructor (`Register<TAddon>()` requires `new()`).
- `match` decides on which pages the component appears. `ViewMode` has `Story`, `Docs`, and `CustomPage`. Return `true` to show it everywhere.
- `order` decides the position. Lower values come first (left in the toolbar, earlier tabs in the panel). The built-in addons use these values.

  | Slot | Built-in addons and their `order` |
  |---|---|
  | Toolbar | Grid 100, Background 200, Measure 300, Outlines 400, Change Size 500, Vision Filter 600, Tag Badges 900 |
  | Panel | Controls 100, Actions 200, Accessibility 300 |
  | Item label | Tag Badges 100 |

  Use `1000` or more to place the addon after the built-ins. Use a value below `100` to place it first, or a value between two built-ins to place it between them.
- `AddPreviewDecorator` has no `order` and no `match`. Decorators are always active.
- `AddItemLabel<TComponent>(order, match)` (since v1.0.0-preview.104) takes a `match` of type `Func<INavigationItem, ItemLabelLocation, bool>`, not a `ViewMode`. Blazing Story calls it for every item of the sidebar, including the items inside collapsed folders. Keep it cheap, for example a check of `item.Tags` or `item.Type`.
- The `match` of `AddItemLabel` cannot read services. If the label depends on settings, return `true` for every item that may need it. Then read the settings in the component, and render nothing when there is nothing to show.
- Leave out the `Add...` calls for component types you do not use.

## Step 6. Register the addon

Open the file that contains `<BlazingStoryApp>` (usually `App.razor`) and register the addon in `OnInitialize`.

```razor
<BlazingStoryApp Assemblies="[typeof(App).Assembly]"
                 OnInitialize="builder => builder.Addons.Register<MyFeatureAddon>()" />
```

Keep the other parameters that are already there, such as `Assemblies` and `DefaultLayout`.

If `OnInitialize` already has content, move it into a method. `Register` returns the store, so calls can also be chained.

```razor
<BlazingStoryApp Assemblies="[typeof(App).Assembly]" OnInitialize="Configure" />

@code {
    private static void Configure(IBlazingStoryBuilder builder)
    {
        builder.Addons
            .Register<ExistingAddon>()
            .Register<MyFeatureAddon>();
    }
}
```

`IBlazingStoryBuilder` is in the `BlazingStory.Configurations` namespace. The project templates import it in `_Imports.razor`. If it is not imported, add `@using BlazingStory.Configurations`. Also add `@using` for the namespace of the addon class.

## Styling

- Scoped CSS (`*.razor.css`) does **not** work in addon components.
- For a few rules, use an inline `<style>` tag.
- For a stylesheet, put a `.css` file under `wwwroot` and load it with `<ImportStyleSheet Href="..." Disabled="..." />` or a `<link>` tag. `ImportStyleSheet` adds the stylesheet while `Disabled` is `false`, and removes it when `Disabled` becomes `true`.
- A preview decorator loads the stylesheet into the preview frame. Toolbar content and panels load it into the manager window. A stylesheet loaded in one window does not affect the other.
- If the addon lives in a separate Razor class library, its static files are served at `_content/{AssemblyName}/...`, for example `./_content/MyAddonLibrary/css/overlay.css`.

## BlazingStory.ToolKit components

The `BlazingStory.ToolKit` package has the same buttons, menus, icons, and badges that the built-in addons use (`IconButton`, `PopupMenu`, `MenuItem`, `Badge`, `ColorBadge`, `ImportStyleSheet`, `TabButton`, and more). **Before you use any ToolKit component or an `SvgIconType` value, read [references/toolkit.md](references/toolkit.md).** It has the parameters of each component and the complete list of icons.

## Namespace reference

Add the matching `@using` (Razor) or `using` (C#) directive to each file that uses the type.

| Namespace | Types |
|---|---|
| `BlazingStory.Abstractions` | `IStory`, `IStoryContext`, `IComponentParameter`, `TypeStructure`, `AsyncEventHandler`, `INavigationItem`, `NavigationItemType` |
| `BlazingStory.Addons` | `IAddon`, `IAddonBuilder`, `IAddonStore`, `GlobalArguments`, `PanelTitle`, `ViewMode`, `IItemLabel`, `ItemLabelLocation` |
| `BlazingStory.Configurations` | `IBlazingStoryBuilder` |
| `BlazingStory.Types` | `ControlType` |
| `BlazingStory.ToolKit.Buttons` | `IconButton`, `ToggleButton`, `SquareButton`, `CornerButton`, `ResetButton` |
| `BlazingStory.ToolKit.Icons` | `SvgIconType`, `SvgIcon`, `Badge`, `ColorBadge`, `BadgeColor` |
| `BlazingStory.ToolKit.Menus` | `PopupMenu`, `MenuItem`, `MenuItemDivider` |
| `BlazingStory.ToolKit.Styles` | `ImportStyleSheet` |
| `BlazingStory.ToolKit.ToolBar` | `ToolBar`, `TabButton`, `TabButtonGroup`, `Separator`, `Spacer` |
| `BlazingStory.ToolKit.Inputs` | `ColorInput`, `NumberInput`, `TextArea`, `Select`, `RadioGroup`, `NullInputRadio` |

Rules of thumb.

- Toolbar content usually needs `BlazingStory.Addons`, plus the ToolKit namespaces of the components it uses (for example `Buttons` and `Icons` for `<IconButton Icon="SvgIconType.X" />`).
- Panels usually need `BlazingStory.Abstractions` (for `IStory`) and `BlazingStory.Addons` (for `<PanelTitle>` and `ViewMode`).
- Preview decorators need `BlazingStory.Abstractions` only when they use `IStory`, and `BlazingStory.Addons` only when they use `ViewMode`.
- Item labels need `BlazingStory.Abstractions` (for `INavigationItem`) and `BlazingStory.Addons` (for `IItemLabel` and `ItemLabelLocation`). Addon classes that register an item label also need `BlazingStory.Abstractions` when the `match` lambda names `NavigationItemType`.
- Addon classes need `using BlazingStory.Addons;`.

## Step 7. Verify

After creating all files, briefly report the following.

- The files you created (components and addon class)
- The slots you registered (toolbar, panel, decorator, item label) and their `order`
- The `ViewMode` match logic, the `match` logic of an item label, and whether the decorator checks `HostViewMode`
- The registration you added to `App.razor`
- Assumptions you made, such as leaving out `localStorage` persistence
