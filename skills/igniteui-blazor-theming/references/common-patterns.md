# Common Theming Patterns

## Built-in themes

Eight stylesheets under `_content/IgniteUI.Blazor/themes/`: `{light|dark}/{bootstrap|material|fluent|indigo}.css`. Link **one** in the host page — `wwwroot/index.html` (WASM), `Pages/_Host.cshtml` (Server), or `Components/App.razor` (Web App):

```html
<link href="_content/IgniteUI.Blazor/themes/light/bootstrap.css" rel="stylesheet" />
<link href="css/app.css" rel="stylesheet" />
```

.NET 9+ Web App projects can use the fingerprinted asset collection:

```razor
<link rel="stylesheet" href="@Assets["_content/IgniteUI.Blazor/themes/light/fluent.css"]" />
```

If the page hosts any full-featured grid, add the grid stylesheet in the **same variant**:

```html
<link href="_content/IgniteUI.Blazor/themes/grid/light/bootstrap.css" rel="stylesheet" />
```

`IgbGridLite` replaces both with its own: `_content/IgniteUI.Blazor.GridLite/themes/light/bootstrap.css`.

## Switching theme at runtime

A theme has two parts: the stylesheet (palette and other CSS variables) and the structural styles each component picks for the active theme and variant, read from the stylesheet once and then cached. A runtime switch changes both: swap the stylesheet, and tell the components — page-wide with `ConfigureThemeAsync`, or for a subtree with `IgbThemeProvider`. Swapping only the stylesheet gives the new colors on the old shapes; telling only the components gives the new shapes in the old colors.

### Swapping the stylesheet

Use this when the whole document, including your own CSS that reads palette variables, has to follow the theme.

```html
<link id="igTheme" href="_content/IgniteUI.Blazor/themes/light/bootstrap.css" rel="stylesheet" />
<script>
    // Resolves once the new stylesheet has loaded, so ConfigureThemeAsync runs after the colors are in place.
    window.setIgTheme = href => new Promise(resolve => {
        const link = document.getElementById('igTheme');
        if (link.getAttribute('href') === href) return resolve();
        link.addEventListener('load', resolve, { once: true });
        link.addEventListener('error', resolve, { once: true });
        link.setAttribute('href', href);
    });
</script>
```

```razor
@inject IJSRuntime JS
@inject IIgniteUIBlazor IgniteUI

@code {
    bool IsDark;

    async Task ToggleDark()
    {
        IsDark = !IsDark;
        var variant = IsDark ? "dark" : "light";
        await JS.InvokeVoidAsync("setIgTheme", $"_content/IgniteUI.Blazor/themes/{variant}/bootstrap.css");
        // The structural styles of every component on the page, for the same theme and variant.
        await IgniteUI.ConfigureThemeAsync(Theme.Bootstrap, IsDark ? ThemeVariant.Dark : ThemeVariant.Light);
    }
}
```

`ConfigureThemeAsync` is the page-wide equivalent of an `IgbThemeProvider` around the whole UI, without the wrapper; components inside a provider follow the provider. It is JS interop, so call it after the component is interactive, not during prerendering. From JS, `configureTheme('bootstrap', 'dark')` imported from `_content/IgniteUI.Blazor/api.js` does the same.

Remember to swap the grid stylesheet variant too when a full grid is on the page.

### `IgbThemeProvider` — for a region

Bind the parameters to state; it sets the structural styles of its subtree only, so it can theme one region rather than the whole page. The colors still come from the page's stylesheet: around the whole UI, pair it with a stylesheet swap as above (in place of `ConfigureThemeAsync`); for a region in another variant, scope that variant's palette to it as well.

```razor
<IgbSwitch @bind-Checked="IsDark">Dark mode</IgbSwitch>

<IgbThemeProvider Theme="Theme.Bootstrap" Variant="@(IsDark ? ThemeVariant.Dark : ThemeVariant.Light)">
    @Body
</IgbThemeProvider>

@code { bool IsDark; }
```

Register `IgbThemeProviderModule`. Providers nest — an inner one overrides the outer for its subtree.

### Charts and theme switching

Charts, maps, gauges and sparklines draw on a canvas. A parameter set to `var(--ig-primary-500)` is not resolved; the series draws in an unrelated gray or pink.

They do read a few CSS custom properties named after their parameters: `--brushes`, `--y-axis-major-stroke`, `--x-axis-label-text-color`, and a sparkline's `--brush`. These may reference `var(--ig-*)`, but the chart reads them only once, when it is created, and an explicit parameter wins over them. So neither approach above recolors a chart that is already on the page: after a switch to dark, its axis labels and gridlines keep their light-theme grays.

Keep resolved colors for each appearance, and bind them to the same state that switches the theme. The values below are examples; take yours from your palette. Series with markers also need `MarkerBrushes` / `MarkerOutlines`, and the axis lines are `XAxisStroke` / `YAxisStroke`:

```razor
<IgbCategoryChart DataSource="Data" Height="300px" Width="100%"
                  Brushes="@Chart.Series" Outlines="@Chart.Series"
                  XAxisLabelTextColor="@Chart.Label" YAxisLabelTextColor="@Chart.Label"
                  YAxisMajorStroke="@Chart.Grid" />

@code {
    bool IsDark { get; set; }   // set by your theme switcher
    record ChartColors(string Series, string Label, string Grid);
    static readonly ChartColors Light = new("#0d6efd #6c757d", "#495057", "#dee2e6");
    static readonly ChartColors Dark = new("#6ea8fe #adb5bd", "#dee2e6", "#495057");
    ChartColors Chart => IsDark ? Dark : Light;
}
```

The MCP's `get_chart_series_colors` returns Sass; in Blazor, only its list of hex colors is usable.

If JavaScript draws the chart or sparkline, for example in a grid `BodyTemplateScript`, send it the resolved colors from C# when the theme changes, instead of reading the theme from the DOM. Cell templates don't re-run on their own: after sending the colors, call `await grid.MarkForCheckAsync()`. Two reasons not to read the DOM:

- Blazor re-renders when the handler first yields (its first `await` of an unfinished task). A JavaScript call in that statement runs before the render and sees the old class, on WebAssembly and Server alike. Calling `StateHasChanged()` before it doesn't help. If you must read the DOM, do so in `OnAfterRenderAsync`.
- After any stylesheet change (an `href` swap or a `disabled` toggle), read `--ig-*` values only after that link's `load` event (with `setIgTheme` above, once its Promise resolves). Re-enabling a link fires `load` again, even when its sheet was loaded before. Before the event, the values are old or empty, depending on the browser and the cache.

## CSS custom properties (design tokens)

Most visual attributes are CSS custom properties (some, such as a chip label's font size or padding, are not). Tokens are the **primary** customization layer — reach for `::part()` only when no token covers the property.

1. Call `get_component_design_tokens("<component-or-variant>")` — never guess names. Without the MCP server, list the names the component actually reads from the `IgniteUI.Blazor.Lite` package's `igniteui-webcomponents.*.bundle.js` (see [SKILL.md](../SKILL.md)); the theme CSS files don't contain component tokens.
2. Override the ones you need in a rule matching the component's scope.

```css
/* app.css — global, no ::deep */
:root {
    --ig-primary-500: #7b2fff;
    --ig-primary-600: #6200ee;
}

igc-chip {
    --ig-chip-background: var(--ig-primary-500);
    --ig-chip-text-color: var(--ig-primary-500-contrast);
}
```

```css
/* MyView.razor.css — isolation file, ::deep required on igc-* selectors */
::deep igc-chip {
    --ig-chip-background: var(--ig-primary-500);
}
```

## `::deep` — what it does and does not do

`::deep` is Blazor's CSS-isolation combinator, not a shadow-DOM piercer. It only applies in `.razor.css` files, and only when Blazor's scope attribute sits on a parent **above** the target. `.razor.css` rules load only if the host page links the `<AssemblyName>.styles.css` bundle — `dotnet new blazorwasm --empty` ships that link commented out in `index.html`.

| Do | Don't |
|---|---|
| `::deep igc-chip { … }` | `::deep .my-class { … }` on your own HTML — plain class selectors are already scoped there |
| `.wrapper ::deep .my-card { … }` for a `class` set on an `Igb*` component — the class lands on the `igc-*` element, which has no scope attribute | Plain `.my-card { … }` for that class — it never matches |
| `::deep igc-dialog::part(footer) { … }` | `::deep :root { … }` — never scope a `:root` block |
| Plain `.layout { … }` for your own HTML | `::deep` on the component's own root element — no scoped parent exists above it |

MCP output from `create_component_theme` is global CSS: drop it into `app.css` unchanged, or add `::deep` to each `igc-*` selector when it goes into an isolation file.

## Scoped overrides without `IgbThemeProvider`

Wrap the components and scope the selector to the wrapper — useful for one-off tweaks that are narrower than a whole theme.

```razor
<div class="cta-area">
    <IgbButton>Custom Style</IgbButton>
</div>
```

```css
/* global */
.cta-area igc-button {
    --ig-primary-500: #ff5722;
    --ig-primary-600: #e64a19;
}

/* isolation file */
::deep .cta-area igc-button { --ig-primary-500: #ff5722; }
```

## CSS shadow parts

Setting a design token and styling a part are different operations — a token flows through the component's own styling logic, a `::part()` rule overrides one element directly. Prefer the token.

1. `get_component_design_tokens` — is there a token for this property? If yes, use it.
2. If not, `get_doc` for the component to get the **exact** part names. Do not claim a component exposes parts without confirming.
3. Write `igc-<tag>::part(<name>)`, adding `::deep` in an isolation file.

```css
/* app.css */
igc-dialog::part(footer) {
    background-color: var(--ig-gray-100);
    border-top: 1px solid var(--ig-gray-200);
    padding: 12px 16px;
}

/* MyView.razor.css */
::deep igc-dialog::part(footer) { border-top: 1px solid var(--ig-gray-200); }
```

No chip token covers the label's size or weight, so set them on the chip's `base` part. Put inherited text properties such as `font-variant-numeric` there too, not on `igc-chip`. From 26.2 the base part is a `<div>` around the chip's button and inherits them. Before 26.2 it is the `<button>` itself, which does not inherit them in Chromium or Firefox.

```css
/* app.css — <IgbChip class="metric"> */
igc-chip.metric::part(base) {
    font-size: 0.75rem;
    font-weight: 600;
    font-variant-numeric: tabular-nums;
}
```

A chip with a `Variant` ignores its background, text and border tokens. Recolor it in the same rule with `background`, `color` and `border-color` on `::part(base)`. For the border to show, set `Outlined="true"` on the chip; from 26.2 a chip without it has no border. The rule also replaces the hover and focus backgrounds.

For the padding, use `--ig-size` on the chip, which scales its height and padding together: `set_size(platform: "blazor", output: "css", component: "chip", size: "small")` emits `igc-chip { --ig-size: 1; }`, which sizes every chip; to size only some, change the selector (e.g. `igc-chip.dense`). Padding set on `::part(base)` is not the whole padding: it adds to the 6px on each side of the `content` part (and, from 26.2, another 6px on the `action` part).

## Global layout tokens

```
set_roundness(platform: "blazor", output: "css", radiusFactor: 0.5)   # 0 = square, 1 = fully rounded
set_spacing(platform: "blazor", output: "css", spacing: 1.25)
set_size(platform: "blazor", output: "css", size: "small")            # small | medium | large
```

Put the returned CSS in `:root` in your global stylesheet. `--ig-size` also drives grid density directly — see the grids skill's [`sizing.md`](../../igniteui-blazor-grids/references/sizing.md).

## Multiple surface depths in dark themes

A single generated surface color rarely covers a design with a darker sidebar and lighter cards. Define semantic variables layered on the palette and use those in layout CSS instead of hardcoding hex:

```css
:root {
    --surface-1: var(--ig-gray-900);   /* sidebar, drawer */
    --surface-2: var(--ig-gray-800);   /* content area */
    --surface-3: var(--ig-gray-700);   /* elevated cards */
}
```

`create_custom_palette` is the alternative when the extra depths belong in the palette itself.

## Rules

1. One built-in theme stylesheet at a time.
2. Selectors use `igc-*` tag names, never Razor component names.
3. Call `get_component_design_tokens` (or, without MCP, look the name up in the `IgniteUI.Blazor.Lite` web-components bundle) before writing any `--ig-<component>-*` name.
4. Load your overrides after the built-in theme so the cascade favors them.
5. Once a palette exists, use its tokens instead of raw hex — hardcoded colors break theme switching. Charts and other DV components are the exception; they need resolved color values.
6. Blazor theming is plain CSS. There is no Sass pipeline.
