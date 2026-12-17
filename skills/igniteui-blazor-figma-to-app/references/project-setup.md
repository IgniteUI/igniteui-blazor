# Project Detection and Scaffolding

> **Part of the [`igniteui-blazor-figma-to-app`](../SKILL.md) skill.** Read it in Phase 0b. Phase 4 uses [View Layout](#view-layout).

[`igniteui-blazor-components`](../../igniteui-blazor-components/references/setup.md) owns the setup rules (packages, service registration, host page, render modes). This file covers only the decisions that the Figma workflow adds.

- [Detect](#detect)
- [Scaffold](#scaffold)
- [Choose the package](#choose-the-package)
- [Fix the stylesheet order](#fix-the-stylesheet-order)
- [View Layout](#view-layout)

## Detect

Find the `.csproj` files. Skip `bin/` and `obj/`.

| Record | Where |
| --- | --- |
| **Hosting model** | `Microsoft.NET.Sdk.BlazorWebAssembly` with `wwwroot/index.html` → standalone WASM. `Components/App.razor` with `AddInteractiveServerComponents` / `AddInteractiveWebAssemblyComponents` → Web App (Server, WASM or Auto). `Pages/_Host.cshtml` → Blazor Server |
| **Render mode** | `@rendermode` on `<Routes>` or on the page. Static SSR leaves the components without interactivity |
| **Ignite UI package and version** | `PackageReference` to `IgniteUI.Blazor.Lite`, `IgniteUI.Blazor.GridLite`, `IgniteUI.Blazor` or `IgniteUI.Blazor.Trial`. Also run `dotnet list package --include-transitive`: the Lite version decides token names |
| **Registration** | `AddIgniteUIBlazor()` in `Program.cs`. A Web App with a `.Client` project needs it in **both** |
| **Host page links** | Which theme stylesheet, and the **order** of the links (below) |
| **Dev URL** | `applicationUrl` of the `http` profile in `Properties/launchSettings.json` |
| **MCP servers** | All four (`mcp-setup.md`) |

If a Blazor project exists without an Ignite UI package, choose the package after Phase 1g. Ask before you edit the `.csproj`.

## Scaffold

If there is no Blazor project, offer to create one and wait for the answer. Ask for a name; suggest one from the Figma file name.

**Defaults:** a Blazor Web App with **Interactive Server** rendering, from the official template. It is the template's own default, and its dev loop needs no WebAssembly build. Choose `Wasm` or `Auto` only when the user needs it.

```bash
dotnet new install IgniteUI.Blazor.Templates
dotnet new igb-blazor -n MyApp --Empty --Theme <bootstrap|material|fluent|indigo> --Variant <light|dark>
cd MyApp
npx -y igniteui-cli ai-config --framework blazor --agents <agent> --assistants <assistant>
```

- `--Empty` creates one blank page without the navbar and drawer layout. The design supplies the layout.
- The design system is often unknown before Phase 1. Use the defaults; Phase 3 changes one `<link>`.
- `ai-config --help` lists the values for `--agents` and `--assistants`. Pass both, or the command asks interactively.
- The project is in `MyApp/MyApp/`. The `.mcp.json` is in `MyApp/`.

`npx -y igniteui-cli new MyApp --framework=blazor` wraps the same template and runs `ai-config`, but it has no option for the empty project.

Then:

1. Add the Figma and Playwright servers (`mcp-setup.md`).
2. Fix the stylesheet order (below).
3. Run `dotnet build`.
4. Ask the user to reopen the agent session in the new folder, then stop. The new MCP servers load only in a new session.

## Choose the package

Choose after Phase 1g, from the **Package** column of Table A:

| Table A contains | Package |
| --- | --- |
| Only **Lite** rows | `IgniteUI.Blazor.Lite` |
| **Lite** rows and simple, read-only tables | `IgniteUI.Blazor.Lite` and `IgniteUI.Blazor.GridLite` |
| Any **Full** row: chart, gauge, map, sparkline, full grid, Dock Manager | `IgniteUI.Blazor` (licensed) or `IgniteUI.Blazor.Trial` (watermarked) |

**Check the version that is installed** with `dotnet list package`. NuGet installs the latest stable version, and that can be 26.1.x while the docs describe 26.2. On the full package 26.1.x:

- Remove the Lite reference: both packages define the same types.
- Add `<script src="_content/IgniteUI.Blazor/app.bundle.js"></script>` **before** the Blazor script, as a plain `src` and not through `@Assets`.
- Set the drawer width with `--menu-full-width`.
- `IgbCombo` has one type parameter, `T`.

In Lite 1.x, also when the full package brings it in, `IIgniteUIBlazor` has no icon registration and no `ConfigureThemeAsync`; both need Lite 2.0. See `figma-component-map.md § Icons`.

The rules for combining packages are in the components skill. In short: from 26.2 the full package depends on Lite, so keep the template's reference.

If only a small decorative chart (a sparkline in a tile, for example) forces the full package, tell the user. They can accept an inline SVG instead, and record it in the delta ledger.

## Fix the stylesheet order

The `igb-blazor` template links `app.css` **before** the Ignite UI theme. Both write the palette on `:root`, so the theme wins and every override in `app.css` is ignored without an error. Put your stylesheets after the theme:

```razor
<link rel="stylesheet" href="@Assets["_content/IgniteUI.Blazor/themes/light/material.css"]" />
@* Full grids only: the grid theme, same variant and design system *@
<link rel="stylesheet" href="@Assets["_content/IgniteUI.Blazor/themes/grid/light/material.css"]" />
<link rel="stylesheet" href="@Assets["theme.css"]" />
<link rel="stylesheet" href="@Assets["app.css"]" />
<link rel="stylesheet" href="@Assets["MyApp.styles.css"]" />
```

Check that `<body>` has the class `ig-typography`: without it, your own headings and text do not take the type scale ([theming skill](../../igniteui-blazor-theming/SKILL.md)). The template sets it.

`wwwroot/theme.css` holds the generated CSS of Phase 3. `app.css` holds the app's own rules. Remove the template's Material Icons font link when the design uses registered SVG icons.

## View Layout

### Fluid layout

The artboard gives one width. The app must fit every width, so write fluid CSS from the start.

**A media query needs both:** a screen in the design for that size, and a change that fluid CSS cannot make, such as a different navigation pattern. A mobile screen alone is not a reason: first check whether the fluid layout already gives it. Without such a screen, do not invent breakpoints, menu buttons or hidden elements.

| Design shows | Fluid CSS |
| --- | --- |
| Equal columns or cards | `grid-template-columns: repeat(auto-fit, minmax(min(100%, 420px), 1fr))`, where 420px is the narrowest useful column |
| A single column that holds wide content | `grid-template-columns: minmax(0, 1fr)`. A plain `1fr` or `auto` column grows with its content |
| A fixed-width control, such as a 360px search field | `width: 360px; max-width: 100%` |
| A toolbar | `flex-wrap: wrap` and `min-width: 0` on its groups |
| Page padding | `clamp(16px, 2.78vw, 40px)`, where 2.78vw is 40px at the 1440px artboard |
| A fixed-height bar or tile | `min-height`, so that wrapped content fits |
| A banner image | `width: 100%`, `aspect-ratio` with `max-height`, `object-fit: cover` |

**Sidebar and content**, side by side while the content has at least 480px, stacked otherwise:

```css
.shell { display: flex; flex-wrap: wrap; }
.shell > .side { display: flex; flex: 1 1 240px; background: var(--surface-panel); }
.shell > .side ::deep igc-nav-drawer { flex: 1; --ig-nav-drawer-size: 100%; } /* 26.1.x: --menu-full-width */
.shell > main { flex: 9999 1 0; min-width: min(100%, 480px); }
```

`.side` is a `<div>`: the drawer inside it renders the `<nav>`. **With a third column**, such as a details panel, put the content and the panel in one more wrapping flex container that takes the place of `main`. As three siblings, the sidebar ends where the third column wraps.

**The navbar** does not wrap by default. Its parts need it:

```css
header { min-width: 0; }
header ::deep igc-navbar { height: auto; min-height: 64px; }
header ::deep igc-navbar::part(base) { flex: 1; flex-wrap: wrap; min-width: 0; row-gap: 8px; }
header ::deep igc-navbar::part(start), header ::deep igc-navbar::part(end) { min-width: 0; }
```

The fluid rules must not change the artboard width: measure it again after you add them.

### Files

```
Components/
  Layout/MainLayout.razor(.css)     shell shared by the artboards: app bar, sidebar
  Pages/<Artboard>.razor(.css)      one routed page for each artboard
  Pages/<Artboard>/…                sections of a large page, asset constants
Data/<Domain>.cs                    records and mock data
wwwroot/theme.css, images/, icons/
```

With WASM or Auto hosting, interactive pages go in the `.Client` project. Follow the structure of an existing app instead of this one.
