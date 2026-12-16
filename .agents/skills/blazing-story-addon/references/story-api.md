# Story API for addon components

Read this when a panel or a preview decorator uses the `IStory` cascading parameter beyond `Title` and `Name`, for example to list parameters or to follow argument changes. Also read it when an item label or a toolbar content uses `INavigationItem`.

Panels and preview decorators receive the current story as `IStory?` (in `BlazingStory.Abstractions`).

| Member | Type | Description |
|---|---|---|
| `Title` | `string` | Title of the stories container, such as `"Examples/UI/Button"` |
| `Name` | `string` | Name of this story, such as `"Primary"` |
| `Description` | `RenderFragment?` | The `<Description>` content of the story, if any |
| `ComponentType` | `Type` | Type of the target UI component |
| `StoriesRazorDescriptor` | `StoriesRazorDescriptor` | Descriptor of the `.stories.razor` component that defines this story |
| `Context` | `IStoryContext` | Arguments and parameters of the story (see below) |
| `NavigationPath` | `string` | Unique path of the story, such as `"examples-ui-button--primary"`. Use it as a key for the story. |
| `Tags` | `IReadOnlyList<string>` | Tags of the story, such as `"beta"` (since v1.0.0-preview.104). They include the tags inherited from `<Stories>`, without the tags removed with `!`. |

`IStory.Context` is an `IStoryContext`.

| Member | Type | Description |
|---|---|---|
| `Args` | `IReadOnlyDictionary<string, object?>` | Current argument values by parameter name |
| `Parameters` | `IEnumerable<IComponentParameter>` | Parameters of the component |
| `ArgumentChanged` | `event AsyncEventHandler?` | Raised when an argument value changes |
| `ArgumentsReset` | `event AsyncEventHandler?` | Raised when the arguments are reset |
| `ShouldRender` | `event EventHandler?` | Raised to ask for a re-render of the story |
| `GetNoEventParameterCount()` | `int` | Number of parameters that are not event callbacks |
| `InitArgument(name, value)` | `void` | Sets the initial value of an argument |
| `ResetArgumentsAsync()` | `ValueTask` | Resets all arguments to their initial values |
| `AddOrUpdateArgumentAsync(name, newValue)` | `ValueTask` | Adds or changes an argument value |
| `InvokeShouldRender()` | `void` | Asks the story to re-render |

Each `IComponentParameter` in `Context.Parameters` has these members.

| Member | Type | Description |
|---|---|---|
| `Name` | `string` | Parameter name |
| `Type` | `Type` | Type of the parameter |
| `TypeStructure` | `TypeStructure` | Whether the type is nullable or generic, and its primary type |
| `Summary` | `MarkupString` | Summary from the XML documentation comment |
| `Required` | `bool` | Whether the parameter is required |
| `Control` | `ControlType` | Control of the Controls panel (`Default`, `Radio`, `Select`, `Color`, `None`) |
| `DefaultValue` | `object?` | The `DefaultValue` set by `<ArgType>` |
| `UserControllerFragment` | `RenderFragment?` | The custom parameter controller given as child content of `<ArgType>` |
| `Hidden` | `bool` | `true` when `<ArgType Hidden="true">` hides the parameter from the Controls panel and the Docs page (since v1.0.0-preview.103). Respect it if your panel lists parameters. |
| `UpdateSummaryFromXmlDocCommentAsync()` | `ValueTask` | Loads `Summary` from the XML documentation file |
| `GetParameterTypeStrings()` | `IEnumerable<string>` | Type names of the parameter, as strings |

## Usage notes

- Subscribe to `Context.ArgumentChanged` and `ArgumentsReset` when the story changes (in `OnParametersSet`) if a panel must update with the arguments. Unsubscribe from the previous story, and again in `Dispose`.
- Treat `Args` as read-only. Change values with `AddOrUpdateArgumentAsync`.
- `Story` may be `null` before a story is selected. Always check for `null`.

# `INavigationItem`

Since v1.0.0-preview.104. An `INavigationItem` (in `BlazingStory.Abstractions`) is one item of the sidebar tree. An item label receives it as the `Item` parameter. A toolbar content can receive the item of the current page as a cascading parameter.

| Member | Type | Description |
|---|---|---|
| `Type` | `NavigationItemType` | Kind of the item. `Container` (a folder), `Component`, `Story`, `Docs`, or `CustomPage` |
| `Caption` | `string` | The text shown in the sidebar, such as `"Primary"` |
| `NavigationPath` | `string` | Path of the item, such as `"examples-button--primary"`. For a story, a Docs page, or a custom page, it is also the ID in the story index. |
| `Tags` | `IReadOnlyList<string>` | Tags of the item. A component and its Docs page have the tags of `<Stories>`. A story has its own resolved tags. |
| `Parent` | `INavigationItem?` | The parent item, or `null` at the top level |
| `Story` | `IStory?` | The story, or `null` when the item is not a story |
| `ComponentType` | `Type?` | Type of the target UI component, or `null` for a folder or a custom page |

`NavigationItemType` is in the `BlazingStory.Abstractions` namespace since v1.0.0-preview.104. Before that, it was in `BlazingStory.Internals.Models`.
