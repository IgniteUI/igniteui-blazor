# From Figma Values to Ignite UI Theme Inputs

> **Part of the [`igniteui-blazor-figma-to-app`](../SKILL.md) skill.** Read it in Phase 3 with [`theme-generation.md`](theme-generation.md).

- [Two paths](#two-paths)
- [Path A: kit variables](#path-a-kit-variables)
- [Path B: fit a baseline](#path-b-fit-a-baseline)
- [Theme keys](#theme-keys)
- [Resources](#resources)

## Two paths

| Path | When | What sets the look |
| --- | --- | --- |
| **A: Indigo.Design kit** | Most mapped components are Tier A | The kit variant **is** an Ignite UI design system. Palette and font come from the variables. Keep size, spacing and roundness at their defaults |
| **B: another kit, or none** | Most are Tier B or C | The design system is only the closest baseline. Fidelity comes from seeds inferred from usage, type overrides, radius tokens and a measured `--ig-size` |

Count only Table A rows that map to a component. If the groups are equal, ask the user. Give the minority instances a class, and theme them through `selector`, so that they do not restyle the rest.

## Path A: kit variables

| Figma variable | Theme input |
| --- | --- |
| `color/primary`, `primary/500`, `Primary/Default` | `primary` |
| `color/secondary`, `secondary/500`, `color/accent` | `secondary` |
| `color/surface`, `surface/default`, `color/background` | `surface` |
| `color/success`, `warning`, `error`, `info` (or `/500`) | `success`, **`warn`**, `error`, `info` |
| `typography/…/font-family` | `--ig-font-family` |

- Designers customize the kits. **Compare the variable with the color painted on the component.** If they differ, use the painted color.
- Component variables (`button/background`) map to the token with the same role. Priority: component variable → semantic variable → primitive variable → raw value in the design context.
- The kit can contain values that the design overrides locally. Those are component tokens (3d), not palette seeds.

## Path B: fit a baseline

### B1: Choose the baseline

Use the first rule that gives a clear answer:

1. The user's request.
2. A direct counterpart: Material kits → `material`, Fluent 2 → `fluent`, Bootstrap kits → `bootstrap`.
3. The anatomy that tokens cannot change:

| In the design | `material` | `fluent` | `bootstrap` | `indigo` |
| --- | --- | --- | --- | --- |
| Field label | **Inside the field, floating** | Above | Above | Above |
| Default button height | 36px | 32px | 38px | 28px |
| Default field height | 48px | 40px | 38px | 28px |
| Button casing | UPPERCASE | Capitalize | none | UPPERCASE |

Label placement decides first: if labels are **above** the fields, do not use `material`. Then take the closest heights. Casing is easy to override, so it decides nothing.

### B2: Seeds come from usage, not names

Take each seed from where the design **paints** it (the Phase 1d color census):

| Input | Take it from |
| --- | --- |
| `primary` | High-emphasis button fill; otherwise the active tab, checked checkbox or focused field |
| `secondary` | A second accent that components use; otherwise the same as `primary`. Do not invent one |
| `surface` | Page background |
| `gray` | Only when the generated grays are visibly different from the design's borders and secondary text |
| `error`, `warn`, `success`, `info` | Destructive buttons, error fields, status colors |

- **Pass the painted color, whatever its name.** If buttons use `brand/600`, the seed is the value of `brand/600`.
- **Material paints controls with `secondary`**: contained, flat and outlined buttons, checkboxes, switches and radios. The navbar and linear progress use `primary`. On a `material` baseline, seed **both** with the brand color when the design's buttons use it.
- **The other three themes use `primary`** for contained buttons, checkboxes, switches and radios. In `fluent` and `indigo`, the text of flat and outlined buttons is gray. If the design shows it in the brand color, set the `foreground` token.

### B3: Type scale

Map the kit's ramp by role and size, not by name:

| Kit role | Ignite UI style |
| --- | --- |
| Display, Hero | `h1`–`h3` |
| Headline, Title L | `h4`–`h6` |
| Title M–S, Subtitle | `subtitle-1`, `subtitle-2` |
| Body L, Body M | `body-1`, `body-2` |
| Button label | `button` |
| Caption, Body S | `caption` |
| Overline, Label S | `overline` |

`material` and `indigo` buttons are uppercase and `fluent` buttons are capitalized. If the design shows sentence case, set `--ig-button-text-transform: none`.

The font must load, or the browser falls back without an error and every measurement is wrong. SF Pro is not licensed for the web: choose a substitute and tell the user.

### B4: Radius

Set the component's radius tokens to the measured px value. `set_roundness` is one factor for all components, each with its own range, so it cannot reproduce "everything is 8px". A pill is half the height, or `9999px`.

### B5: Borders and shadows

- Border-first kits (shadcn, Untitled UI, Fluent 2): set the border tokens, and set the component's shadow tokens to `none`.
- `create_elevations` has only the `material` and `indigo` presets. For any other shadow, set the component's shadow token to the measured `box-shadow`.

### B6: Size

Compare the measured height of each family with its steps. The default is in bold:

| Design system | Button small / medium / large | Field small / medium / large |
| --- | --- | --- |
| `material` | 24 / 30 / **36px** | 40 / **48** / 56px |
| `fluent` | 24 / **32** / 38px | 32 / **40** / 48px |
| `bootstrap` | 32 / **38** / 48px | 32 / **38** / 48px |
| `indigo` | 24 / **28** / 32px | 24 / **28** / 32px |

`IgbAvatar` has its own steps: **40** / 64 / 88px. For `IgbBadge`, set its `size` token to the measured height.

These are the heights of the button and of the field box. In themes with the label above, the `igc-input` element is taller than the box. Set `--ig-size` globally only when every family moves the same way. A remaining difference of 4px or less is Cosmetic.

### B7: States

Hover, pressed, disabled and error variants of the kit are **token inputs** for the same component theme, not separate components. Keep a visible focus indicator, whatever the design shows.

## Theme keys

The key is usually the tag without `igc-`. The exceptions:

| Component | Theme key |
| --- | --- |
| `IgbInput`, `IgbMaskInput` | `input-group`. For the mask input, pass `selector: "igc-mask-input"` |
| `IgbDatePicker` | No key. Theme `input-group`, `calendar` and `flat-button` with `selector: "igc-date-picker"` |
| `IgbButton` | `contained-button`, `outlined-button`, `flat-button`, `fab-button` |
| `IgbIconButton` | `contained-icon-button`, `outlined-icon-button`, `flat-icon-button` |
| `IgbNavDrawer` | `navdrawer` |
| `IgbDropdown` | `drop-down` |
| `IgbLinearProgress` / `IgbCircularProgress` | `progress-linear` / `progress-circular` |
| `IgbBreadcrumbs` | `breadcrumb` |
| Page scrollbars | `scrollbar` (on an element with the class `ig-scrollbar`) |

No theme: charts, gauges, maps, `IgbVirtualScroll`. Parts such as `list-item` and `card-header` resolve to the parent's theme.

## Resources

Read with `read_resource({ uri })`: `theming://guidance/colors/rules` (before the palette), `theming://guidance/colors/roles`, `theming://guidance/colors/charts`, `theming://guidance/theme-islands`, `theming://platforms/blazor`.
