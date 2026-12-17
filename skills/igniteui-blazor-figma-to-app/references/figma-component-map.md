# Figma Components → Ignite UI for Blazor Map

> **Part of the [`igniteui-blazor-figma-to-app`](../SKILL.md) skill.** Read it in Phase 2a to resolve every row of Table A to a component, a package and a doc.

- **Tier A** (Indigo.Design kits): find the layer name in the **Kit layer** column. The names are the same in all four kit variants.
- **Tier B and C**: normalize the layer with [design-provenance.md](design-provenance.md), then find the **Role** column.

**Package:** **Lite** = `IgniteUI.Blazor.Lite`, **GridLite** = `IgniteUI.Blazor.GridLite`, **Full** = only in `IgniteUI.Blazor` / `IgniteUI.Blazor.Trial`. The full package also contains the Lite components, except that 26.1.98 has no `IgbBreadcrumbs`, `IgbColorPicker` or `IgbQrCode`. There, build them: see [No Blazor component](#no-blazor-component).

**Parameters** are starting points, not the API. Read the doc and the sibling skill reference before you write markup. CSS selectors use the rendered tag: `IgbButton` → `igc-button`. The tag is the component name in kebab case, except `IgbDockManager` (`igc-dockmanager`). Charts, gauges and maps render a `<div>` with canvases, so they have no tag to style.

- [Doc lookup rules](#doc-lookup-rules)
- [Buttons](#buttons)
- [Form controls and dates](#form-controls-and-dates)
- [Navigation and layout](#navigation-and-layout)
- [Data display and feedback](#data-display-and-feedback)
- [Tables](#tables)
- [Charts, gauges and maps](#charts-gauges-and-maps)
- [Icons](#icons)
- [No Blazor component](#no-blazor-component)
- [A layer that is not listed](#a-layer-that-is-not-listed)

## Doc lookup rules

- `get_doc({ framework: "blazor", name })` takes **doc names**, not component names. Use the names below, or `list_components({ framework: "blazor" })`.
- **Check the `component:` line of every response.** When a name does not exist, `get_doc` can return the closest match with only a note: `color-picker` returns the `date-picker` doc, and `category-chart` returns `chart-data-aggregations`.
- **API only** in the Doc column means that no topic exists. Use `get_api_reference({ platform: "blazor", component: "Igb…" })` and the sibling skill reference.
- **Generic controls:** `get_api_reference` for `IgbSelect` returns the older, non-generic API of the full package 26.1.x. For Lite and for 26.2 and later, ask for `IgbSelect<TValue>`. The same applies to `IgbSelectItem`, `IgbRadioGroup`, `IgbRadio`, `IgbSlider`, `IgbRating`, `IgbCalendar`, `IgbDatePicker`, `IgbDateRangePicker` and `IgbDateTimeInput`. Check the `Package:` line of the response.
- The API tools take `platform`; the doc tools take `framework`.

## Buttons

Sibling reference: [`data-display.md`](../../igniteui-blazor-components/references/data-display.md).

| Role | Kit layer | Component | Package | Doc | Parameters |
| --- | --- | --- | --- | --- | --- |
| `button` · high | `_Button/Contained`, `_Button/Raised` | `IgbButton` | Lite | `button` | `Variant="ButtonVariant.Contained"`; slots `prefix`, `suffix`; `@onclick` |
| `button` · medium (outlined) | `_Button/Outlined` | `IgbButton` | Lite | `button` | `Variant="ButtonVariant.Outlined"` |
| `button` · medium (tonal) | — | `IgbButton` | Lite | `button` | `Contained`, with `contained-button` tokens set to the **measured** fill and text colors |
| `button` · low | `_Button/Flat` | `IgbButton` | Lite | `button` | `Variant="ButtonVariant.Flat"` |
| `button` · link | — | `IgbButton` or `<a>` | Lite | `button` | `Flat` with `Href`, or a styled `<a>` |
| `button` · danger | — | `IgbButton` | Lite | `button` | Same variant, tokens bound to `--ig-error-*` |
| `fab` | `_FAB` | `IgbButton` | Lite | `button` | `Variant="ButtonVariant.Fab"` |
| `icon-button` | `_Icon Button/*` | `IgbIconButton` | Lite | `icon-button` | `Variant` (`IconButtonVariant`), `IconName`, `Collection`; needs `aria-label` |
| `toggle-group` | `_Button Group` | `IgbButtonGroup` + `IgbToggleButton` | Lite | `button-group` | `Selection`, `Alignment` |

## Form controls and dates

Sibling reference: [`form-controls.md`](../../igniteui-blazor-components/references/form-controls.md).

**Input style.** The kits have `line`, `box` and `border` inputs. Blazor has one `bool` parameter, `Outlined`, on `IgbInput`, `IgbTextarea`, `IgbMaskInput`, `IgbDateTimeInput`, `IgbSelect`, `IgbCombo`, `IgbDatePicker` and `IgbDateRangePicker`. Map `_Input/Border` and *outlined* → `Outlined="true"`; everything else → default. There is no global setting, so set it on each control. It changes the look only in the Material theme; in the other themes use `input-group` tokens.

| Role | Kit layer | Component | Package | Doc | Parameters |
| --- | --- | --- | --- | --- | --- |
| `text-field` | `_Input/Line`, `/Box`, `/Border` | `IgbInput` | Lite | `input` | `Label`, `Placeholder`, `Outlined`, `DisplayType` (the HTML `type`), `@bind-Value`; slots `prefix`, `suffix`, `helper-text` |
| search field | `_Input/Search` | `IgbInput` | Lite | `input` | `DisplayType="InputType.Search"`, `IgbIcon` in `slot="prefix"` |
| `textarea` | `_Text Area` | `IgbTextarea` | Lite | `text-area` | `Rows`, `Resize`, `Outlined` |
| masked field | `_Masked Input` | `IgbMaskInput` | Lite | `mask-input` | `Mask`, `Prompt`, `ValueMode` |
| `select` | `_Select`, `_Dropdown` (as a field) | `IgbSelect` + `IgbSelectItem` | Lite | `select` | `Label`, `Outlined`, `@bind-Value` |
| `combobox` | `_Combo`, `_ComboBox` | `IgbCombo` | Lite | `combo` | `Data`, `ValueKey`, `DisplayKey`, `GroupKey` |
| `combobox` · single | `_Simple Combo` | `IgbCombo` | Lite | `single-selection` | `SingleSelect="true"` |
| `menu` | `_Dropdown` (as a menu) | `IgbDropdown` + `IgbDropdownItem` | Lite | `dropdown` | `Placement`; trigger in `slot="target"` |
| `checkbox` / `switch` | `_Checkbox` / `_Switch` | `IgbCheckbox` / `IgbSwitch` | Lite | `checkbox` / `switch` | `@bind-Checked`, `LabelPosition` |
| `radio` | `_Radio` | `IgbRadioGroup` + `IgbRadio` | Lite | `radio` | `@bind-Value` on the group, `Alignment` |
| `slider` / `range-slider` | `_Slider` / `_Range Slider` | `IgbSlider` / `IgbRangeSlider` | Lite | `slider` | `Min`, `Max`, `Step`; range: `Lower`, `Upper` |
| `rating` | `_Rating` | `IgbRating` | Lite | `rating` | `Max`, `Step`, `ReadOnly` |
| `color-picker` | `_Color Picker` | `IgbColorPicker` | Lite | API only | `Mode`, `Format`, `ShowAlpha` |
| `date-picker` | `_Date Picker` | `IgbDatePicker` | Lite | `date-picker` | `Mode`, `Label`, `Outlined` |
| `date-range-picker` | `_Date Range Picker` | `IgbDateRangePicker` | Lite | `date-range-picker` | `Mode`, `UseTwoInputs` |
| `time-picker` | `_Time Picker` | `IgbDateTimeInput` | Lite | `date-time-input` | `InputFormat` with a time format. No picker popup: a delta |
| `calendar` | `_Calendar` | `IgbCalendar` | Lite | `calendar` | `Selection`, `VisibleMonths` |
| `file-upload` | `_File Upload` | **none** | — | — | Blazor's `<InputFile>`, styled from the design |

## Navigation and layout

Sibling references: [`layout.md`](../../igniteui-blazor-components/references/layout.md), [`layout-manager.md`](../../igniteui-blazor-components/references/layout-manager.md).

| Role | Kit layer | Component | Package | Doc | Parameters |
| --- | --- | --- | --- | --- | --- |
| `app-bar` | `_Navbar` | `IgbNavbar` | Lite | `navbar` | Slots `start`, `end`; the title is the default content |
| `side-nav`, always visible | `_Navigation Drawer`, `_Side Nav` | `IgbNavDrawer` + `IgbNavDrawerItem` | Lite | `navigation-drawer` | `Position="NavDrawerPosition.Relative" Open="true"`; item slots `icon`, `content`; item `Active` |
| navigation rail (icons only) | `_Navigation Drawer` mini | `IgbNavDrawer` | Lite | `navigation-drawer` | `Position="NavDrawerPosition.Relative"` **without** `Open`; items in `slot="mini"` |
| `tabs` | `_Tabs` | `IgbTabs` + `IgbTab` | Lite | `tabs` | `Alignment`; tab `Label` |
| `breadcrumbs` | `_Breadcrumbs` | `IgbBreadcrumbs` + `IgbBreadcrumb` | Lite | API only | `Separator`; item `Current`; wrap in `<nav aria-label>` |
| `stepper` | `_Stepper` | `IgbStepper` + `IgbStep` | Lite | `stepper` | `Orientation`, `StepType`, `Linear` |
| `accordion` / `expansion-panel` | `_Accordion` / `_Expansion Panel` | `IgbAccordion` / `IgbExpansionPanel` | Lite | `accordion` / `expansion-panel` | `SingleExpand` / `Open`, `IndicatorPosition` |
| `splitter` | `_Splitter` | `IgbSplitter` | Lite | `splitter` | `Orientation`, `StartSize`; slots `start`, `end` |
| movable tiles | `_Tile Manager` | `IgbTileManager` + `IgbTile` | Lite | `tile-manager` | `ColumnCount`, `Gap`. Only when tiles move or resize; otherwise CSS Grid |
| dockable panes | `_Dock Manager` | `IgbDockManager` | **Full** | `dock-manager` | `Layout`; explicit height |

## Data display and feedback

Sibling references: [`data-display.md`](../../igniteui-blazor-components/references/data-display.md), [`feedback.md`](../../igniteui-blazor-components/references/feedback.md).

| Role | Kit layer | Component | Package | Doc | Parameters |
| --- | --- | --- | --- | --- | --- |
| `list` | `_List` | `IgbList` + `IgbListItem`, `IgbListHeader` | Lite | `list` | Item slots `start`, `title`, `subtitle`, `end` |
| `tree` | `_Tree` | `IgbTree` + `IgbTreeItem` | Lite | `tree` | `Selection`; item `Label`, `Expanded` |
| `card` | `_Card` | `IgbCard` | Lite | `card` | `Elevated`; `IgbCardHeader`, `IgbCardMedia`, `IgbCardContent`, `IgbCardActions`. Only when this anatomy fits; otherwise a Table B surface |
| `chip`, interactive | `_Chip` | `IgbChip` | Lite | `chip` | `Removable`, `Selectable`, `Outlined`, `Variant` |
| `chip`, static label (a status, a percentage) | `_Chip` | `IgbBadge` | Lite | `badge` | Use `IgbChip` only when the user can act on it |
| `tag` / `count-badge` | `_Badge` | `IgbBadge` | Lite | `badge` | `Variant` (`StyleVariant`), `Shape`, `Dot`, `Outlined` |
| `avatar` | `_Avatar` | `IgbAvatar` | Lite | `avatar` | `Src`, `Alt`, `Initials`, `Shape` |
| `icon` | `_Icon` | `IgbIcon` | Lite | `icon` | `IconName`, `Collection`. See [Icons](#icons) |
| `progress-linear` / `-circular` | `_Linear Progress` / `_Circular Progress` | `IgbLinearProgress` / `IgbCircularProgress` | Lite | `linear-progress` / `circular-progress` | `Value`, `Max`, `HideLabel` |
| `divider` | `_Divider` | `IgbDivider` | Lite | `divider` | `Vertical`, `LineType` |
| `carousel` | `_Carousel` | `IgbCarousel` + `IgbCarouselSlide` | Lite | `carousel` | `Interval`, `HideIndicators` |
| `qr-code` | `_QR Code` | `IgbQrCode` | Lite | API only | `Value`, `Size` |
| `chat` | `_Chat` | `IgbChat` | Lite | `chat` | `Options` |
| `dialog` | `_Dialog` | `IgbDialog` | Lite | `dialog` | `Title`, `Open`; slot `footer` |
| `toast` / with an action | `_Toast` / `_Snackbar` | `IgbToast` / `IgbSnackbar` | Lite | `toast` / `snackbar` | `DisplayTime`; snackbar `ActionText` |
| `inline-alert` | `_Banner` | `IgbBanner` | Lite | `banner` | `Open`; slots `prefix`, `actions` |
| `tooltip` | `_Tooltip` | `IgbTooltip` | Lite | `tooltip` | `Anchor` (an element id), `Placement` |

## Tables

Sibling skill: [`igniteui-blazor-grids`](../../igniteui-blazor-grids/SKILL.md).

| Design shows | Kit layer | Component | Package | Doc |
| --- | --- | --- | --- | --- |
| Simple table: sorting and filtering at most | — | `IgbGridLite` + `IgbGridLiteColumn` | **GridLite** | `grid-lite-overview` |
| Editing, selection, paging, grouping, summaries, toolbar | `_Grid` | `IgbGrid` + `IgbColumn` | **Full** | `data-grid` |
| Rows that expand to rows of the same shape | `_Tree Grid` | `IgbTreeGrid` | **Full** | `tree-grid-overview` |
| Rows that expand to another table | `_Hierarchical Grid` | `IgbHierarchicalGrid` + `IgbRowIsland` | **Full** | `hierarchical-grid-overview` |
| Pivot table | `_Pivot Grid` | `IgbPivotGrid` | **Full** | `pivot-grid-overview` |
| Pages below a grid | `_Paginator` | `IgbPaginator` inside the grid | **Full** | `grid-paging` |

Full grids also need the grid theme stylesheet (`project-setup.md`).

## Charts, gauges and maps

All are **Full**. Sibling reference: [`charts.md`](../../igniteui-blazor-components/references/charts.md). They have no component tokens. `theme-generation.md § 3e` covers their colors.

| Design shows | Component | Doc |
| --- | --- | --- |
| Column, line, area, spline trend | `IgbCategoryChart` | `column-chart`, `line-chart`, `area-chart`, `spline-chart` |
| Horizontal bars, stacked or mixed series, scatter, polar | `IgbDataChart` | `bar-chart`, `stacked-chart`, `composite-chart`, `scatter-chart` |
| Pie | `IgbPieChart` | `pie-chart` |
| Donut or ring with a centered value | `IgbDoughnutChart` + `IgbRingSeries` | `donut-chart` |
| Candlestick, OHLC | `IgbFinancialChart` | `stock-chart` |
| Micro chart in a cell or tile | `IgbSparkline` | `sparkline-chart` |
| Treemap | `IgbTreemap` | `treemap-chart` |
| Gauges | `IgbLinearGauge`, `IgbRadialGauge`, `IgbBulletGraph` | `linear-gauge`, `radial-gauge`, `bullet-graph` |
| Map | `IgbGeographicMap` | `geo-map` |

## Icons

No icons are bundled. Register SVG text once, in the layout, through a reference to any rendered icon. Then use the icon anywhere:

```razor
<IgbIcon @ref="AnyIcon" IconName="wallet" Collection="app" />

@code {
    private IgbIcon AnyIcon { get; set; } = default!;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender) return;
        await AnyIcon.EnsureReady();
        await AnyIcon.RegisterIconFromTextAsync("wallet", "<svg …></svg>", "app");
    }
}
```

**Lite 2.0 and later** registers without a reference, and the instance method above is obsolete. In Lite 1.x and the full package 26.1.x, this does not compile:

```razor
@inject IIgniteUIBlazor IgniteUI
@* in OnAfterRenderAsync, on the first render *@
await IgniteUI.RegisterIconFromTextAsync("wallet", "<svg …></svg>", "app");
```

The sibling skills show only the 2.0 form. Check the installed version first.

Keep the SVG strings in one static class. Use `fill="currentColor"` (or `stroke="currentColor"`) so the icon takes the theme color.

`igc-icon` sets `fill: currentColor` on the `<svg>`, so `fill="none"` there has no effect and a stroke icon renders as a solid shape. Put `fill="none"` on the shapes inside, or on a `<g>` around them.

**First choice: the SVG that Figma returns** for the icon (`get_design_context` assets, or `download_assets`). It is the exact shape. Replace its fixed `fill` with `currentColor`.

**Otherwise take the SVG from the icon set that the design uses**, so that shapes and stroke widths match. Identify the set from the instance names (`lucide/chevron-down`, `ic_fluent_…`), from "material extended" in an Indigo.Design component description, or from the kit fingerprint in `design-provenance.md`. Copy only the glyphs that the design uses.

| Set | SVG source (check the license) |
| --- | --- |
| Material Icons Extended (Indigo.Design) | `@igniteui/material-icons-extended` |
| Material Symbols | `@material-symbols/svg-400` |
| Fluent System Icons | `@fluentui/svg-icons` |
| Lucide | `lucide-static` |
| Bootstrap Icons | `bootstrap-icons` |

For a set that is unknown or paid, export the glyphs from Figma as SVG (`asset-extraction.md`) and ask the user to confirm the license. Do not export SF Symbols, which are not licensed for the web: use the closest glyphs of a set in the table and tell the user.

## No Blazor component

A missing component does not block the design. Use the component in the table when it has the same role. Otherwise build a Razor component in the app:

- Use the semantic HTML element for the role, with its accessible name, states and keyboard behavior.
- Take every color, font and shadow from the generated theme: `--ig-primary-500`, `--ig-gray-500`, `--ig-surface-500`, `--ig-body-2-font-size`, `--ig-elevation-2`. Then it follows the theme with the rest of the app.
- Use Ignite UI components for the parts that exist, such as the icon, the button or the input.

Record it in the Phase 2d plan. This is for a component that does not exist. A bug in one that exists follows the workaround rule in `SKILL.md`.

| Role or kit layer | Use |
| --- | --- |
| `file-upload` | `<InputFile>` |
| `bottom-nav` (`_Bottom Navigation`) | `IgbTabs`, or own component |
| `time-picker` (`_Time Picker`) | `IgbDateTimeInput` with a time format |
| `sheet`, side sheet | `IgbNavDrawer` for navigation; `IgbDialog` or own component for content |
| `skeleton` | Own component |
| `breadcrumbs`, `color-picker`, `qr-code` on the full package 26.1.98 | Own component |
| Standalone `pagination` | `IgbPaginator` only inside a full grid; otherwise `IgbIconButton`s |
| `_Chips Area` | A flex container around `IgbChip`s |

## A layer that is not listed

1. Normalize it again with `design-provenance.md`.
2. Call `list_components({ framework: "blazor", filter: "<keyword>" })` and `search_api({ platform: "blazor", query: "<keyword>" })`.
3. If nothing matches, build it as described in [No Blazor component](#no-blazor-component).
