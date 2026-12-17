# Theme Generation

> **Part of the [`igniteui-blazor-figma-to-app`](../SKILL.md) skill.** Read it in Phase 3 with [`design-token-bridge.md`](design-token-bridge.md), which says **which values** to take from the design. This file says **how** to turn them into CSS.

- [3a: Check the existing theme](#3a-check-the-existing-theme)
- [3b: Choose the design system](#3b-choose-the-design-system)
- [3c: Global theme](#3c-global-theme)
- [3d: Component themes](#3d-component-themes)
- [3e: Chart colors](#3e-chart-colors)
- [3f: Chart numbers and hover](#3f-chart-numbers-and-hover)

The result is one file, `wwwroot/theme.css`, linked **after** the built-in theme (`project-setup.md § Fix the stylesheet order`).

**CSS only.** Blazor has no Sass step. Pass `platform: "blazor"` and `output: "css"` to every theming tool that accepts them. [`igniteui-blazor-theming`](../../igniteui-blazor-theming/SKILL.md) owns the general rules: typography, `::deep`, `::part()`, dark mode.

## 3a: Check the existing theme

Look at the theme `<link>` in the host page, and at the `--ig-*` overrides in the global stylesheets.

| Found | Action |
| --- | --- |
| No theme, or only the link from a template with no overrides | Continue. Replace the link in 3c when the design system or variant is different |
| A theme with palette overrides, or an app with existing views | Compare the **variant**, **design system** and **primary color** with the design. Reuse the theme only if all three match. Otherwise ask the user, because a global change affects every view |

If the user keeps the app's theme, scope the design to the new view: generate the theme for `.<view-class>` and put `<IgbThemeProvider Theme="Theme.Material" Variant="ThemeVariant.Dark">` around the content of that element, with the design system and variant of the design. Without the parameters, the provider uses Bootstrap light. Pass `scope: ".<view-class>"` to `create_theme` when its schema has it. Otherwise replace the `:root` selector of the output.

Take the variant from the artboard background: near black → `dark`, near white → `light`. A `color/mode` variable has priority.

## 3b: Choose the design system

- **Path A** (most mapped components are Tier A): the kit variant is the design system. Stop at the first clear signal: the user's request → the library name (`Indigo.Design UI Kit for Material`) → the variable collection name → the elevation structure (three-layer shadows → `material`).
- **Path B** (mostly Tier B and C): choose the closest baseline with `design-token-bridge.md § B1`.

Never use the font as the first signal.

## 3c: Global theme

**1. Link the built-in theme** for the design system and variant in the host page. It sets `--ig-theme`, the type scale, the elevations and the base palette.

**2. Generate the palette** from the seeds:

```
create_theme({
  platform: "blazor", output: "css",
  designSystem: "<3b>", variant: "<light|dark>",
  primaryColor: "<seed>", secondaryColor: "<seed>", surfaceColor: "<page background>",
  includeTypography: false, includeElevations: false,
  generator: "legacy"
})
```

Pass `generator` only when the schema has it. The built-in theme of step 1 already has the typography and the elevations.

> **Check the output: `--ig-primary-500` and `--ig-secondary-500` must equal your seeds.** Components paint their main fills with the **500** shade. The default generator of some versions moves 500 to a contrast target: the seed `#0B3D91` becomes `rgb(36, 101, 213)`. `generator: "legacy"` keeps the seed. Do not use `create_palette` for the seeds: some versions accept its `generator` and ignore it.

The other shades are calculated, so they can differ from the shades of the kit. If the design paints with `error/700`, compare that color, and define a semantic variable when it differs.

**Surface seed:** on Path A, pass the surface variable of the kit (`Special/surface dark`), which is the color of cards and panels. The page behind them can have another color: set that on `body`.

Act on every luminance warning. When the design shows its own gray or status colors, generate only those with `create_palette` and compare the shades that the design paints.

The palette is also required for the component themes of 3d. They use `--ig-surface-base`, which the built-in themes of Lite 1.x do not define.

**3. Several surface depths.** Read the roles that the palette generates: `--ig-surface-base` (page), `-sunken`, `-raised`, `-overlay`, `-container`. When the design's panels and cards differ from them, define semantic variables after the palette and use them in your CSS and in component tokens:

```css
:root { --surface-panel: #222222; --surface-card: #2c2c2c; }
```

**4. Font and type scale.** Load the font in the host page. Then override only the type styles that differ:

```css
:root {
  --ig-font-family: "Inter", sans-serif;
  --ig-button-text-transform: none;
  --ig-button-font-size: 0.875rem;
  --ig-h1-font-size: 1.5rem;
  --ig-h1-line-height: 2rem;
}
```

The pattern is `--ig-<style>-<property>`. Components read these variables inside their shadow roots. The helper classes set margins too: `ig-typography__h5` adds 28px above the text in `material`. Reset the margin when the design spaces the text with a gap.

Do not use the `customScale` argument of `create_typography`: the tool accepts it and ignores it.

**5. Text rendering.** Figma renders light text on a dark background thinner than macOS browsers do. If the text looks heavier than the reference, set `-webkit-font-smoothing: antialiased` on `body`.

**6. Order in `theme.css`:** palette → semantic surfaces → type overrides → component themes → chart colors.

## 3d: Component themes

Do this for every component in the plan that has tokens:

1. `get_component_design_tokens({ component: "<theme key>" })`. Theme keys are in `design-token-bridge.md § Theme keys`.
2. Take the values from the design: colors, radius, border, shadow, state colors.
3. Generate:

   ```
   create_component_theme({
     platform: "blazor", output: "css",
     designSystem: "<3b>", variant: "<3a>",
     component: "<theme key>",
     tokens: { "background": "var(--ig-primary-500)", "border-radius": "8px" },
     selector: "<optional scope>"
   })
   ```

4. Copy the block to `theme.css` without changes.

Rules:

- **Always pass `designSystem` and `variant`.** The output sets every token of the component and takes the rest from them. The default design system differs between server versions.
- **The tool says to use only the primary tokens unless the user asks for a specific customization.** A value that you measured in the design is that request. Pass the tokens that the design needs, and no others.
- Color values refer to palette or semantic variables, not to raw hex.
- **Text on a colored fill.** The theme computes black or white for contrast, and the kit can use the other one. When they differ, pass `foreground`. If the color of the design has a contrast below 4.5:1, use it and report it.
- **Compound components** (select, combo, date pickers, dialog, banner, navbar, card): theme the related themes that step 1 lists, with the selectors that it gives. Otherwise the popup stays off-theme.
- **Check the border of small components** (chip, badge, avatar, button) after you apply a theme. If the design has none and the render does, pass the border token as `transparent`.
- **Scope a deviation.** When one instance is different, give it a class and pass `selector: "igc-button.kit-b"`.

**Size.** Choose the nearest `--ig-size` step for each component family (`design-token-bridge.md § B6`):

```
set_size({ platform: "blazor", output: "css", component: "input-group", size: "small" })
```

`IgbNavbar` sets `--ig-size: 1` for its content, so a field in it is one or two steps smaller than expected. Set `--ig-size` on that field.

Never turn a Figma pixel value into a `set_spacing` or `set_roundness` factor.

## 3e: Chart colors

Charts have no component tokens and do not read `--ig-*` variables. They read their own custom properties, such as `--category-chart-brushes`.

```
get_chart_series_colors({
  platform: "blazor",
  chartType: "category-chart",
  customBrushes: ["#9DE772", "#6DB1FF"]
})
```

Pass `platform` only when the schema has it. Check the warnings about colors that are hard to distinguish.

The result in `theme.css` has this form. Copy it from the output when the tool returns it. If the tool returns Sass or only a list of colors, write it yourself:

```css
:root {
  --category-chart-brushes: #9DE772, #6DB1FF;
  --category-chart-outlines: #9DE772, #6DB1FF;
  --category-chart-marker-brushes: #9DE772, #6DB1FF;
  --category-chart-marker-outlines: #9DE772, #6DB1FF;
}
```

- `chartType`: `category-chart`, `data-chart`, `doughnut-chart`, `pie-chart`, `funnel-chart`, `financial-chart`, `linear-gauge`, `radial-gauge`, `bullet-graph`.
- **Colors per chart:** replace `:root` with a selector that contains the chart, for example `.spending-panel`.
- **A parameter wins.** `Brushes` on the component overrides the CSS. Use one mechanism for each chart: CSS by default, parameters when the colors depend on data.
- A chart reads the CSS once, when it is created. If the colors change at runtime, bind the parameters.
- **Sparkline** and **treemap** are not covered. Use `Brush` on `IgbSparkline` and `FillBrushes` on `IgbTreemap`.
- Axis labels, gridlines and tooltips are parameters (`XAxisLabelTextColor`, `YAxisMajorStroke`, …). In a dark design, set them: the defaults are for a light page.

## 3f: Chart numbers and hover

The default chart does more than the design shows. For each chart:

- **Number format.** By default, the axis drops trailing zeros: `1.1`, not `1.10`. `YAxisLabelFormat="{0}"` alone makes it worse: it prints values such as `1.1600000000000001`. Register a formatter and name it in the parameter. This is the supported API, not a workaround:

  ```js
  // 26.2 and later: wwwroot/<AssemblyName>.lib.module.js, which Blazor loads before it starts
  export async function beforeWebStart() {
    const { registerScript } = await import('./_content/IgniteUI.Blazor/api.js');
    registerScript('TwoDecimals', value => value.toFixed(2));
  }
  ```

  ```js
  // 26.1.x: wwwroot/chart-scripts.js, in a <script> after app.bundle.js
  igRegisterScript('TwoDecimals', value => value.toFixed(2), false);
  ```

  `beforeWebStart` is for a Blazor Web App. A standalone app uses `beforeStart`. See [client-scripts.md](../../igniteui-blazor-components/references/client-scripts.md).

  ```razor
  <IgbCategoryChart YAxisFormatLabelScript="TwoDecimals" … />
  ```

  Do not set `YAxisLabelFormatSpecifiers` in markup: it is ignored without an error ([igniteui-blazor#623](https://github.com/IgniteUI/igniteui-blazor/issues/623)).
- **Large numbers.** By default, `12000` prints as `12K` on the axis and in the tooltip. When the design shows full numbers, set `YAxisAbbreviateLargeNumbers="false"` and `DataToolTipValueFormatAbbreviation="DataAbbreviationMode.None"`.
- **Values above columns.** Set `CalloutsVisible="true"` with `CalloutsDataSource`, `CalloutsXMemberPath` (the index of the column), `CalloutsYMemberPath` and `CalloutsLabelMemberPath`. Set the background, outline and leader brushes to `transparent` when the design shows only text.
- **Narrow screens.** Give a chart with many labels a minimum width, inside its own container with `overflow-x: auto`.
- **Pie slices.** A click selects a slice and changes its look. Set `AllowSliceSelection="false"` when the chart only displays data.
- **Crosshair labels.** On the first hover, `IgbCategoryChart` draws value labels on the axes. The axis gets wider, the plot moves, and it stays there. This is a known bug ([igniteui-webcomponents#2506](https://github.com/IgniteUI/igniteui-webcomponents/issues/2506)). `CrosshairsAnnotationEnabled="false"` hides it, so it is a workaround: ask the user first (`SKILL.md § Workarounds need the user's approval`).
- **Tooltip.** The data tooltip adds a **Total** row. For values that have no meaningful sum, such as rates or percentages, set `DataToolTipSummaryType="DataLegendSummaryType.None"`.
