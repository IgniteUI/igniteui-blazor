# Custom parameter controllers

Available since Blazing Story v1.0.0-preview.87.

When no built-in control fits a parameter, give your own component as the child content of `<ArgType>`. It then replaces the control for that parameter, and `Control="..."` is ignored.

```razor
<ArgType For="_ => _.TestEnum">
    <MyCustomController />
</ArgType>
```

## Implementing the controller component

A custom controller must derive from `ParameterControllerBase` (namespace `BlazingStory.Addons.BuiltIns.Panel.Controls.ParameterControllers.Controllers`, in the `BlazingStory.Addons.BuiltIns` assembly). The stories project already references that assembly through the `BlazingStory` package.

```razor
@using BlazingStory.Addons.BuiltIns.Panel.Controls.ParameterControllers.Controllers
@inherits ParameterControllerBase

@* render the editing UI for the current parameter here *@

@code {
    // Read the current parameter value.
    private MyEnum GetValue()
        => this.Context.Value == null ? MyEnum.None : (MyEnum)this.Context.Value;

    // Write a new value back through the Controls panel.
    private async Task OnChange(MyEnum newValue)
    {
        await this.OnInputAsync(newValue);
    }
}
```

`ParameterControllerBase` gives the component two things.

- `this.Context`, a `ParameterControllerContext` with these members.

  | Member | Type | Description |
  |---|---|---|
  | `Context.Value` | `object?` | The current value. Cast it to the parameter type. It may be `null`. |
  | `Context.Key` | `string` | A unique key for this controller instance. Useful for `id` and `name` attributes. |
  | `Context.Parameter` | `IComponentParameter` | Metadata of the parameter, such as `Name`, `Type`, `TypeStructure`, `DefaultValue`, and `Hidden`. |
  | `Context.OnInput` | `EventCallback<ParameterInputEventArgs>` | The underlying callback. Call `OnInputAsync` instead. |

- `this.OnInputAsync(object? value)`. Call it to send a new value to the parameter, so that the preview updates.

## Notes

- The lifecycle is the normal Blazor one. Prepare data (such as the enum names) in `OnInitialized` or `OnParametersSet`.
- Since v1.0.0-preview.103, an exception in a controller stops only its own row of the Controls panel. The row shows "This control stopped because of an error." and tries again when the value changes.
- Put the controller component in the stories project, for example next to the story file or in a `Controllers/` folder.

## Example of a `[Flags]` enum edited with checkboxes

```razor
@using BlazingStory.Addons.BuiltIns.Panel.Controls.ParameterControllers.Controllers
@inherits ParameterControllerBase

@foreach (var name in this._enumNames)
{
    var isChecked = GetValue().HasFlag(Enum.Parse<MyFlags>(name));
    <div>
        <label>
            <input type="checkbox" checked="@isChecked"
                   @onchange="@(arg => this.OnChange(name, arg))" />
            <span>@name</span>
        </label>
    </div>
}

@code {
    // Selectable flags, without "None".
    private string[] _enumNames = [];

    protected override void OnInitialized()
    {
        this._enumNames = Enum.GetNames<MyFlags>().Skip(1).ToArray();
    }

    private MyFlags GetValue()
        => this.Context.Value == null ? MyFlags.None : (MyFlags)this.Context.Value;

    private async Task OnChange(string name, ChangeEventArgs arg)
    {
        var flag = Enum.Parse<MyFlags>(name);
        if (bool.TryParse(arg.Value?.ToString(), out var isChecked))
        {
            var value = GetValue();
            value = isChecked ? (value | flag) : (value & ~flag);
            await this.OnInputAsync(value);
        }
    }
}
```

The working version in the Blazing Story repository is at https://github.com/jsakamoto/BlazingStory/tree/main/Tests/Fixtures/UserControllerStory1
