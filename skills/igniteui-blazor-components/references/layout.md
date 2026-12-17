# Layout & Navigation Components

Module for every component below is `Igb<Name>Module`. `IgbExpansionPanel` ships inside `IgbAccordionModule`; `IgbNavDrawerHeaderItem` and `IgbTreeItem` have their own modules.

**Async vs sync methods.** Every method exists as `XAsync()` and a sync twin `X()`. Use the `Async` form: the sync twin needs `IJSInProcessRuntime` and throws `InvalidOperationException` on Blazor Server. It only works in WebAssembly and MAUI WebView.

## Tabs

```razor
<IgbTabs @ref="TabsRef" Alignment="TabsAlignment.Start" Change="OnTabChange">
    <IgbTab Label="Overview">
        <span>Content for the first tab</span>
    </IgbTab>
    <IgbTab Label="Details" Selected="true">
        <span>Content for the second tab</span>
    </IgbTab>
    <IgbTab>
        <IgbIcon slot="label" IconName="home" Collection="material" />
        <span>Content for the third tab</span>
    </IgbTab>
</IgbTabs>

@code {
    IgbTabs TabsRef { get; set; } = default!;
    void OnTabChange(IgbTabComponentEventArgs e) { }
}
```

Tab headers come from the `Label` string or from children in the `label` slot; everything left in the default slot is the panel body. There is **no** `IgbTabPanel` component. `IgbTab` has `Label`, `Selected`, `Disabled`. `IgbTabs` has `Alignment`, `Activation`, `SelectAsync(id)`, `GetSelectedAsync()`.

**Alignment and panel width before igniteui-webcomponents 7.5.0** (`IgniteUI.Blazor.Lite` 1.0.x bundles 7.4.1, and `IgniteUI.Blazor` 26.2.x takes its tabs from that Lite dependency). With the Material, Fluent or Indigo theme the tabs' `inner` part is only as wide as the headers: `Alignment` `Center` / `End` / `Justify` look like `Start`, and the panel is only as wide as the header row. Bootstrap is not affected. Add this rule to global CSS, or to the page's `.razor.css` as `::deep igc-tabs::part(inner)` — scoped `::deep` needs an HTML element the page renders itself (e.g. a wrapper `div`) as an ancestor of the tabs:

```css
igc-tabs::part(inner) { flex-grow: 1; }
```

It is the rule 7.5.0 moves into the base styles, so it changes nothing on Bootstrap or after the update. Do **not** use `width: 100%` on that part — once the headers overflow and a later tab is selected, the panel (and in some layouts the start scroll button) scrolls out of view. `igc-tab { width: 100%; }` has no effect (slotted tabs are `display: contents`). Before 7.5.0, `Justify` headers with labels of different lengths grow but are not equal-width. The rule also reaches `igc-tabs` rendered by JS templates in the page's light DOM, but not inside another shadow root.

## Stepper

```razor
<IgbStepper @ref="StepperRef" Linear="true" Orientation="StepperOrientation.Horizontal">
    <IgbStep>
        <span slot="title">Personal Info</span>
        <IgbInput Label="Name" />
    </IgbStep>
    <IgbStep Optional="true">
        <span slot="title">Address</span>
    </IgbStep>
    <IgbStep>
        <span slot="title">Confirm</span>
    </IgbStep>
</IgbStepper>

@code {
    IgbStepper StepperRef { get; set; } = default!;
    Task GoNext() => StepperRef.NextAsync();
    Task GoPrev() => StepperRef.PrevAsync();
}
```

`IgbStepper`: `Linear`, `Orientation`, `StepType`, `TitlePosition`, `ContentTop`, `NextAsync()`, `PrevAsync()`, `NavigateToAsync(index)`, `ResetAsync()`, `ActiveStepChanging` / `ActiveStepChanged`.
`IgbStep`: `Active`, `Complete`, `Optional`, `Invalid`, `Disabled`, plus `title`, `subtitle`, `indicator` slots.

`Linear="true"` blocks skipping ahead — omit it when free navigation is intended.

## Accordion & Expansion Panel

```razor
<IgbAccordion SingleExpand="true">
    <IgbExpansionPanel>
        <span slot="title">Section 1</span>
        <span slot="subtitle">Optional subtitle</span>
        <span>Content for section 1.</span>
    </IgbExpansionPanel>
    <IgbExpansionPanel Open="true">
        <span slot="title">Section 2</span>
        <span>Content for section 2.</span>
    </IgbExpansionPanel>
</IgbAccordion>

@code {
    IgbExpansionPanel PanelRef { get; set; } = default!;
    Task Toggle() => PanelRef.ToggleAsync();   // Task<bool>
}
```

`IgbAccordion`: `SingleExpand` (closing others on open — the usual case), `ShowAllAsync()`, `HideAllAsync()`, and `Opening` / `Opened` / `Closing` / `Closed` carrying `IgbExpansionPanelComponentEventArgs`.
`IgbExpansionPanel`: `Open`, `Disabled`, `IndicatorPosition`, `ShowAsync()` / `HideAsync()` / `ToggleAsync()` (all `Task<bool>`). It works standalone as well as inside an accordion.

## Navbar

```razor
<IgbNavbar>
    <IgbIconButton slot="start" IconName="menu" Collection="material" @onclick="ToggleDrawer" />
    <span role="heading" aria-level="3">My Application</span>
    <IgbIconButton slot="end" IconName="search" Collection="material" />
</IgbNavbar>
```

Purely slot-driven: `start`, default (title), `end`. Icons must be registered before they display — see [`data-display.md`](./data-display.md).

## Breadcrumbs

```razor
<nav aria-label="Breadcrumb">
    <IgbBreadcrumbs Separator="chevron_right">
        <IgbBreadcrumb><a href="/">Home</a></IgbBreadcrumb>
        <IgbBreadcrumb><a href="/products">Products</a></IgbBreadcrumb>
        <IgbBreadcrumb Current="true"><a href="/products/laptop">Laptop</a></IgbBreadcrumb>
    </IgbBreadcrumbs>
</nav>
```

`IgbBreadcrumbs` is the ARIA `list`; wrap it in `<nav aria-label="...">` — the label belongs on the landmark, not on the list. `Separator` is an icon name from the built-in `default` collection (`tree_expand` when unset, e.g. `chevron_right`, `arrow_next`), and no icon registration is needed for those. Each `IgbBreadcrumb` takes its content, usually an anchor, in the default slot, plus `prefix` / `suffix` slots and a `separator` slot that replaces the icon after that one item. `Current` sets `aria-current="page"`; `Disabled` sets `aria-disabled` and takes the slotted link out of the tab sequence. There are no events — handle navigation on the anchors.

## Navigation Drawer

```razor
<IgbNavDrawer @ref="DrawerRef" Open="true" Position="NavDrawerPosition.Start">
    <IgbNavDrawerHeaderItem>My App</IgbNavDrawerHeaderItem>

    <IgbNavDrawerItem @ref="HomeItem" @onclick="() => Activate(HomeItem)">
        <IgbIcon slot="icon" IconName="home" Collection="material" />
        <span slot="content">Home</span>
    </IgbNavDrawerItem>
    <IgbNavDrawerItem @ref="SearchItem" @onclick="() => Activate(SearchItem)">
        <IgbIcon slot="icon" IconName="search" Collection="material" />
        <span slot="content">Search</span>
    </IgbNavDrawerItem>

    @* optional icon-only collapsed state *@
    <div slot="mini">
        <IgbNavDrawerItem>
            <IgbIcon slot="icon" IconName="home" Collection="material" />
        </IgbNavDrawerItem>
    </div>
</IgbNavDrawer>

@code {
    IgbNavDrawer DrawerRef { get; set; } = default!;
    IgbNavDrawerItem HomeItem { get; set; } = default!;
    IgbNavDrawerItem SearchItem { get; set; } = default!;

    Task ToggleDrawer() => DrawerRef.ToggleAsync();

    void Activate(IgbNavDrawerItem item)
    {
        HomeItem.Active = SearchItem.Active = false;
        item.Active = true;   // no automatic selection tracking
    }
}
```

`IgbNavDrawer`: `Open`, `Position`, `KeepOpenOnEscape`, `ShowAsync()` / `HideAsync()` / `ToggleAsync()`, `Closing` / `Closed`. `IgbNavDrawerItem`: `Active`, `Disabled`, `icon` and `content` slots.

**Overlay vs pinned sidebar.** `Position` is `Start | End | Top | Bottom | Relative`. With the first four the drawer is `position: fixed` and floats over the page with a dimming overlay. **`NavDrawerPosition.Relative` makes it a pinned, in-flow sidebar**: the panel becomes `position: relative`, the overlay is hidden, and closing it slides the panel out by a negative margin instead of leaving a gap. Use that instead of overriding `::part(base)` by hand.

```razor
<div class="app-shell">
    <IgbNavDrawer Open="true" Position="NavDrawerPosition.Relative">...</IgbNavDrawer>
    <main>@Body</main>
</div>
```

```css
/* global CSS or .razor.css — plain custom properties, no ::part needed */
igc-nav-drawer { --ig-nav-drawer-size: 260px; --ig-nav-drawer-size--mini: 60px; }
.app-shell { display: flex; height: 100vh; }
```

Width comes from the `--ig-nav-drawer-size` custom property (default `15rem`); the collapsed icon rail uses `--ig-nav-drawer-size--mini`. In the full package 26.1.x and earlier, the names are `--menu-full-width` and `--menu-mini-width`. Content in `slot="mini"` renders whenever the drawer is closed, giving an expand/collapse rail. Do not call `ShowAsync()` from `OnAfterRenderAsync` — the component is not ready yet; drive visibility with `Open`.

## Tree

```razor
<IgbTree Selection="TreeSelection.Multiple" SingleBranchExpand="true"
         SelectionChanged="OnSelectionChanged">
    <IgbTreeItem Expanded="true" Label="Documents">
        <IgbTreeItem Label="Report.docx" />
        <IgbTreeItem Label="Notes.txt" />
    </IgbTreeItem>
    <IgbTreeItem Label="Downloads">
        <IgbTreeItem Label="archive.zip" />
    </IgbTreeItem>
</IgbTree>

@code {
    void OnSelectionChanged(IgbTreeSelectionEventArgs e) { }
}
```

`IgbTree`: `Selection` (`None | Multiple | Cascade`), `SingleBranchExpand`, `ToggleNodeOnClick`, `SelectionChanged`, `ItemExpanding` / `ItemExpanded` / `ItemCollapsing` / `ItemCollapsed`.
`IgbTreeItem`: `Label`, `Value`, `Expanded`, `Selected`, `Active`, `Disabled`, `Loading`, `Level`, `Parent`, `ExpandAsync()` / `CollapseAsync()` / `ToggleAsync()`.

## Splitter & Divider

```razor
<IgbSplitter Orientation="SplitterOrientation.Horizontal" StartSize="280px" StartMinSize="180px">
    <div slot="start">Sidebar</div>
    <div slot="end">Content</div>
</IgbSplitter>

<IgbDivider LineType="DividerType.Solid" Middle="true" />
```

`IgbSplitter`: `Orientation`, `StartSize` / `EndSize`, `StartMinSize` / `StartMaxSize` / `EndMinSize` / `EndMaxSize` (all CSS lengths — `280px`, `30%`), `StartCollapsed` / `EndCollapsed`, `DisableResize`, `DisableCollapse`, `HideDragHandle`, `HideCollapseButtons`, `ToggleAsync(PanePosition)`. `LayoutChanged` fires after a user resize or collapse with a full snapshot (`StartSize`, `EndSize`, `StartCollapsed`, `EndCollapsed`); `ResizeStart` / `Resizing` / `ResizeEnd` report pixel sizes during a drag.
`IgbDivider`: `Vertical`, `Middle`, `LineType`.

## Virtual Scroll

```razor
<IgbVirtualScroll Data="Items" EstimatedItemSize="40"
                  ItemTemplateScript="MyItemTemplate"
                  DataRequest="OnDataRequest"
                  style="height: 400px;" />

@code {
    Item[] Items { get; set; } = LoadFirstPage();

    void OnDataRequest(IgbVirtualScrollDataRequestEventArgs e)
    {
        // Infinite scroll: append at least e.Detail.Count items from e.Detail.StartIndex,
        // assigning a NEW collection reference.
        Items = [.. Items, .. LoadMore((int)e.Detail.StartIndex, (int)e.Detail.Count)];
    }
}
```

Renders only the items in the viewport plus `OverScan`, so an unbounded list stays cheap. The item template is a **client-side** function (see [`client-scripts.md`](./client-scripts.md)) that receives the item context (`value`, `index`, `count`) and returns an `html` template:

```js
// wwwroot/my-scripts.js, loaded with <script type="module" src="my-scripts.js"></script>
import { registerScript, html } from './_content/IgniteUI.Blazor/api.js';

registerScript('MyItemTemplate', (ctx) => html`<div style="padding: 8px;">${ctx.value.Name}</div>`);
registerScript('MyItemKey', (item) => item.Id);
```

`IgbVirtualScroll<TItem>` infers `TItem` from `Data`; name it (`TItem="Item"`) for an `@ref` field or with `DataJson` (`TItem="object"`). Set `KeyFunctionScript` (above: `MyItemKey`) when items move within `Data` — prepend, insert, sort, remove — so each rendered element stays with its item; without it items are keyed by index.

`igc-virtual-scroll` is `display: block` with a default height of `18.75rem`; set the height on the component itself (`style` or a `class`), since `class` and `style` land on the `igc-virtual-scroll` element. Methods such as `ScrollToIndexAsync` throw until the client element is live — `await EnsureReady()` first when calling one from `OnAfterRenderAsync(firstRender)`.

`Data` is compared by reference — assign a new collection instead of mutating in place, or the rendered window will not update. The whole collection crosses to the client on each assignment; leading items that are unchanged keep their measured sizes, so appending keeps the scroll position stable. `ScrollToIndexAsync(index)` scrolls to an item, optionally with `IgbScrollIntoViewOptions` for alignment and behavior. `StateChange` reports the rendered window (`StartIndex`, `EndIndex`, `ViewportSize`, `TotalSize`) and `DataRequest` asks for items not yet loaded. `Orientation` is `ContentOrientation.Vertical | Horizontal`, RTL is supported, and item sizes are measured after first render — `EstimatedItemSize` only seeds the initial scrollbar.
