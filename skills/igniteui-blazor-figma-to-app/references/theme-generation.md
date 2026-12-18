# Theme Generation

> **Part of the [`igniteui-blazor-figma-to-app`](../SKILL.md) skill.** Read it in Phase 3 with [`design-token-bridge.md`](design-token-bridge.md), which says **which values** to take from the design. This file says **how** to turn them into CSS.

- [3a: Check the existing theme](#3a-check-the-existing-theme)
- [3b: Choose the design system](#3b-choose-the-design-system)
- [3c: Global theme](#3c-global-theme)
- [3d: Component themes](#3d-component-themes)
- [3e: Chart colors](#3e-chart-colors)

The result is one file, `wwwroot/theme.css`, linked **after** the built-in theme (`project-setup.md § Fix the stylesheet order`).

**CSS only.** Blazor has no Sass step. Pass `platform: "blazor"` and `output: "css"` to every theming tool that accepts them. [`igniteui-blazor-theming`](../../igniteui-blazor-theming/SKILL.md) owns the general rules: typography, `::deep`, `::part()`, dark mode.

## 3a: Check the existing theme

Look at the theme `<link>` in the host page, and at the `--ig-*` overrides in the global stylesheets.

| Found | Action |
| --- | --- |
| No theme, or only the link from a template with no overrides | Continue. Replace the link in 3c when the design system or variant is different |
| A theme with palette overrides, or an app with existing views | Compare the **variant**, **design system** and **primary color** with the design. Reuse the theme only if all three match. Otherwise ask the user, because a global change affects every view |

**If the user keeps the app's theme, scope everything to the new view.** The later steps change like this:

| Step | In a scoped view |
| --- | --- |
| **3c.1** | Keep the theme link of the app |
| **3c.2** | Set `includeTypography` and `includeElevations` to `true`, because the linked theme is not the one of the design. Pass `scope: ".<view-class>"` when the schema has it. Otherwise replace every `:root` of the output with `.<view-class>` |
| **3c.3–3c.5, 3e** | Write the variables and overrides under `.<view-class>`, not under `:root` or `body`. Set the `background` and `color` of the view there too: it inherits the text color of the app |
| **3d** | Pass `selector: ".<view-class> igc-…"` for every component. For related themes, put the class in front of the selector that the tool gives |

Inside that element, put `<IgbThemeProvider Theme="Theme.Material" Variant="ThemeVariant.Dark">` around the content, with the design system and variant of the design ([`igniteui-blazor-theming`](../../igniteui-blazor-theming/SKILL.md) describes the provider). Then check that an existing view looks the same as before.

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

> **Check the output: `--ig-primary-500` and `--ig-secondary-500` must equal your seeds.** Components paint their main fills with the **500** shade. The default generator of some versions moves 500 to a contrast target: the seed `#0B3D91` becomes `rgb(36, 101, 213)`. `generator: "legacy"` keeps the seed. Do not use `create_palette` for the seeds: some versions accept its `generator` and ignore it ([igniteui-theming#693](https://github.com/IgniteUI/igniteui-theming/issues/693)).

**Other families.** `create_theme` takes only the primary, secondary and surface seeds. When the design paints `info`, `success`, `warn` or `error`, call `create_palette` with the same three seeds plus those, and `generator: "legacy"` when the schema has it. Copy only those families after the `create_theme` output. Check that each 500 equals its seed: some versions ignore `generator` here ([igniteui-theming#693](https://github.com/IgniteUI/igniteui-theming/issues/693)). When it differs, keep the generated family, and add the seed as a semantic variable for the elements that paint it.

**Gray.** A gray seed changes the hue of the scale, not its lightness steps. Seed gray only when the shade check below leaves fewer custom colors with the seed than without it.

**Map every color of the design to the palette.** Run the [nearest shade check](validation-patterns.md#10-nearest-palette-shade) with the colors of the census:

- **ΔE 2 or less:** use the shade. Among close shades, take the family of the color's role: a surface role for a surface, gray for text and borders, the status family for a status color.
- **A translucent color** whose shade is within ΔE 2: `hsl(from var(--ig-secondary-500) h s l / 0.16)`.
- **More than ΔE 2:** a semantic variable with the measured value. List it in the final report.

Semantic variables point at the shade when there is one: `--text-muted: var(--ig-gray-600);`.

**Surface seed:** on Path A, pass the surface variable of the kit (`Special/surface dark`), which is the color of cards and panels. The page behind them can have another color: set that on `body`.

Act on every luminance warning.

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

The pattern is `--ig-<style>-<property>`. Components read these variables inside their shadow roots. Do not use the `customScale` argument of `create_typography`: the tool accepts it and ignores it ([igniteui-theming#637](https://github.com/IgniteUI/igniteui-theming/issues/637)).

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

- **Colors per chart:** replace `:root` with a selector that contains the chart, for example `.spending-panel`.
- Chart parameters, the chart types that the tool does not cover, and axis and tooltip colors are in the [components](../../igniteui-blazor-components/SKILL.md) skill (`references/charts.md`).
