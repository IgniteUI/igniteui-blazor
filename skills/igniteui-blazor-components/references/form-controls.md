# Form Controls

Module for every component below is `Igb<Name>Module` (`IgbInputModule`, `IgbComboModule`, …); `IgbSlider` and `IgbRangeSlider` have separate modules. Registration is covered in [`setup.md`](./setup.md).

Verify exact members with `get_api_reference` / `get_doc` when the MCP server is available — the tables here list the members these controls are normally driven by, not their full API.

From 26.2 the full `IgniteUI.Blazor` takes these components from `IgniteUI.Blazor.Lite`, so what this file says about Lite also holds for the full product 26.2+. Where the full product 26.1.x and earlier differs, each section says so. In `IgniteUI.Blazor.Lite` (and so the full product 26.2+), Calendar, Color Picker, Date Picker, Date Range Picker, Date Time Input, Radio Group, Range Slider, Rating, Select and Slider are generic over `TValue`, the type of their value; each section lists the types it takes. Razor infers `TValue` from `@bind-Value` or `Value`, but not through a method group, so set it when there is no value, or when a method handles an event that carries the value. Those events carry generic args, such as `IgbNumberEventArgs<TValue>`:

```razor
<IgbSlider TValue="double" @bind-Value="Volume" Change="OnVolumeChange" />

@code {
    double Volume { get; set; } = 40;
    void OnVolumeChange(IgbNumberEventArgs<double> e) => Console.WriteLine(e.Detail);
}
```

## Text inputs

`IgbInput` and `IgbTextarea` are separate components (`IgbTextarea` does not derive from `IgbInputBase`), but both take `Label`, `Placeholder`, `Outlined`, `Disabled`, `Required`, `Invalid`, `ReadOnly`, `MinLength` / `MaxLength`, plus `Value` / `ValueChanged`. Their typing events have **different names**.

```razor
<IgbInput @bind-Value="UserName" Label="Username" Placeholder="e.g. John Doe">
    <IgbIcon slot="prefix" IconName="person" Collection="material" />
</IgbInput>

<IgbTextarea @bind-Value="Notes" Label="Notes" Rows="4" Resize="TextareaResize.Vertical" Input="OnNotesInput" />

@code {
    string? UserName { get; set; }
    string? Notes { get; set; }
    void OnNotesInput(IgbComponentValueChangedEventArgs e) => Console.WriteLine(e.Detail);
}
```

| Member | Type | Notes |
|---|---|---|
| `Value` / `@bind-Value` | `string` | The correct way to read and write the value. On both `IgbInput` and `IgbTextarea` the bound value updates on commit (blur / `Change`), not per keystroke; for live text handle `InputOcurred` (`IgbInput`) or `Input` (`IgbTextarea`) |
| `DisplayType` | `InputType` | `IgbInput` only — text, password, email, number, … |
| `InputOcurred` | `EventCallback<IgbComponentValueChangedEventArgs>` | `IgbInput` only — fires while typing (name is spelled with one `c`) |
| `Input` | `EventCallback<IgbComponentValueChangedEventArgs>` | `IgbTextarea` only — fires on every keystroke; `Detail` is the current text |
| `Change` | `EventCallback<IgbComponentValueChangedEventArgs>` | Fires on commit / blur |
| `Focus`, `Blur` | `EventCallback<IgbVoidEventArgs>` | |
| `Rows`, `Resize`, `Wrap` | | `IgbTextarea` only |

A wrong event name does not fail the build: the unmatched attribute is passed to the element as text. `<IgbTextarea InputOcurred="OnInput" />` compiles without a warning, and the handler never runs.

`IgbInput` has **no** `GetValueAsync()`. Bind with `@bind-Value` instead of reading imperatively.

Icons in `prefix` / `suffix` slots must be `IgbIcon`. A `<span class="material-icons">` is `display: inline`, so `vertical-align` is ignored inside the slot's flex box and the glyph drifts to the top.

## Mask Input

```razor
<IgbMaskInput @bind-Value="Phone" Mask="(000) 000-0000" Label="Phone Number" Prompt="_" />
```

`0` = digit, `L` = letter, `A` = alphanumeric. `ValueMode` (`MaskInputValueMode`) selects whether `Value` includes the literal mask characters.

## Combo Box

```razor
<IgbCombo Data="Cities" ValueKey="Id" DisplayKey="Name" @bind-Value="SelectedCityIds"
          Label="Select Cities" Placeholder="Pick a city" />

@code {
    private List<City> Cities = SampleData.Cities;
    private string[] SelectedCityIds = [];
    record City(string Id, string Name, string Country);
}
```

The combo is generic over its value type: the `ValueKey` property's type (here `City.Id`, `string`), or the item type when there is no `ValueKey`. `Value` is an array of it, even with `SingleSelect`. The full `IgniteUI.Blazor` 26.1.x and earlier names it `T`; `IgniteUI.Blazor.Lite` names it `TValue` and adds `TItem`, the item type `Data` takes. Razor infers them from `@bind-Value` and `Data`, so the example sets neither. Set them when there is nothing to infer them from, and in Lite whenever the combo has a `Change` handler, as its args are `IgbComboChangeEventArgs<TValue, TItem>`: `<IgbCombo T="string" …>` in the full product 26.1.x and earlier, `<IgbCombo TValue="string" TItem="City" …>` in Lite. `IgbCombo` does not participate in a plain HTML `<form>`; bind its value explicitly.

The combo can search and lazy load remote data:

```razor
<IgbCombo @bind-Value="_selected" ValueKey="Id" DisplayKey="Name"
          FilteringOptions="_remote" Data="_items" TotalItemCount="_total" Loading="_loading"
          SearchInput="OnSearch" DataRequest="OnMore" />

@code {
    private readonly IgbFilteringOptions _remote = new() { Mode = ComboFilteringMode.Remote };
    private ObservableCollection<Product> _items = [];   // System.Collections.ObjectModel
    private int[] _selected = [];
    private double? _total;
    private bool _loading;
    private string _search = "";
    private int _version;   // bumped per search; replies to an older search are dropped

    private async Task OnSearch(IgbComboSearchInputEventArgs e)
    {
        var search = e.Detail.SearchText ?? "";
        var version = ++_version;
        _search = search;
        _loading = true;
        try
        {
            var (page, total) = await Api.SearchAsync(search, skip: 0, take: 50);
            if (version != _version) return;          // a newer search is running
            _items = new(page);                        // a search replaces the data
            _total = total;
        }
        finally
        {
            if (version == _version) _loading = false;
        }
    }

    private async Task OnMore(IgbVirtualScrollDataRequestEventArgs e)
    {
        var version = _version;
        var start = (int)e.Detail.StartIndex;
        var (page, total) = await Api.SearchAsync(_search, start, (int)e.Detail.Count);
        if (version != _version) return;              // the page belongs to an older search
        foreach (var p in page.Skip(Math.Max(0, _items.Count - start)))
        {
            _items.Add(p);                             // appends send only the new items to the client
        }
        _total = total;
    }
}
```

Without `Mode = Remote` the combo filters `Data` itself and `DataRequest` never fires. Append pages to an `ObservableCollection` rather than assigning a new list: a new `Data` re-sends every item. The remote API is experimental: add `<NoWarn>$(NoWarn);IGB0001</NoWarn>` to the project file. Remote mode requires `ValueKey` for object items (the combo throws without it); `Value` can hold keys of items not loaded yet, which show no text until loaded. A new `Data` keeps the selection, so set `Value` to `[]` to clear it with the data. Selected items of earlier data still resolve in `Change` and `GetSelectionAsync()` when a search assigns a new collection, not when it clears the bound one. The selection methods (`SelectAsync()`, `DeselectAsync()`, …) do not update `Value`; in a bound combo, set `Value` instead. `SearchInput` does not carry the `CaseSensitiveIcon` state, so leave that icon off in remote mode. Other Lite options: `ShowSelectAll` and `GroupSelection` (with `GroupKey`) add select-all options in multiple selection; `SelectionCommit="ComboSelectionCommit.Confirm"` holds the user's changes until Enter or Apply, emitting `PendingChange` per toggle and one `Change` of `ComboChangeType.Commit`; `Closing` / `Closed` carry `IgbComboClosingEventArgs` with `Detail.Trigger`.

## Select

```razor
<IgbSelect @bind-Value="CountryCode" Label="Country" Placeholder="Choose a country">
    @foreach (var country in Countries)
    {
        <IgbSelectItem Value="@country.Code">@country.Name</IgbSelectItem>
    }
</IgbSelect>

@code {
    string? CountryCode { get; set; }
    private List<Country> Countries = SampleData.Countries;
    record Country(string Code, string Name);
}
```

Write item values as C# expressions, `Value="@country.Code"` or `Value="@("us")"`, which works in both packages. Use `Placeholder` for the empty state rather than an empty item. `IgbSelectHeader` and `IgbSelectGroup` add section headings and grouping.

In `IgniteUI.Blazor.Lite`, `IgbSelect<TValue>` is generic: it takes `string`, `char`, an enum, or a numeric type, each optionally nullable. Each item infers its own `TValue` from its `Value`, so item values must have the select's exact type: an `int?` select needs `int?` values, not `int`. A bare `Value="apple"` is a C# expression there, reads as the identifier `apple`, and does not compile. `Change` carries `IgbSelectItemComponentEventArgs<TValue>`, whose `Detail` is the selected `IgbSelectItem<TValue>`. In the full product 26.1.x and earlier `Value` is a `string`.

## Date and time

| Component | Value type | Use for |
|---|---|---|
| `IgbDatePicker` | `DateTime?` | Input + dropdown calendar |
| `IgbDateRangePicker` | `IgbDateRangeValue?` | Start/end range; `UseTwoInputs`, `UsePredefinedRanges` |
| `IgbCalendar` | `DateTime` | Always-visible calendar surface |
| `IgbDateTimeInput` | `DateTime?` | Masked date/time entry, no dropdown |

```razor
<IgbDatePicker @bind-Value="SelectedDate" Label="Start date" Min="@MinDate" Max="@MaxDate" />

<IgbCalendar @bind-Value="CalendarValue" Selection="CalendarSelection.Single"
             VisibleMonths="2" ShowWeekNumbers="true" WeekStart="WeekDays.Monday" />

<IgbDateTimeInput @bind-Value="SelectedDateTime" InputFormat="MM/dd/yyyy HH:mm" SpinLoop="true" />

@code {
    DateTime? SelectedDate { get; set; }
    DateTime? MinDate { get; set; } = DateTime.Today;
    DateTime? MaxDate { get; set; } = DateTime.Today.AddYears(1);
    DateTime CalendarValue { get; set; } = DateTime.Today;
    DateTime? SelectedDateTime { get; set; } = DateTime.Now;
}
```

In the full product 26.1.x and earlier `IgbCalendar.Value` is a non-nullable `DateTime` and the pickers are nullable. Multi and range calendar selection come from `Selection` (`CalendarSelection.Single | Multiple | Range`).

In `IgniteUI.Blazor.Lite`, `IgbDatePicker<TValue>`, `IgbDateRangePicker<TValue>`, `IgbCalendar<TValue>` and `IgbDateTimeInput<TValue>` take `DateTime`, `DateTime?`, or `string`, the Date Range Picker's `Value` being an `IgbDateRangeValue<TValue>`; `Min`, `Max` and `ActiveDate` take the same `TValue`, and the Calendar's `Values` is a `TValue[]`. Dates reported back are UTC (`Kind = Utc`), and `string` values come back in round-trip `"o"` form (e.g. `2026-01-02T03:04:05.0000000Z`). A cleared `DateTime?` or `string` is `null`; a cleared `DateTime` is `DateTime.MinValue`.

## Checkbox, Switch, Radio

`IgbCheckbox` and `IgbSwitch` share a base: `Checked` / `@bind-Checked`, `Value`, `LabelPosition`, `Disabled`, `Required`, `Invalid`, and a `Change` carrying `IgbCheckboxChangeEventArgs`. `IgbCheckbox` adds `Indeterminate`.

```razor
<IgbCheckbox @bind-Checked="IsSubscribed">Subscribe to newsletter</IgbCheckbox>
<IgbSwitch @bind-Checked="IsDarkMode">Dark Mode</IgbSwitch>

<IgbRadioGroup @bind-Value="Plan" Alignment="ContentOrientation.Vertical">
    <IgbRadio name="plan" Value="@("basic")">Basic</IgbRadio>
    <IgbRadio name="plan" Value="@("pro")">Pro</IgbRadio>
    <IgbRadio name="plan" Value="@("enterprise")">Enterprise</IgbRadio>
</IgbRadioGroup>
```

The selected option is the group's `Value`; radio values are written as for `IgbSelectItem`. The radios are only mutually exclusive when they share a `name`: give every radio in a group the same lowercase `name`, unique to that group, or an unbound group lets each radio stay checked. In the full product 26.1.x and earlier, do **not** set `Name` to group them — `Name` is the framework's element identity, not the HTML radio name.

In `IgniteUI.Blazor.Lite`, `IgbRadioGroup<TValue>` is generic: it takes `string`, `char`, `bool`, an enum, or a numeric type, each optionally nullable; each radio infers `TValue` from its own `Value`, which must have the group's type, and `Change` carries `IgbRadioChangeEventArgs<TValue>`. `Name` on `IgbRadioGroup` passes the name to each of its radios. An enum binds its members directly:

```razor
<IgbRadioGroup Name="tier" @bind-Value="Tier">
    <IgbRadio Value="PlanTier.Basic">Basic</IgbRadio>
    <IgbRadio Value="PlanTier.Pro">Pro</IgbRadio>
</IgbRadioGroup>
```

## Slider, Range Slider, Rating

```razor
<IgbSlider @bind-Value="Volume" @bind-Value:after="OnVolumeChanged" Min="0" Max="100" Step="5" />
<IgbRangeSlider @bind-Lower="From" @bind-Upper="To" Min="0" Max="100" />
<IgbRating @bind-Value="StarRating" Max="5" AllowReset="true" />

@code {
    double Volume { get; set; } = 40;
    double From { get; set; } = 20;
    double To { get; set; } = 70;
    double StarRating { get; set; } = 3;

    void OnVolumeChanged() => Console.WriteLine(Volume);
}
```

`Min`, `Max`, `Step`, `LowerBound`, `UpperBound`, `PrimaryTicks`, `SecondaryTicks`, `DiscreteTrack` and the label/tooltip options come from the shared slider base and apply to both sliders. `IgbRangeSlider` uses `Lower` / `Upper` instead of `Value`. In `IgniteUI.Blazor.Lite` it is generic over their type, inferred from `Lower` / `Upper` or `@bind-Lower` / `@bind-Upper`; set `TValue` when the slider has none of them or has a `Change` / `Input` handler. Its event args are `IgbRangeSliderValueEventArgs<TValue>`. In the full product 26.1.x and earlier it is not generic and has no `LowerChanged` / `UpperChanged`, so the thumbs do not bind; read them in `Change` / `Input` from `IgbRangeSliderValueEventArgs`. `@bind-Value:after` reacts to a new value without naming the event args: in the full product 26.1.x and earlier `IgbRating.Value` and `IgbSlider.Value` are `double` and their events carry `IgbNumberEventArgs`; in `IgniteUI.Blazor.Lite`, `IgbSlider<TValue>` and `IgbRating<TValue>` take `int`, `long`, `short`, `float`, `double`, or `decimal`, and the slider's `Input` / `Change` and the rating's `Change` / `Hover` carry `IgbNumberEventArgs<TValue>`.

## Color Picker

```razor
<IgbColorPicker @bind-Value="Background" Label="Background" />

<IgbColorPicker @bind-Value="Accent" Label="Accent"
                Mode="ColorPickerMode.Input" Format="ColorFormat.Rgb"
                ShowAlpha="true" Swatches="Palette" />

@code {
    string? Background { get; set; } = "#875fc4";
    string? Accent { get; set; }
    static readonly string[] Palette = ["#e91e63", "#3f51b5", "#009688"];
}
```

An HSV canvas with hue and alpha sliders, an editable color string, preset swatches, and the native EyeDropper where the browser has one. `Value` is a CSS color string (hex, `rgb(a)`, `hsl(a)`, or a named color); an empty or invalid string clears it. `Format` (`Hex | Rgb | Hsl`) changes only the notation, not the color, and `HideFormats` drops the format switcher. `Mode` is `Default` (trigger button) or `Input` (editable text field with a swatch prefix).

`Input` fires on every color change while `Change` fires on commit and drives `@bind-Value`; `Opening` / `Opened` / `Closing` / `Closed` track the picker surface. `Required`, `Disabled`, `Invalid` plus `CheckValidityAsync()` / `ReportValidityAsync()` / `SetCustomValidityAsync(message)` behave as on the other form controls.

In `IgniteUI.Blazor.Lite`, `IgbColorPicker<TValue>` takes `string` as well as `System.Drawing.Color`, either nullable, so a `Color?` property binds directly:

```razor
<IgbColorPicker @bind-Value="Highlight" Label="Highlight" />

@code {
    System.Drawing.Color? Highlight { get; set; }
}
```

A cleared `string` picker reports `""`; as a `Color`, `null` or `Color.Empty` clears it and a cleared picker reports the same, and in `Hsl` format the color is rounded to whole-number hue, saturation and lightness. `Input` and `Change` carry `IgbColorPickerValueEventArgs<TValue>`, whose `Detail` is the color as `TValue`.

## Binding and validation

```razor
<IgbInput @bind-Value="Model.Name" Label="Name" Required="true" Invalid="@(!IsNameValid)" />
<IgbCheckbox @bind-Checked="Model.Agreed">I agree to the terms</IgbCheckbox>
<IgbSelect @bind-Value="Model.Country" Label="Country">
    <IgbSelectItem Value="@("us")">United States</IgbSelectItem>
    <IgbSelectItem Value="@("uk")">United Kingdom</IgbSelectItem>
</IgbSelect>
```

- Drive every control through `@bind-Value` / `@bind-Checked`; the `Change` events are for reacting, not for reading state.
- Surface validation with the `Invalid` parameter and your own model validation. Do not assume a component participates in a plain HTML `<form>` — `IgbCombo` and `IgbRadio` do not.
