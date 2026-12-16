---
allowed-tools: Glob Grep Read Write Edit
compatibility: Designed for Blazing Story projects (a Blazor-based Storybook clone for .NET). Requires a .Stories project referencing BlazingStory NuGet packages. Covers features up to Blazing Story v1.0.0-preview.104, and skips features newer than the installed version.
description: Implement or update a Blazing Story story file (.stories.razor) for a Blazor UI component. Use when the user says "create a story for component X", "add stories for X", or asks to add story variants, change <ArgType> or <Arg> settings, hide a parameter from the Controls panel, set a story layout, or add tags (badges such as "beta" or "deprecated") to stories in a Blazing Story (.NET / Blazor / Storybook) project.
license: Unlicense
metadata:
    author: jsakamoto
    github-path: skills/blazing-story-story
    github-ref: refs/tags/v1.0.9
    github-repo: https://github.com/BlazingStory/agent-skills
    github-repo-id: "1219072386"
    github-tree-sha: 258c9e73e58ef0ef14dcaffaf33a77be35a0a8ab
name: blazing-story-story
---
# Blazing Story Story Implementation

Create a `.stories.razor` file for a Blazor component in the currently open Blazing Story project.

## Investigation policy

The main goal of this policy is to free the developer from approving "may I run this command?" prompts one by one. Many of those prompts come from operations that look around outside the project. Most of the knowledge needed to write a story file is already available without them.

Implement the story relying primarily on the following.

- The guidance in this skill file, and the files in its `references/` folder when this file points to them
- Your own knowledge of C#, .NET, Blazor, and general web/UI development
- Other relevant skills available in this environment
- Already-configured MCP servers and tools. If the Blazing Story MCP server of the app is connected, its `getComponentParameters` and `getComponentStories` tools tell you the parameters of a component and the stories that already exist.
- Read-only exploration of the current project (listing, searching, and reading files)

**Avoid** operations that inspect the NuGet package cache folder, decompile Blazing Story DLLs, or otherwise probe the installed package contents. They are slow, need the developer's approval for each command, and break the flow of work.

If you need implementation details that the sources above do not cover, read the published source code on GitHub at https://github.com/jsakamoto/BlazingStory **instead of** the local NuGet cache or decompiled DLLs. The documentation site is at https://blazingstory.github.io/docs/.

Relax this policy only when there is really no other way.

## Step 1. Identify the target component

From the user's request, find the component name (for example `Button` or `Rating`). When the skill is run as a slash command, the name may come as its argument.

## Step 2. Read the component

Search the workspace for the `.razor` file of the component (for example `Button.razor`), and its code-behind file (`Button.razor.cs`) if there is one. Note the following.

- Every `[Parameter]` property and its type. The type decides which control the Controls panel shows (see "Controls panel" below).
- `RenderFragment` parameters, such as `ChildContent`.
- `EventCallback` and `EventCallback<T>` parameters. The Actions panel logs them automatically, so the story does not need to do anything for them.
- Enum types used by parameters, and how many values each one has.
- Parameters that conflict with each other, such as `Content` and `ChildContent`. One of them may be a candidate for `Hidden="true"`.
- Whether the component class has the `[Obsolete]` attribute (see "Tags" below).

## Step 3. Locate the stories project

Find the stories project. It is usually a separate project named `*.Stories`, or a project with a `Stories/` folder. Look at existing `.stories.razor` files to learn the folder layout, the title paths, and the `@using` conventions. Also read `_Imports.razor`. The project templates already import `BlazingStory.Components`, `BlazingStory.Components.Layouts`, `BlazingStory.Configurations`, and `BlazingStory.Types`.

Blazing Story looks for stories only in the assemblies passed to the `Assemblies` parameter of `<BlazingStoryApp>` (usually in `App.razor`). If you put the story file in another project, such as a shared Razor class library, check that its assembly is in that list. Blazing Story reports no error for an assembly that is not listed. The stories simply do not appear in the sidebar.

Check the version of the `BlazingStory` package in the project file of the stories project (or in `Directory.Packages.props` when the solution uses central package management). This skill notes "since v1.0.0-preview.N" for newer features. Do not use a feature that is newer than the installed version, because the story will not compile or the feature will not work. Tell the developer which feature you left out and which version adds it.

## Step 4. Decide the story file path

If a `.stories.razor` file for the component already exists, update that file instead of creating a second one. Otherwise, put the new file in the `Stories/` folder of the stories project. Follow the existing category folders if there are any. Name the file `ComponentName.stories.razor`.

For example, `MyApp.Stories/Stories/Components/Button.stories.razor`.

## Step 5. Write the story file

Use the following structure.

```razor
@attribute [Stories("Category/ComponentName")]

@* Add @using directives only for namespaces not already imported via _Imports.razor *@

<Stories TComponent="ComponentName" Layout="typeof(CenteredLayout)">

    @* Place all <ArgType> elements first, then the <Story> elements. *@
    <ArgType For="_ => _.Size" Control="ControlType.Select" />
    <ArgType For="_ => _.BackgroundColor" Control="ControlType.Color" />

    <Story Name="Default">
        <Arguments>
            <Arg For="_ => _.Text" Value='"Click me"' />
            <Arg For="_ => _.Size" Value="ButtonSize.Medium" />
            @* Only when the component has a RenderFragment parameter. Reference a @code field. *@
            <Arg For="_ => _.ChildContent" Value="_content" />
        </Arguments>
        <Template>
            <ComponentName @attributes="context.Args" />
        </Template>
    </Story>

</Stories>

@code {
    // Define RenderFragment values here only when the component has RenderFragment parameters.
    private RenderFragment _content = @<text>Label</text>;
}
```

### File and title

- The file name must end with `.stories.razor`. Blazing Story builds the "Show code" view of the Docs page only from files with this suffix.
- The argument of `[Stories("...")]` is a `/`-separated path. It decides the place in the sidebar navigation tree. Make it follow the folder path under `Stories/`. For example, a file at `Stories/Components/Button.stories.razor` gets `[Stories("Components/Button")]`.
- `TComponent` of `<Stories>` is the component type. The Controls panel is built from the parameters of this type.

### `<Story>`

- Each `<Story Name="...">` is one variant in the sidebar.
- Always include a `"Default"` story as the baseline.
- Add more stories for meaningful parameter combinations, such as `"Large"`, `"Disabled"`, or `"With Icon"`.
- When the purpose of a story is not obvious from its name, add a `<Description>` render fragment inside `<Story>`. The Docs page shows its HTML below the story name.

  ```razor
  <Story Name="Disabled">
      <Description>Shows the button when the user cannot click it.</Description>
      ...
  ```

### Tags

Since v1.0.0-preview.104, `<Stories>` and `<Story>` have a `Tags` parameter. Some tags appear as badges next to the items in the sidebar and in the toolbar.

```razor
<Stories TComponent="Button" Tags="beta, version:1.2.0">
    <Story Name="Default">...</Story>
    <Story Name="Primary" Tags="!beta, new">...</Story>
</Stories>
```

- `Tags` is one string of comma-separated tags. Do not write a collection such as `@(["beta"])`.
- A story inherits the tags of its `<Stories>`. A tag that starts with `!` removes an inherited tag. In the example above, "Primary" has `version:1.2.0` and `new`.
- These tags show a badge by default. `new`, `alpha`, `beta`, `rc`, `experimental`, `deprecated`, `outdated`, `danger`, `code-only`, and any tag that starts with `version:` or `v:` (the badge shows the part after the colon). Other tags are allowed, but they show no badge.
- If the component class has the `[Obsolete]` attribute, Blazing Story adds the `deprecated` tag by itself. Do not add it by hand. `Tags="!deprecated"` removes it.
- A stories file for an obsolete component gets the C# warning CS0618. Put these lines at the top of the file, after the `@attribute` and `@using` lines, to suppress it.

  ```razor
  @{
  #pragma warning disable CS0618
  }
  ```

Add tags only when the user asks for them, or when the component clearly has such a status (for example, its documentation comment says it is experimental). Do not invent tags.

### `<Arguments>` and `<Arg>`

- `<Arg For="_ => _.ParamName" Value="..." />` sets the initial value of a parameter for that story.
- The `Value` attribute is always a C# expression, because its type comes from the `For` lambda (a generic type parameter). So a string value must be a C# string literal. `Value="Hello"` makes the compiler look for an identifier named `Hello`.

  | Parameter type | How to write `Value` |
  |---|---|
  | `string` | `Value='"Hello"'` (single quotes outside, double quotes inside) |
  | `bool`, numbers | `Value="false"`, `Value="3"`, `Value="1.5"` |
  | Enum | `Value="ButtonSize.Large"` |
  | Date and time | `Value="new DateOnly(2026, 6, 4)"`, `Value="new TimeOnly(9, 30, 0)"`, `Value="new DateTime(2026, 6, 4, 9, 30, 0)"` |
  | Arrays and lists | `Value='new[] { "A", "B" }'`, or `Value="_items"` with a field in `@code` |
- For a `RenderFragment` parameter, define the value in the `@code` block and reference it from `<Arg>`.

  ```razor
  <Arg For="_ => _.ChildContent" Value="_content" />

  @code {
      private RenderFragment _content = @<text>Click me</text>;
  }
  ```

- Do **not** write the child content directly inside the component tag in `<Template>`. That sets `ChildContent` in markup, so the Controls panel can no longer change it.

### `<Template>`

- Always add `@attributes="context.Args"` to the component tag. This passes the values from the Controls panel to the component.
- Do **not** set `EventCallback` parameters (such as `OnClick`) in the markup. The Actions panel passes its own callbacks for them through `context.Args`, and logs each call. A callback written in the markup replaces that, and the Actions panel stops logging the event.
- Pass a value directly in the markup only when `context.Args` cannot carry it, such as an attribute that is not a component parameter.
- The "Show code" view of the Docs page shows the markup inside `<Template>`, with the current argument values filled in. Keep the markup simple so that it reads well as sample code.

### Null-forgiving operator

When the component type allows `null`, use `_ => _!.PropertyName` in `For` lambdas.

```razor
<ArgType For="_ => _!.Color" Control="ControlType.Color" />
```

### `@using` directives

Check whether the component namespace is already imported globally (for example, by `_Imports.razor`). Add `@using` only when it is needed.

## Controls panel

### Controls chosen automatically by parameter type

You usually do not need `<ArgType>`. The Controls panel picks a control from the parameter type.

| Parameter type | Control |
|---|---|
| `string` | Text area (color picker with `ControlType.Color`) |
| `bool` | Toggle |
| Enum types | Radio buttons (dropdown with `ControlType.Select`) |
| Numeric types, such as `int`, `double`, and `decimal` | Number input |
| `DateOnly`, `TimeOnly`, `DateTime`, `DateTimeOffset` | Date and time inputs of the browser (since v1.0.0-preview.102) |
| Arrays and lists of `string`, `bool`, numbers, or enums, such as `string[]` and `List<int>` | List of items with add and remove buttons |
| `RenderFragment` | Text area (only plain text can be entered, not markup or components) |
| Any other type | No control. The panel shows only the current value as text. |

The nullable forms (such as `int?` and `DateOnly?`) also get a radio button that sets the value to `null`.

### `<ArgType>`

`<ArgType For="_ => _.Param" ... />` goes inside `<Stories>`, before the `<Story>` elements. It applies to every story in the file. It has these parameters.

| Parameter | Meaning |
|---|---|
| `Control` | The `ControlType` used for the parameter (see below). |
| `Hidden` | `true` removes the parameter from the Controls panel and from the parameter table of the Docs page. The value is still passed to the component (since v1.0.0-preview.103). |
| `DefaultValue` | The initial value for all stories in the file. Its type is `object`, so write a C# expression, such as `DefaultValue='"#ff0000"'`. An `<Arg>` in a story wins over it. |
| Child content | A custom parameter controller component (see below). |

### `ControlType` values

This is the **complete list**. Do not invent or guess any other member. There is no `ControlType.Boolean`, `ControlType.Text`, `ControlType.Number`, `ControlType.Date`, `ControlType.Toggle`, `ControlType.Array`, or `ControlType.Object`.

- `ControlType.Default`. The control is chosen from the parameter type (the table above). This is the default, so you never need to write it.
- `ControlType.Radio`. Radio buttons. This is already the default for enums.
- `ControlType.Select`. Dropdown list for enums. Good for enums with five or more values. With more than 20 values, the dropdown also gets a search box.
- `ControlType.Color`. Color picker. Works only for `string` parameters.
- `ControlType.None` (since v1.0.0-preview.103). The parameter stays in the Controls panel and the Docs page, but it has no editor. The panel shows its current value as text. This is the same as `control: false` in Storybook.

If no value fits, do not guess a member name. Leave out `<ArgType>`, or use a custom parameter controller.

### Show without editing, or hide completely

| Setting | Row in the Controls panel and the Docs page | Editor |
|---|---|---|
| `Control="ControlType.None"` | Stays | None. The current value is shown as text. |
| `Hidden="true"` | Removed | None |

- Use `ControlType.None` for a parameter that readers should see but should not change, such as a value that only makes sense with the story's fixed data.
- Use `Hidden="true"` for a parameter that only adds noise or conflicts with another one, for example `ChildContent` when the component also has `Content`. A story can still fix the value with `<Arg>`.
- `Hidden` and `Control` are separate settings, so you can set both.

### Custom parameter controllers

When no built-in control fits a parameter (for example, a `[Flags]` enum that should be edited with checkboxes), the story can give its own editor component as the child content of `<ArgType>` (since v1.0.0-preview.87). **Before you write one, read [references/custom-parameter-controllers.md](references/custom-parameter-controllers.md).**

## Layouts

`Layout` of `<Stories>` is optional. Blazing Story ships three layouts in the `BlazingStory.Components.Layouts` namespace (since v1.0.0-preview.81).

- `CenteredLayout` centers the component horizontally and vertically. Good for buttons, badges, icons, and other small elements.
- `FullFrameLayout` makes the content fill the preview frame, with margins. Good for panels, cards, and containers that depend on the available size.
- `NoMarginLayout` removes all margins, so the content goes edge to edge. Good for page shells and components that control their own spacing.

Leave out `Layout` when you are not sure, or when no layout is needed.

- You can also set `Layout` on a single `<Story>`. Layouts at different levels do **not** replace each other. They **nest**. The app-level layout (`DefaultLayout` of `<BlazingStoryApp>`) is the outermost, the `<Stories>` layout is inside it, and the `<Story>` layout is the innermost.
- If `BlazingStory.Components.Layouts` is not imported by `_Imports.razor`, add `@using BlazingStory.Components.Layouts` to the story file.

### Custom layouts

If the built-in layouts are not enough, the developer can write a layout component. **Before you write one, read [references/custom-layouts.md](references/custom-layouts.md).**

## Step 6. Verify

After writing the file, briefly report the following.

- The path of the created file
- The stories you added, and which parameter variants each one covers
- The `<ArgType>` settings you applied (`Control`, `Hidden`, `DefaultValue`, custom controllers)
- The tags you added, if any, and the CS0618 suppression for an obsolete component
- Assumptions you made, such as the chosen `Layout` or optional parameters you left out
- Anything the developer must do, such as adding the assembly to `Assemblies` of `<BlazingStoryApp>`
