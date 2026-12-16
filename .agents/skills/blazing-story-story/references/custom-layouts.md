# Custom layouts

Read this only when the built-in layouts (`CenteredLayout`, `FullFrameLayout`, `NoMarginLayout`) are not enough.

A layout is a normal Blazor layout component. It must do `@inherits LayoutComponentBase` and render `@Body`.

```razor
@inherits LayoutComponentBase

<YourThemeProvider>
    <div class="my-story-layout">
        @Body
    </div>
</YourThemeProvider>
```

Use it with `Layout="typeof(MyStoryLayout)"` on `<Stories>` or `<Story>`, or with `DefaultLayout` of `<BlazingStoryApp>` for all stories. Layouts at these three levels nest. They do not replace each other.

## What the preview frame offers

| Name | Where | Description |
|---|---|---|
| `--bs-preview-body-margin` | CSS custom property on `<body>` | The body margin. Not defined by default. The built-in layouts use `var(--bs-preview-body-margin, 16px)`. Set it to `0px` to remove the margin. |
| `--bs-zoom` | CSS custom property on `<body>` | The zoom level of the preview frame. Always use a fallback, `var(--bs-zoom, 1)`. |
| `data-bs-parent-frame` | HTML attribute on `<body>` | `"docs"` on a Docs page, `"story"` on the canvas page of a story, `"unknown"` when no Blazing Story page shows the frame (for example, `iframe.html` opened in a new tab by visual regression tests). |
| `ViewMode?` | Cascading value (since v1.0.0-preview.101) | The same information for C# code. `ViewMode.Docs`, `ViewMode.Story`, or `null`. |

CSS example.

```css
body[data-bs-parent-frame="docs"] .my-story-layout {
    padding: 0;
}
```

C# example.

```razor
@inherits LayoutComponentBase
@using BlazingStory.Addons

<div class="@(HostViewMode == ViewMode.Docs ? "compact" : "")">
    @Body
</div>

@code {
    [CascadingParameter]
    public ViewMode? HostViewMode { get; set; }
}
```

## Notes

- Scoped CSS (`*.razor.css`) works in a layout component, because the page of the preview frame loads the scoped CSS bundle of the app (`{AssemblyName}.styles.css`) in the project templates.
- CSS and JavaScript files that the stories need go into the page of the preview frame. That is `wwwroot/iframe.html` for Blazor WebAssembly, and `Components/Pages/IFramePage.razor` for Blazor Server. Do not add them to `index.html` or `IndexPage.razor`.
- For complete examples, see the built-in layouts at https://github.com/jsakamoto/BlazingStory/tree/main/BlazingStory/Components/Layouts
