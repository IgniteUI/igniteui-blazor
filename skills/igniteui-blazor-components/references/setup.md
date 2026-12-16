# Application Setup & Registration

## 1. NuGet package

```bash
dotnet add package IgniteUI.Blazor.Lite       # OSS core UI components (MIT)
dotnet add package IgniteUI.Blazor.GridLite   # OSS lightweight grid (MIT)
dotnet add package IgniteUI.Blazor.Trial      # full suite, watermarked
```

Licensed users add the Infragistics feed once, then install `IgniteUI.Blazor`:

```bash
nuget sources add -name "Infragistics" \
  -source "https://packages.infragistics.com/nuget/licensed/v3/index.json" \
  -username "your@email.com" -password "your-password"

dotnet add package IgniteUI.Blazor
```

`IgniteUI.Blazor`/`.Trial` 26.2+ depends on `IgniteUI.Blazor.Lite`, so install only the full package. A direct Lite reference must not be older than the full package's dependency, or restore fails with `NU1605`. On 26.1.x and earlier, reference only one of the two — same namespace, duplicate types (`RZ9985`).

## 2. `IgniteUI.Blazor[.Lite/Trial]` Service Registration

Usually in `Program.cs`:

```csharp
builder.Services.AddIgniteUIBlazor();   // every component module; feature modules must still be listed (below)
```

Pass `typeof(Igb<Name>Module)` values to eagerly pre-load a specific set instead:

```csharp
builder.Services.AddIgniteUIBlazor(
    typeof(IgbInputModule), typeof(IgbComboModule), typeof(IgbDialogModule));
```

Module names always follow `Igb{ComponentName}Module`. A component requests its own module on first render, so the explicit list trims the initial payload rather than gating rendering. The exception is the full product's feature modules, which add behavior to a component instead of defining one (`IgbDataChartInteractivityModule`, `IgbDataChartAnnotationModule`, the tooltip-layer modules such as `IgbDataToolTipLayerModule`) and the `*FullModule` bundles that include them: nothing requests those on render, so they must be listed.

**Blazor Web App:** call `AddIgniteUIBlazor()` in **both** the server and the client `Program.cs`.

```csharp
// Server
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();
builder.Services.AddIgniteUIBlazor();

// Client (WebAssemblyHostBuilder)
builder.Services.AddIgniteUIBlazor();
```

## 3. `_Imports.razor`

```razor
@using IgniteUI.Blazor.Controls
```

Add it to both `_Imports.razor` files in split Blazor Web App solutions.

## 4. Host page — CSS and script

Host page is `wwwroot/index.html` (WASM/MAUI), `Pages/_Host.cshtml` (Server), or `Components/App.razor` (Web App).

The theme stylesheet is the only required tag for the components in this skill — without it they render unstyled (full grids need a second stylesheet; see the grids skill). The full product 26.1.x and earlier also needs a script tag in Blazor Web Apps (below). The `ig-typography` class on `<body>` gives the app's own headings and paragraphs the theme's type scale; the `font-family` rule below gives the rest of the text the theme font. The theming skill's [Typography](../../igniteui-blazor-theming/SKILL.md#typography) section covers loading the font and which markup to use inside components.

```html
<link href="_content/IgniteUI.Blazor/themes/light/bootstrap.css" rel="stylesheet" />
...
<body class="ig-typography">
...
<script src="_framework/blazor.web.js"></script>   <!-- or blazor.server.js / blazor.webassembly.js / blazor.webview.js -->
```

```css
/* wwwroot/app.css (Web App) or wwwroot/css/app.css (WASM): replace the template's html, body { font-family: … } rule */
body { font-family: var(--ig-font-family); }
```

**`IgniteUI.Blazor.Lite` (≥ 0.1.0) and the full product 26.2+ load their component bundles themselves** — a JS initializer runs during Blazor startup on every hosting model: Blazor Server, standalone WASM, Blazor Web App (`blazor.web.js`, any render mode), and BlazorWebView/Hybrid.

**The full product 26.1.x and earlier (`IgniteUI.Blazor` / `IgniteUI.Blazor.Trial`) needs the tag in Blazor Web Apps.** There the tag must come **before** the Blazor framework script; classic Blazor Server and standalone WASM apps may omit it.

```html
<script src="_content/IgniteUI.Blazor/app.bundle.js"></script>   <!-- full product 26.1.x and earlier, Blazor Web App only -->
<script src="_framework/blazor.web.js"></script>
```

On 26.1.x and earlier, **keep that tag a plain `src`** — `@Assets[...]` fingerprinting breaks loading and the app renders blank ([#233](https://github.com/IgniteUI/igniteui-blazor/issues/233)). From 26.2 the tag is optional and safe to fingerprint. It only queues calls to the deprecated `igRegisterScript` / `igRemoveScript` globals made before Blazor starts: keep it while a page script still makes them ([`client-scripts.md`](./client-scripts.md)), otherwise remove it. A Lite-only app has no `app.bundle.js`; remove any existing tag, which would otherwise return 404.

Theme files under `_content/IgniteUI.Blazor/themes/` are `{light|dark}/{bootstrap|material|fluent|indigo}.css` — link exactly one.

.NET 9+ Web App projects can use the fingerprinted asset collection:

```razor
<link rel="stylesheet" href="@Assets["_content/IgniteUI.Blazor/themes/light/bootstrap.css"]" />
```

`IgniteUI.Blazor.GridLite` ships its own stylesheet from its own asset root, but should be used only if you are using the GridLite component exclusively. If you are using other Ignite UI components, do not link (or suggest) the GridLite stylesheet — use the main theme stylesheet above instead.

```html
<link href="_content/IgniteUI.Blazor.GridLite/themes/light/bootstrap.css" rel="stylesheet" />
```

## 5. Render mode (Blazor Web App only)

Ignite UI components need an interactive render mode; static SSR renders nothing usable.

```razor
@rendermode InteractiveServer   @* or InteractiveWebAssembly / InteractiveAuto *@
```

Or globally in `App.razor`: `<Routes @rendermode="InteractiveAuto" />`.

## Project type reference

| Project type | Builder | Host page | Framework script |
|---|---|---|---|
| Blazor Server | `WebApplication.CreateBuilder` | `Pages/_Host.cshtml` | `blazor.server.js` |
| Blazor WASM | `WebAssemblyHostBuilder` | `wwwroot/index.html` | `blazor.webassembly.js` |
| Blazor Web App | both server + client | `Components/App.razor` | `blazor.web.js` |
| MAUI Blazor Hybrid | `MauiApp.CreateBuilder` | `wwwroot/index.html` | `blazor.webview.js` |
