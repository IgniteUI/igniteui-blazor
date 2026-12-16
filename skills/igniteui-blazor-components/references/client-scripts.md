# Client Scripts — `*Script` Parameters

Every component parameter ending in `Script` takes the **name** of a JavaScript function registered on the client, not code. Two kinds exist:

| Kind | Examples | Function receives | Returns |
|---|---|---|---|
| Template | `ItemTemplateScript`, `GroupHeaderTemplateScript`, `MessageHeaderScript`, … | a context object | an `html` template result, a string, a primitive — anything lit can render |
| Event handler | `ChangeScript`, `ClosingScript`, `FocusScript`, … — one per C# event | the DOM `CustomEvent` | nothing |

**Package scope.** Register through the `api.js` module below. How the older `igRegisterScript` / `igRemoveScript` / `igTemplating` window globals behave depends on the package:

- **`IgniteUI.Blazor.Lite` on its own:** `api.js` only; the globals do not exist.
- **Full product 26.2+** (`IgniteUI.Blazor` / `IgniteUI.Blazor.Trial`: grids, charts, Dock Manager): `api.js` for every component. The globals still work but are deprecated — every call logs a console deprecation warning. They are defined once Blazor starts; a page script that calls `igRegisterScript` or `igRemoveScript` earlier needs the `app.bundle.js` tag, which queues those calls. `igTemplating.html` cannot be queued: it only works once the components have loaded.
- **Full product 26.1.x and earlier:** no `api.js`. Register through `igRegisterScript(name, fn, shouldCall)`, which the `app.bundle.js` tag installs, and take `html` from `igTemplating`.

The global's `shouldCall` defaults to `true` and `registerScript`'s to `false`: pass `false` to `igRegisterScript` for handlers and templates, and drop that `false` when converting the call to `registerScript`.

## Registering

```html
<script type="module" src="my-scripts.js"></script>
```

```js
// wwwroot/my-scripts.js
import { registerScript, html } from './_content/IgniteUI.Blazor/api.js';

registerScript('CityItem', ({ item }) => html`<b>${item.Name}</b> <small>${item.Country}</small>`);

registerScript('OnDialogClosing', (evt) => {
    if (!confirm('Discard changes?')) {
        evt.preventDefault();
    }
});
```

- The specifier is relative to the importing script's own URL: `./_content/…` from a script at the wwwroot root, `../_content/…` from a subfolder. A classic script's `import()` resolves it against the document base.
- **Register before components render.** A page-level `type="module"` script alone does not guarantee this ordering: Blazor can auto-start before the module finishes loading. For grids and other full-product-only components, register from an awaited app JS initializer (`beforeWebStart` for Blazor Web Apps, `beforeStart` for classic Server/WASM), returning or awaiting any registration imports; alternatively, disable Blazor autostart and await the registration import before calling `Blazor.start()`. A late registration still reaches general components from `IgniteUI.Blazor.Lite` (including under the full product 26.2+), but a grid ignores it and logs `[Ignite UI] script '…' is not registered`; do not rely on replay for charts or Dock Manager either.
- The registered function is the script. For the few parameters that take a *value* rather than a function (e.g. `DataScript`), pass `true` as the third argument (`shouldCall`): the function is then called once when the parameter resolves and its result is used.
- Other exports: `removeScript(name)`, and `html` — the lit-html template tag, the same instance the components render with. Typings ship at `_content/IgniteUI.Blazor/api.d.ts`.
- From a classic (non-module) script use a dynamic import (no top-level `await` there): `import('./_content/IgniteUI.Blazor/api.js').then(({ registerScript, html }) => { /* register */ });`

## Templates

A template function receives one context object and returns an `html` template result, a string, a primitive value — anything lit can render. `html` is only needed for markup; plain text can be returned directly, and an empty string renders nothing.

The context mirrors the component's .NET template context: the same data is exposed under the same names — the item for a list item, the message for a chat message — so start from the component's C# template context type when writing one. One exception: a Combo group header gets `{ item }`, a record holding the group's value under the `GroupKey` field, which the C# `IgbComboGroupHeaderContext` of `IgniteUI.Blazor.Lite` exposes as `Key`.

```razor
@* Full product 26.1.x and earlier: T="string" in place of TValue and TItem *@
<IgbCombo TValue="string" TItem="City" Data="Cities" ValueKey="Id" DisplayKey="Name" GroupKey="Country"
          ItemTemplateScript="CityItem" GroupHeaderTemplateScript="CountryHeader" />
```

```js
registerScript('CityItem', ({ item }) => html`
    <b>${item.Name}</b>
    <small>${item.Country}</small>
`);

registerScript('CountryHeader', ({ item }) => `🌍 ${item.Country}`);
```

```razor
<IgbChat Options="ChatOptions" />

@code {
    private IgbChatOptions ChatOptions = new()
    {
        CurrentUserId = "user",
        Renderers = new IgbChatRenderers { MessageHeaderScript = "AgentHeader" }
    };
}
```

```js
registerScript('AgentHeader', ({ message }) => {
    if (message.sender === 'user') {
        return '';
    }
    return html`
        <div style="display: flex; align-items: center; gap: 8px;">
            <igc-avatar shape="circle" src="/agent.jpg"></igc-avatar>
            <b>Support Agent</b>
        </div>
    `;
});
```

`html` is the Lit HTML template tag: `${}` interpolates values, `@click=${fn}` binds listeners, and so on. Ignite UI web components (`<igc-avatar>`, `<igc-icon-button>`, …) work inside a template as long as the custom element is defined: registering the module (`AddIgniteUIBlazor(typeof(IgbAvatarModule), …)` in `Program.cs`) defines it, as does using the corresponding Blazor component anywhere in the app. Without either, `<igc-avatar>` is an undefined element and renders nothing.

## Event handler scripts

```razor
<IgbDialog ClosingScript="OnDialogClosing">…</IgbDialog>
```

```js
registerScript('OnDialogClosing', (evt) => {
    if (!confirm('Discard changes?')) {
        evt.preventDefault();   // igcClosing is cancelable
    }
});
```

The function is attached as a listener for the matching `igc*` DOM event on the component's element. `evt.detail` holds the event arguments where the event has any; cancelable events (`Opening`/`Closing` on dialogs, dropdowns and the like, `ActiveStepChanging` on the stepper, tree expand/collapse and selection changes, `Change` on some inputs) are cancelled with `evt.preventDefault()`. The grids (`IgbGrid`, `IgbTreeGrid`, `IgbHierarchicalGrid`) and `IgbPaginator` are different: none of their events is cancelable, and `preventDefault()` is ignored. Cancel a grid action by setting `evt.detail.cancel = true` in its `*Script` handler (`CellEditScript`, `RowEditScript`, `SortingScript`, `FilteringScript`, `RowAddScript`, `RowDeleteScript`, the paginator's `PagingScript`, …).

A script handler that calls back into .NET (`dotNetRef.invokeMethodAsync('Method', …)`) lands in a `[JSInvokable]` method, and Blazor does not re-render after it. End that method with one `StateHasChanged()` when it changes what the page shows — no `InvokeAsync` is needed, the call already runs on the renderer's dispatcher. Prefer the C# event when you don't need the script's synchronous `preventDefault()`. If that event is an `EventCallback<T>`, its handler re-renders automatically; the full product's `Action<T>` events (gauge `ValueChanged`, chart move events such as `SeriesPointerMove` / `SeriesMouseMove`, `IgbGrid` `RowAdded` / `RowDeleted` / `CellEditDone`, …) do not, so keep one `StateHasChanged()` in those handlers. Chart series Enter / Leave / Click and the pie's `SliceEnter` / `SliceHover` / `SliceLeave` are `EventCallback`s and need none.
