---
license: MIT
name: igniteui-blazor-theming
description: "Covers theming and visual customization for Ignite UI for Blazor: choosing and switching the built-in Bootstrap, Material, Fluent and Indigo themes in light or dark, scoping a theme to part of the page with IgbThemeProvider, fonts and typography (ig-typography), generating palettes and component design tokens with the igniteui-theming MCP server, overriding CSS custom properties, CSS shadow parts, dark mode, and global roundness, spacing and size tokens. WHEN TO USE: changing the look and feel of Ignite UI Blazor components, applying a color scheme or brand palette, switching themes at runtime, or writing component CSS in app.css or .razor.css files. WHEN NOT TO USE: component configuration, parameters, or events, or styling charts, maps, and gauges, which have no design tokens (use igniteui-blazor-components), grid data features (use igniteui-blazor-grids), or a whole view from an image (use igniteui-blazor-generate-from-image-design) or Figma (use igniteui-blazor-figma-to-app)."
user-invocable: true
---

# Ignite UI for Blazor - Theming & Styling

Blazor theming is **CSS-first**: a built-in theme stylesheet plus CSS custom properties. There is no Sass step. Ignite UI components render as web components with `igc-*` tag names, so every CSS selector targets `igc-button`, never `IgbButton`.

## How to use this skill

1. Identify the layer you need to change — the table below.
2. For anything version-specific (palette variables, component token names, layout token CSS), call the `igniteui-theming` MCP tools rather than writing names from memory. Token names are not guessable from component names.
3. Read [`references/common-patterns.md`](./references/common-patterns.md) for theme switching, dark mode, scoped overrides, and `::part()` recipes.

**Without the MCP server this skill still works** for theme selection, `IgbThemeProvider`, dark mode, and CSS structure. What it cannot give you is the exact set of `--ig-<component>-<token>` names, and the theme stylesheets in `_content/IgniteUI.Blazor/themes/` don't have them either — they hold only global variables (palette, typography, elevation, spacing, size, scrollbar). Each `igc-*` component reads its tokens in its own styles, which ship in `igniteui-webcomponents.*.bundle.js` of the `IgniteUI.Blazor.Lite` package — also when the project references `IgniteUI.Blazor`, which depends on it. Get the Lite version, then list the tokens from the NuGet cache:

```bash
dotnet list package --include-transitive | grep -i igniteui.blazor.lite
grep -ohE 'var\(--ig-card-[a-z0-9-]+' ~/.nuget/packages/igniteui.blazor.lite/<version>/staticwebassets/igniteui-webcomponents.*.bundle.js | sed 's/^var(//' | sort -u
```

The prefix is not always the tag name: `igc-button` reads `--ig-contained-button-*` (or `flat-`, `outlined-`, `fab-`), `igc-input` reads `--ig-input-group-*`, and `igc-linear-progress` reads `--ig-linear-bar-*`. Grid tokens (`--ig-grid-*`) are in the full package's `themes/grid/<variant>/<theme>.css`. If you cannot run the lookup, say the token list was not verified. Do not configure MCP unprompted; see [MCP server (optional)](#mcp-server-optional).

| Layer | Mechanism |
|---|---|
| Baseline look | One built-in theme stylesheet: Bootstrap, Material, Fluent, Indigo × light, dark |
| Fonts and type scale | `ig-typography` class on `<body>` + `--ig-font-family` / `--ig-h1-font-size`-style variables |
| Theme for a page region | `IgbThemeProvider` component |
| Whole-page theme switch at runtime | Stylesheet swap + `ConfigureThemeAsync` on `IIgniteUIBlazor` |
| Global colors | Palette CSS custom properties in `:root` (`create_palette`) |
| One component's appearance | Component design tokens (`get_component_design_tokens` → `create_component_theme`) |
| Internal parts a token doesn't cover | `::part()` — only after confirming the part name |
| Global density | `set_roundness`, `set_spacing`, `set_size` |

## Built-in themes

Link exactly **one** stylesheet in the host page; loading two conflicts.

```html
<link href="_content/IgniteUI.Blazor/themes/light/bootstrap.css" rel="stylesheet" />
<link href="css/app.css" rel="stylesheet" />                    <!-- your overrides, after -->
```

Paths are `_content/IgniteUI.Blazor/themes/{light|dark}/{bootstrap|material|fluent|indigo}.css`. Any full-featured grid needs the grid stylesheet in the same variant as well (`themes/grid/light/bootstrap.css`); `IgbGridLite` uses its own package path instead.

## Typography

Components apply the theme's type scale internally. The theme stylesheet applies it to your own markup (`h1`–`h6`, `p` and the helper classes) only inside an element with the `ig-typography` class. Every app gets the class on `<body>` in the host page (`wwwroot/index.html`, `Components/App.razor`, or `Pages/_Host.cshtml` / `Pages/_Layout.cshtml`), plus the theme font on `body` in the global stylesheet:

```html
<body class="ig-typography">
```

```css
/* app.css, linked after bootstrap.min.css and the theme stylesheet: replace the template's html, body { font-family: … } rule */
body { font-family: var(--ig-font-family); }
```

- `ig-typography` styles `h1`–`h6` and `p`, including every one already in the app (Material `h1` is 6rem). Choose heading levels by document hierarchy, not visual size; use typography helper classes or CSS to match the design's size while preserving those levels. Other text (`div`, `span`, `li`) inherits only `font-family` from `body`, which is what the rule above is for.
- Inside Ignite UI components (slots such as `slot="title"`, card content, dialogs, expansion panels, the navbar) use `<span>` or `<div>`, never `h1`–`h6` or `p`: the page's `.ig-typography h3` rule overrides the component's own typography. When the text is a title, keep it a heading for screen readers with `role="heading"` and `aria-level`, e.g. `<span slot="title" role="heading" aria-level="3">`.
- Load the theme's font: the theme CSS names it but does not load it, and text otherwise falls back to the browser's sans-serif. Material: Titillium Web (300;400;600;700), Fluent: Open Sans (400;600;700), Indigo: Nunito Sans (300;400;600;700), e.g. `<link href="https://fonts.googleapis.com/css2?family=Titillium+Web:wght@300;400;600;700&display=swap" rel="stylesheet" />` in `<head>`, or self-host it for offline apps. Bootstrap uses system fonts and needs none.
- To scope the type scale to one region instead, put the class on the element that wraps the Ignite UI content, e.g. the layout's root `<div>`.
- To give another element a step of the scale, add a helper class to a descendant of the `ig-typography` element (not the element itself): `ig-typography__h1` … `__h6`, `__subtitle-1`, `__subtitle-2`, `__body-1`, `__body-2`, `__button`, `__caption`, `__overline`.
- To change the font or the scale, override `--ig-font-family` or a per-step pair (`--ig-h1-font-size` with `--ig-h1-line-height`, …) in `:root`, in a stylesheet linked after every theme stylesheet, including the grid stylesheet.
- The type scale comes from the global theme stylesheet, not from `IgbThemeProvider`.
- The class sets no color: with a dark theme also set `color: var(--ig-surface-500-contrast); background: var(--ig-surface-500);` on `body`.
- Full grids: keep the class. Removing it loses the grid's buttons, labels and tooltips' theme typography, and with Bootstrap's CSS linked it doesn't fix the headings below anyway.

  From 26.2 the grid's styles sit in a cascade layer, so unlayered page rules for `h1`–`h6` win over them. That includes the class's own rules and Bootstrap's in the templates' `bootstrap.min.css`. The Excel-style filter menu header and the toolbar's Hiding / Pinning panel titles then render at page-`h4` size. With Bootstrap, the panel titles also take its heading color (black on a dark panel).

  From 26.2, give those two headings the grid's own styles back in `app.css`. Don't add the rule before 26.2: the grid styles aren't layered there, so it turns the title black.

  ```css
  igx-column-actions .igx-column-actions__header-title,
  .igx-excel-filter__menu-header h4 { all: revert-layer; }
  ```

## Scoped theming with `IgbThemeProvider`

`IgbThemeProvider` applies a theme and variant to its subtree, overriding the global theme for those components. It is the built-in way to preview themes or theme one region differently. It sets the components' structural styles only; the colors come from the theme stylesheet.

```razor
<IgbThemeProvider Theme="Theme.Bootstrap" Variant="ThemeVariant.Dark">
    <IgbCard>
        <IgbCardHeader><span slot="title" role="heading" aria-level="3">Dark region</span></IgbCardHeader>
        <IgbCardContent><IgbButton>Sign In</IgbButton></IgbCardContent>
    </IgbCard>
</IgbThemeProvider>
```

`Theme`: `Bootstrap` (default), `Material`, `Indigo`, `Fluent`. `ThemeVariant`: `Light`, `Dark`. Register `IgbThemeProviderModule`. Bind the parameters to fields to switch a region at runtime.

Use it when the change is scoped. Use a different stylesheet when the whole application should ship with one theme; to switch the whole page at runtime, swap the stylesheet and call `ConfigureThemeAsync` with the same theme and variant (see [Switching theme at runtime](references/common-patterns.md#switching-theme-at-runtime)).

## Palettes

```
create_palette(platform: "blazor", output: "css",
               primary: "#3f51b5", secondary: "#e91e63",
               surface: "#ffffff", variant: "light")
```

- Use `create_palette` with `output: "css"`.
- The parameter names are `primary` / `secondary` / `surface` (the `primaryColor`-style names belong to `create_theme`).
- Use `create_custom_palette` only when the design needs explicit control over individual shades.
- Palette CSS belongs in `:root` in a stylesheet loaded **after** the built-in theme.
- Shades run `50` (lightest) to `900` (darkest). Do not invert chromatic colors for dark themes — only gray inverts.
- Surface must match the variant: light surface with `variant: "light"`, dark with `variant: "dark"`. Act on any luminance warning the tool returns.
- Raw hex belongs in the palette seed. After the palette exists, reference `var(--ig-primary-500)` and `var(--ig-primary-500-contrast)` downstream; `get_color(color: "primary", variant: "600")` resolves a token, with `contrast: true` for the matching text color.

## Component design tokens

```
get_component_design_tokens(component: "contained-button")

create_component_theme(platform: "blazor", output: "css", designSystem: "bootstrap", variant: "light",
                       component: "contained-button",
                       tokens: { "background": "var(--ig-primary-500)",
                                 "foreground": "var(--ig-primary-500-contrast)" })
```

- **Always discover before you write.** Use only token names the tool returned.
- The argument is `tokens`, not `overrides`.
- Query the **exact variant** for variant-based components: `contained-button`, `flat-button`, `outlined-button`, `fab-button` — not plain `button`.
- If the response separates primary from refinement tokens, use the primary ones unless the user asked for a specific state or subpart.
- Compound components: follow the checklist in the tool's response. Standard compounds want the related child themes generated and scoped under the parent selector; composed compounds want only the parent's tokens.
- **Match `designSystem` and `variant` to the theme stylesheet on the page.** The output sets every token of the component, not only the ones you pass, and takes the rest from `designSystem`, whose default differs between server versions. On a Bootstrap page, a chip theme generated without `designSystem: "bootstrap"` turns the 4px chips into 16px pills. Pass `variant: "dark"` for a dark stylesheet.
- **Component names follow the theme, not the tag.** `igc-linear-progress` is `progress-linear`, `igc-circular-progress` is `progress-circular`, and `igc-input` is `input-group` (current servers also accept the tag and `Igb*` names). If a name is not found, the response lists similar components.
- **CSS written by hand uses the emitted variable, not the token key.** When the response has a *Renamed tokens* table, pass the key to `create_component_theme`, but write the variable from the table (`grid-shadow` → `--ig-grid-grid-elevation`). Copy names from `create_component_theme` output rather than building `--ig-<component>-<key>`.
- **Check the names against the installed version.** The server describes the newest components. A project may ship different ones. For example, the chip has `outlined-*` tokens and `focus-shadow-color` only from 26.2; before 26.2 it has no outlined tokens and uses `focus-outline-color`. The names a component reads are in the `igniteui-webcomponents.*.bundle.js` of the package that ships it. From 26.2 that is `IgniteUI.Blazor.Lite`, also in `IgniteUI.Blazor` projects, which depend on it. Before 26.2 it is the `IgniteUI.Blazor` (or `.Trial`) package itself.
- **Grid column actions** (`column-actions`, the toolbar's Hiding and Pinning panels): `create_component_theme` refuses it for `platform: "blazor"`, but the Blazor grid stylesheets read its tokens. Generate it with `platform: "angular"`. The output targets `igx-column-actions`, which is also the panel's element in Blazor. Use it unchanged in `app.css`; in a `.razor.css` file, write `::deep igx-column-actions` under an element the page renders around the grid. It colors the panel, the title and the labels; from 26.2 the title also needs the `revert-layer` rule under [Typography](#typography). The related themes the response lists work with `platform: "blazor"`. Give them `selector: "igx-column-actions"` and the page's `designSystem`:
  - `flat-button`, for Hide All / Show All: give it a `foreground` that contrasts with the panel.
  - `checkbox`: it also resets `label-color` from `designSystem`, so pass `label-color` as well. If the app switches theme, also pass `empty-fill-color`: its default follows the palette, so unchecked boxes turn from white to black in dark mode.

  Set `--ig-column-actions-*` on `igx-column-actions` or `igc-grid-toolbar`. From 26.2 the toolbar sets its own values, so on `igc-grid` or `:root` they have no effect.
- Charts, maps, gauges, and sparklines have **no** design tokens — style them through component parameters instead ([`charts.md`](../igniteui-blazor-components/references/charts.md)). For an app that switches theme, see [Charts and theme switching](./references/common-patterns.md#charts-and-theme-switching).

## Global layout tokens

| Goal | Tool | Value |
|---|---|---|
| Roundness | `set_roundness` | `radiusFactor: 0..1` |
| Spacing | `set_spacing` | `spacing: number`, optional `inline` / `block` |
| Size / density | `set_size` | `size: "small" \| "medium" \| "large"` |

All take `platform: "blazor"`, `output: "css"`, and their output goes in `:root`. Do not use the legacy names `compact` / `cosy` / `comfortable`.

## Where generated CSS goes

- **Global stylesheet** (`wwwroot/css/app.css`) — use MCP output as-is, loaded after the built-in theme.
- **`.razor.css` isolation file** — prefix every `igc-*` selector with `::deep`, or CSS isolation blocks it. Never add `::deep` to a `:root {}` block or a plain HTML class selector.
- Palette and layout tokens go in `:root`; component themes go on the `igc-*` selector or a scoped wrapper.

**Do not overwrite an existing stylesheet.** If `app.css`, `site.css`, or a `.razor.css` already exists, show the generated CSS as an addition for review rather than replacing the file — custom styles are easy to destroy and hard to recover.

## MCP server (optional)

`igniteui-theming` provides `create_palette`, `create_custom_palette`, `get_color`, `get_component_design_tokens`, `create_component_theme`, `set_roundness`, `set_spacing`, `set_size`, and `read_resource`. Always pass `platform: "blazor"` and `output: "css"` where accepted.

Skip `detect_platform`. It looks at the `.csproj` only after it has read a `package.json`, so in a .NET project without one it reports "Not detected" ([igniteui-theming#610](https://github.com/IgniteUI/igniteui-theming/issues/610)).

Reference resources: `theming://platforms/blazor`, `theming://presets/palettes`, `theming://guidance/colors/usage`, `theming://guidance/colors/roles`, `theming://guidance/colors/rules`.

To enable the server, add to `.mcp.json` in the workspace root:

```json
{
  "mcpServers": {
    "igniteui-theming": {
      "type": "stdio",
      "command": "npx",
      "args": ["-y", "igniteui-theming", "igniteui-theming-mcp"]
    }
  }
}
```

Or `.cursor/mcp.json` / `.agents/mcp_config.json` (Antigravity) / `.gemini/settings.json` (Gemini CLI) / `claude_desktop_config.json` (key `mcpServers`, no `type` needed):

```json
{ "mcpServers": { "igniteui-theming": { "command": "npx", "args": ["-y", "igniteui-theming", "igniteui-theming-mcp"] } } }
```

Reload the editor afterwards. JetBrains: **Settings → Tools → AI Assistant → MCP Servers**, command `npx`, arguments `igniteui-theming igniteui-theming-mcp`.

## Related skills

- [`igniteui-blazor-components`](../igniteui-blazor-components/SKILL.md) — component APIs
- [`igniteui-blazor-grids`](../igniteui-blazor-grids/SKILL.md) — grid features and the `--ig-size` density scale
