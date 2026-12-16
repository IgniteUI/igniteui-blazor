---
license: MIT
name: igniteui-blazor-components
description: "Covers Ignite UI for Blazor non-grid components: project setup and module registration; form controls (input, textarea, combo, select, date/time pickers, calendar, checkbox, radio, switch, slider, rating, mask input, color picker); layout and navigation (tabs, stepper, accordion, expansion panel, nav drawer, navbar, breadcrumbs, tree, splitter, divider, virtual scroll); data display (list, card, carousel, avatar, badge, chip, icon, progress, dropdown, tooltip, chat, QR code); overlays (dialog, snackbar, toast, banner); Dock Manager and Tile Manager; and visualizations (charts, gauges, maps, sparklines). WHEN TO USE: setting up Ignite UI for Blazor, or configuring, binding, or calling any Ignite UI Blazor component that is not a data grid, including client-side *Script templates and handlers. WHEN NOT TO USE: data grids and tables (use igniteui-blazor-grids), themes, palettes, design tokens, or component CSS (use igniteui-blazor-theming), or building a view from a design image (use igniteui-blazor-generate-from-image-design)."
user-invocable: true
---

# Ignite UI for Blazor - UI Components

## How to use this skill

1. Map the request to rows in the routing table below and read **every** matching reference file (in one parallel batch). A request often spans several — a form inside a dialog needs `form-controls.md` **and** `feedback.md`.
2. If the `igniteui-cli` MCP server is available, call `get_doc(framework: "blazor", name: "<slug>")` for each component involved, and `search_api` / `get_api_reference` for exact property, event, and method signatures. MCP output wins over this skill on any conflict.
3. Write code from what you read. The reference files carry verified Blazor APIs — do not substitute Angular, React, or Web Components syntax from memory, and say so plainly when something is not covered rather than guessing.

**Without the MCP server this skill still works** — the reference files are self-contained. Do not configure MCP unprompted; if the user wants it, see [MCP server (optional)](#mcp-server-optional).

### Routing table

| Task | Read |
|---|---|
| NuGet install, `Program.cs`, `_Imports.razor`, theme CSS + script tags, project types (Server / WASM / Web App / MAUI), render modes | [`references/setup.md`](./references/setup.md) |
| Input, Textarea, Combo, Select, Date Picker, Date Range Picker, Calendar, Date Time Input, Mask Input, Checkbox, Radio, Switch, Slider, Range Slider, Rating, Color Picker, value binding | [`references/form-controls.md`](./references/form-controls.md) |
| Tabs, Stepper, Accordion, Expansion Panel, Nav Drawer, Navbar, Breadcrumbs, Tree, Splitter, Divider, Virtual Scroll | [`references/layout.md`](./references/layout.md) |
| List, Card, Carousel, Avatar, Badge, Chip, Icon, Icon Button, Button, Button Group, Circular/Linear Progress, Dropdown, Tooltip, QR Code, Ripple, Chat, Highlight | [`references/data-display.md`](./references/data-display.md) |
| Dialog, Snackbar, Toast, Banner | [`references/feedback.md`](./references/feedback.md) |
| Dock Manager, Tile Manager | [`references/layout-manager.md`](./references/layout-manager.md) |
| Category / Data / Financial / Pie / Donut charts, Sparkline, Treemap, Geographic Map, Gauges, Dashboard Tile, chart features | [`references/charts.md`](./references/charts.md) |
| `*Script` parameters: client-side templates, JS event handlers, `registerScript`, `api.js` | [`references/client-scripts.md`](./references/client-scripts.md) |

## Packages

| Package | Source | Contains |
|---|---|---|
| `IgniteUI.Blazor.Lite` | NuGet.org, MIT | Core UI components: forms, layout, navigation, data display, feedback, Tile Manager, Theme Provider |
| `IgniteUI.Blazor.GridLite` | NuGet.org, MIT | `IgbGridLite` only |
| `IgniteUI.Blazor` | Infragistics licensed feed | Full suite: everything above plus charts, maps, gauges, Dock Manager, enterprise grids |
| `IgniteUI.Blazor.Trial` | NuGet.org | Same as `IgniteUI.Blazor`, watermarked |

All four use the `IgniteUI.Blazor.Controls` namespace and serve static assets from `_content/IgniteUI.Blazor/` (except `IgniteUI.Blazor.GridLite`, which uses `_content/IgniteUI.Blazor.GridLite/`). `IgniteUI.Blazor`/`.Trial` 26.2+ depends on `IgniteUI.Blazor.Lite` and takes its general components from it, so the full package alone is enough; an explicit Lite reference next to it still builds and runs, so leave an existing one in place. On 26.1.x and earlier, reference only one of the two: they define the same types and the build fails (`RZ9985`). If the project already references the full package, do not add Lite/GridLite unless the user asks to switch strategy.

## Rules that apply to every component

- **Registration.** `builder.Services.AddIgniteUIBlazor()` in `Program.cs` is required. Passing `typeof(Igb<Name>Module)` arguments eagerly pre-loads exactly those modules; with no arguments every component module is available, but not the feature modules below. Components request their own module on first render, so the explicit list is a bundle-size optimization — except for the full product's feature modules that add behavior to a component instead of defining one (`IgbDataChartInteractivityModule`, `IgbDataChartAnnotationModule`, the tooltip-layer modules such as `IgbDataToolTipLayerModule`, the `*FullModule` bundles): nothing requests those on render, so they must be listed.
- **Runtime script.** `IgniteUI.Blazor.Lite` and the full `IgniteUI.Blazor`/`IgniteUI.Blazor.Trial` 26.2+ load their component bundles themselves (JS initializer, every hosting model); the host page needs no script tag. The full product 26.1.x and earlier needs `<script src="_content/IgniteUI.Blazor/app.bundle.js"></script>` before the Blazor framework script in **Blazor Web Apps**, as a plain `src` — `@Assets[...]` fingerprinting renders the app blank.
- **Theme CSS.** Exactly one theme stylesheet, e.g. `_content/IgniteUI.Blazor/themes/light/bootstrap.css`. Also put `class="ig-typography"` on the host page's `<body>` and `body { font-family: var(--ig-font-family); }` in the global stylesheet, replacing the template's `html, body` font rule, so the app's own headings and paragraphs use the theme's type scale. Material, Fluent and Indigo also need their font loaded. Inside Ignite UI components (slots, card content, dialogs) use `<span>`/`<div>`, not `h1`–`h6`/`p`, with `role="heading"` and `aria-level` on titles. Details in the theming skill's [Typography](../igniteui-blazor-theming/SKILL.md#typography) section.
- **Slots.** Composition uses named slots (`slot="start"`, `slot="title"`, `slot="footer"`, …), not wrapper components. Use `IgbIcon` inside slots — a font-icon `<span>` is `display: inline` and drifts to the top of the slot's flex box.
- **`@ref`.** Declare a field of the component type and use `@ref` for programmatic calls (`await dialog.ShowAsync()`). The reference is `null` until after first render. Some components need `await component.EnsureReady()` before their async methods in `OnAfterRenderAsync(firstRender)`. Icon registration needs no reference: call `RegisterIconAsync` / `RegisterIconFromTextAsync` / `SetIconRefAsync` on the injected `IIgniteUIBlazor` (see [`data-display.md`](./references/data-display.md#icon--icon-button)).
- **Parameters are PascalCase** (`ChartType`, `DataSource`), never Angular-style `[chartType]`.
- **`Name` is not an HTML name attribute.** On every Ignite UI component `Name` is the framework's element identity used for lookups. Do not use it to group radios or to name a form field.
- **Forms.** There is no universal form-integration pattern; several components (`IgbCombo`, `IgbRadio`) do not participate in a plain HTML `<form>`. Bind explicitly with `@bind-Value` / `@bind-Checked` and check the component's doc before assuming form behavior.
- **`*Script` parameters** take the *name* of a JavaScript function registered through `_content/IgniteUI.Blazor/api.js` (on the full product 26.1.x and earlier, the `igRegisterScript` window global), not code. Use them for client-side templates (rendered per item in the browser, no server round trip). For events prefer the C# event; the script variant is for synchronous cancellation or purely client-side reactions. See [`client-scripts.md`](./references/client-scripts.md).
- **Event handlers and `StateHasChanged()`.** Ignite UI events are raised from JavaScript, outside Blazor's event batch. Most are `EventCallback<T>` (`Select`, `Change`, `PagingDone`, `SortingDone`, …): like `@onclick`, the page re-renders when the handler reaches its first `await` (or returns) and again when its `Task` completes, so **do not call `StateHasChanged()` for the final state**. Each such call adds one more render, and before the first `await` it renders immediately, before the next line runs (in `@onclick` that part is batched). State set between two later `await`s is not rendered on its own, though: to show a "Saving…" message after a fetch, call `StateHasChanged()` right after setting it. Call it once, after the state change, where Blazor cannot see the change at all: a `[JSInvokable]` method called from a `*Script` handler, and the full product's `Action<T>`-typed events: `IgbGrid` `CellEditDone` / `RowAdded` / `RowDeleted`; chart pointer-move events (`SeriesPointerMove` / `PlotAreaPointerMove`; `IgbDataChart` `SeriesMouseMove` / `SeriesCursorMouseMove`); `IgbDataChart` `PlotAreaMouseEnter` / `Leave` / `Over` and its `AxisLabelMouse*` / `AxisPanelMouse*` events; gauge `ValueChanged`, …. Other chart pointer events are `EventCallback`s: series Enter / Leave / Down / Up / Click, `IgbCategoryChart` `PlotAreaPointerEnter` / `Leave` / `Down` / `Up`, `IgbDataChart` `PlotAreaClicked` / `PlotAreaMouseLeftButtonDown` / `Up`, and `IgbPieChart` `SliceEnter` / `SliceHover` / `SliceLeave` / `SliceClick`. Check the parameter type with `get_api_reference`. An `Action<T>` handler must return `void`.
- **Dynamic `class` values** must be a single C# expression (`class="@ChipClass(item)"`). Mixing literal text with `@(...)` in one attribute raises **RZ9986**.

## MCP server (optional)

`@igniteui/mcp-server` provides `list_components`, `get_doc`, `search_docs`, `search_api`, `get_api_reference`, all taking `framework: "blazor"`. To enable it, add to `.mcp.json` in the workspace root:

```json
{
  "mcpServers": {
    "igniteui-cli": {
      "type": "stdio",
      "command": "npx",
      "args": ["-y", "@igniteui/mcp-server"]
    }
  }
}
```

Or `.cursor/mcp.json` / `.agents/mcp_config.json` (Antigravity) / `.gemini/settings.json` (Gemini CLI) / `claude_desktop_config.json` (key `mcpServers`, no `type` needed):

```json
{ "mcpServers": { "igniteui-cli": { "command": "npx", "args": ["-y", "@igniteui/mcp-server"] } } }
```

Reload the editor afterwards. JetBrains: **Settings → Tools → AI Assistant → MCP Servers**, command `npx`, arguments `@igniteui/mcp-server`.

## Related skills

- [`igniteui-blazor-grids`](../igniteui-blazor-grids/SKILL.md) — Grid, Tree Grid, Hierarchical Grid, Pivot Grid, Grid Lite
- [`igniteui-blazor-theming`](../igniteui-blazor-theming/SKILL.md) — themes, palettes, design tokens, CSS parts
