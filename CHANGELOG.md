# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## Unreleased

Updated to `igniteui-webcomponents` 7.5.0. Its [changelog](https://github.com/IgniteUI/igniteui-webcomponents/blob/master/CHANGELOG.md#750---2026-11-16) lists the behavior changes that reach Blazor apps through the web components, such as the native dialog `::backdrop`, the surface color roles of the themes, and Enter submitting a form through its first submit button.

### Added

- `IgbVirtualScroll<TItem>` - Renders large or unbounded lists efficiently by rendering only the items in the viewport plus a configurable `OverScan`. `Data` is an `IEnumerable<TItem>`, with `DataJson` for data that is already JSON, and `KeyFunctionScript` keys items for insert, prepend and sort. Supports vertical and horizontal `Orientation`, `EstimatedItemSize` with automatic item measurement, `ScrollToIndexAsync` with configurable alignment and behavior through `IgbScrollIntoViewOptions`, a `DataRequest` event for infinite scroll and remote data, and a `StateChange` event reporting the rendered window. Item content is rendered through a client-side template registered with `registerScript` from `api.js` and assigned via `ItemTemplateScript`. [#572](https://github.com/IgniteUI/igniteui-blazor/pull/572) (wraps `igc-virtual-scroll` from [IgniteUI/igniteui-webcomponents#2222](https://github.com/IgniteUI/igniteui-webcomponents/pull/2222))
- **Combo:** remote data (experimental: add `IGB0001` to `NoWarn` to use it). Set `FilteringOptions.Mode` to `ComboFilteringMode.Remote` and `ValueKey` (required), then handle `SearchInput` to set `Data` to the search results and `DataRequest` to append the requested items. `TotalItemCount` adds a placeholder for each item not loaded yet, and `Loading` shows a spinner in place of the toggle icon. `Value` can hold keys of items not loaded yet, which show no text until loaded. `SearchInput` does not report the `CaseSensitiveIcon` state yet.
- **Combo:** `ShowSelectAll` adds a "Select all" option in multiple selection, and `GroupSelection` makes each group header select or deselect the shown items of its group. `SelectAllItems` and `DeselectAllItems` do the same from code; pass `ignoreFilter: true` to act on all the data.
- **Combo:** `SelectionCommit="ComboSelectionCommit.Confirm"` holds the user's changes while the list is open. Each toggle emits `PendingChange`, and Enter or the Apply button applies them with one `Change` of `ComboChangeType.Commit`. For a custom footer, use `GetPendingValue`, `CommitSelection` and `CancelSelection`.
- **Combo:** `Closing` and `Closed` give the user action that closes the list in `Detail.Trigger`, such as `ComboCloseTrigger.Escape`, `OutsideClick` or `Apply`, or `null` for a trigger that this version does not know. To keep the list open, cancel the event in a `ClosingScript`.
- **Range Slider:** `LowerChanged` and `UpperChanged` raise the committed thumb values, so `@bind-Lower` and `@bind-Upper` keep the bound values in step with the thumbs.
- Form components notify an enclosing `EditForm` when a bound value changes, so `EditContext` tracks the field as modified and validates it, as with the built-in inputs. This applies to `@bind-Value` on Input, Mask Input, Textarea, Date Time Input, Date Picker, Date Range Picker, Select, Combo, Color Picker, Radio Group, Rating and Slider, and to `@bind-Checked` on Checkbox, Switch and Radio.
- **Chat:** file attachments. Users can attach files by picking or dropping them, and .NET reads each one from the attachment's `File`, an `IgbBrowserFile`. `IgbBrowserFile` implements `IBrowserFile`, so it is read with `OpenReadStream(maxAllowedSize)` as with `InputFile`: the contents stay in the browser until read and are streamed on demand, on Blazor Server over the circuit. The file's name, type and size come from the browser and are untrusted. `IgbChatOptions.AcceptedFiles` limits the file types, and the `AttachmentAdded` and `AttachmentRemoved` events report changes to the attachments of the message being composed. Keep `File` on the attachment when adding the message to `Messages`, so the chat shows it as it did in the input, an image as an image. The chat keeps the files until it is disposed.
- **Icon:** icons can be registered without an icon instance. `IIgniteUIBlazor` has `RegisterIconAsync`, `RegisterIconFromTextAsync` and `SetIconRefAsync` extension methods, and the JS API (`_content/IgniteUI.Blazor/api.js`) exports `registerIcon`, `registerIconFromText` and `setIconRef`, which return Promises and can run before any component renders. [#561](https://github.com/IgniteUI/igniteui-blazor/issues/561)
- **Theming:** the theme can be configured page-wide. `IIgniteUIBlazor` has a `ConfigureThemeAsync(Theme, ThemeVariant)` extension method, and the JS API (`_content/IgniteUI.Blazor/api.js`) exports `configureTheme`. Paired with a stylesheet swap, it switches the theme at runtime, structural styles included. [#562](https://github.com/IgniteUI/igniteui-blazor/issues/562)

### Fixed

- **Chat:** sending a message clears the input, which kept the text it sent. As in the web component, a message that a `MessageCreatedScript` rejects by canceling the event stays in the input.
- **Chat:** `MessageCreated` and `GetCurrentDraftMessage` return the attachments of the message instead of none.
- **Combo:** selected items of a replaced `Data` still resolve in `Change` and `GetSelection` instead of `null`. Outside remote mode, this needs `@bind-Value` or a `Change` handler.
- Changes to an `ObservableCollection` bound as `Data` now re-render the combo and the other components that render their data themselves, not only reach their data array.
- A component nested in another one of the same kind, such as a splitter in a splitter or an accordion in an accordion, no longer raises its events on the outer one too. In plain web components the outer one's handler would check `event.target`, but a Blazor handler can't, and the inner and outer events reach it alike, so Blazor apps had no way to tell them apart. Events that a container raises for its children, such as an accordion's `Opening` for its expansion panels, still reach it. Client-side `*Script` handlers still get every event that bubbles up, as in web components; check `event.target` to tell them apart. [#443](https://github.com/IgniteUI/igniteui-blazor/issues/443)

  Known limitation: an event that a nested component of another kind raises still reaches a container's handler of the same name. For example, the `Change` of an `IgbInput` placed in an `IgbTabs` also raises the `Change` of the tabs.

### Changed

- **Chat:** no longer in preview.
- **Chat:** input attachments are enabled by default, as in the web component, so the chat shows the attach button. `IgbChatOptions.DisableInputAttachments` is no longer forced to `true`; set it to hide the button.
- **Combo:** `Closing` and `Closed` take `IgbComboClosingEventArgs`, not `IgbVoidEventArgs`. It derives from `IgbVoidEventArgs`, so handler methods and untyped lambdas still bind; a lambda that declares its parameter as `IgbVoidEventArgs` must declare `IgbComboClosingEventArgs` instead.
- **Combo:** a new `Data` keeps the selection, and a selected value that the data does not hold stays selected until it is deselected. To clear the selection with the data, as in cascading combos, set `Value` to an empty array.
- **Combo:** the events of its inner inputs and list no longer leave the combo. Handle `SearchInput` for the search text.
- **Range Slider:** with a `Change` handler, `Lower` and `Upper` follow the thumbs that the user moves.
- **Combo:** `GroupHeaderTemplate` takes `Key` from the group value that the web component now passes. Items without a value in the `GroupKey` field fall under `Other`.
- On .NET 10, the package requires `Microsoft.AspNetCore.Components.Web` 10.0.16 or later, the first version with the fix for [CVE-2026-136568](https://github.com/advisories/GHSA-rqwp-67g9-2w53). [#612](https://github.com/IgniteUI/igniteui-blazor/pull/612)

### Fixed

- **Date Range Picker:** `Select` and `SelectAsync` now apply the range they are given, instead of clearing the picker's value. [#174](https://github.com/IgniteUI/igniteui-blazor/issues/174)

### Deprecated

- **Range Slider:** the non-generic `IgbRangeSliderValueEventArgs` and `IgbRangeSliderValue`; use `IgbRangeSliderValueEventArgs<TValue>`. A `Change` or `Input` handler that takes `IgbRangeSliderValueEventArgs` still binds, with an obsolete warning, and reads the thumbs as `double`.
- **Icon, Icon Button:** the `RegisterIcon`, `RegisterIconFromText` and `SetIconRef` instance methods, async and sync. Use the `IIgniteUIBlazor` extension methods of the same names. [#561](https://github.com/IgniteUI/igniteui-blazor/issues/561)

### Breaking Changes

- The library targets `net10.0` and `net11.0`. It no longer targets `net8.0` and `net9.0`, which reach the end of support with the release of .NET 11. Apps on .NET 8 or 9 stay on 1.0.x; to update, retarget the app to .NET 10 or later.
- Apps on .NET 11 WebAssembly need a browser that supports WebAssembly exception handling (`exnref`); see the [Blazor supported platforms](https://learn.microsoft.com/aspnet/core/blazor/supported-platforms). The .NET 11 runtime does not start in older browsers. This is a requirement of .NET 11, not of the library.
- **Range Slider:** generic over `TValue`, the type of `Lower` and `Upper`: `int`, `long`, `short`, `float`, `double`, `decimal` or the nullable form of one. It is inferred from `Lower`, `Upper` or their bindings; set `TValue` when the slider has none of them or has a `Change` or `Input` handler. The events take `IgbRangeSliderValueEventArgs<TValue>`; a lambda that declares its parameter type must declare the generic one. An unset `Upper` follows `UpperBound`, or `Max` without a bound, so the default range covers the full scale; it was `0`. With a nullable `TValue`, an unset thumb reads `null`.

## 1.0.1 - 2026-10-29

### Fixed

- **Combo:** `ItemTemplate` and `GroupHeaderTemplate` now work as Razor templates, not only through their `*Script` variants. [#361](https://github.com/IgniteUI/igniteui-blazor/issues/361)
- **Chat:** the Razor templates in `Options.Renderers` now work. [#398](https://github.com/IgniteUI/igniteui-blazor/pull/398)

### Changed

- The remaining library-internal globals on `window` have been removed. They were never a supported API. [#255](https://github.com/IgniteUI/igniteui-blazor/issues/255)

## 1.0.0 - 2026-10-12

📢 The first stable release: from here on, a breaking change to the public API comes with a major version.

## 0.6.0 - 2026-10-12

### Fixed

- **Radio Group:** with no radio checked, `GetCurrentValue` and `GetCurrentValueAsync` return `default`, such as `null` for an `int?` group, instead of throwing for a non-string `TValue`.
- **Button, Icon Button:** an unset `Target` reports `_self`, where the link opens, instead of `_blank`.
- **Input:** unset `Min`, `MinLength`, `MaxLength` and `Step` report `null`, no constraint, instead of `0`.
- **Chat:** unset `IgbChatOptions` report the defaults the chat uses: `CurrentUserId` `"user"`, `SuggestionsPosition` `BelowMessages` and `StopTypingDelay` `3000`.

### Breaking Changes

- **Calendar, Date Picker, Date Range Picker:** `WeekStart` is now `WeekDays?` and defaults to `null`, which follows the locale: `Locale` if set, otherwise the client locale. It no longer reports `Sunday` for a calendar that follows the locale, and setting it back to `null` returns to the locale's day.
- **Slider, Range Slider:** in `IgbNumberFormatOptions`, `UseGrouping` is now a `NumberFormatGrouping` (`Auto`, `Always`, `Min2`, `Never`) and defaults to `Auto` instead of `false`, and the digit options are now nullable and default to `null` instead of `0`, which leaves them to the style and locale.
- **QR Code:** `ErrorLevel` is now `QrErrorCorrectionLevel?` and defaults to `null`, which leaves the level to the web component's default.
- **Slider, Range Slider:** `LowerBound` and `UpperBound` are now `double?` and default to `null`, which bounds the value by `Min` and `Max`. `UpperBound` no longer reports `0` for a slider bounded by `Max`.
- **Textarea:** `MaxLength` and `MinLength` are now `double?` and default to `null`, no limit. They no longer report `0`, which is a limit of its own.
- **Carousel:** `Interval` is now `double?` and defaults to `null`, which does not play automatically, instead of `0`.
- **Chip:** `Variant` is now `StyleVariant?` and defaults to `null`, the chip with no color variant. It no longer reports `Primary` for that chip, and setting it back to `null` removes the variant.

## 0.5.0 - 2026-10-11

### Added

- `*Script` parameters for client templates and events now also support resolving late once `registerScript` is called even after the client component is created.
- **Color Picker:** `Value` binds a `System.Drawing.Color` or `Color?` as well as a CSS color `string`.
- **Radio, Radio Group, Select:** `TValue` can be an enum, and options name its members directly: `<IgbRadio Value="Plan.Pro">`.

### Fixed

- **Color Picker, Combo, Date Picker, Date Range Picker, Date Time Input, Mask Input:** the component no longer takes the internal id `mainControl` as its form-field name, so these fields no longer submit under that name or collide with each other in the same form.
- **Calendar, Chat, Color Picker, Combo, Date Picker, Date Range Picker, Date Time Input, Mask Input:** a `style` attribute no longer overrides the component's own layout ([#477](https://github.com/IgniteUI/igniteui-blazor/issues/477)), an `id` attribute is no longer duplicated on an extra element, an attribute removed from the markup no longer stays with `"null"` value, and the Chat no longer collapses to no width outside a layout that stretches it.
- **Combo:** with a numeric `ValueKey`, such as an `int` key, `Change`, `ValueChanged` and `@bind-Value` now fire on a selection change, instead of the event being dropped. [#364](https://github.com/IgniteUI/igniteui-blazor/issues/364)

### Deprecated

- **Combo:** the non-generic `IgbComboChangeEventArgs` and `IgbComboChangeEventArgsDetail`; use `IgbComboChangeEventArgs<TValue, TItem>`. A `Change` handler that takes `IgbComboChangeEventArgs` still binds, with an obsolete warning, and reads `Detail.NewValue` and `Detail.Items` as `object?[]`. `Detail` is read-only.

### Breaking Changes

- **Client scripts:** the deprecated `window.igRegisterScript`, `window.igRemoveScript`, and `window.igTemplating.html` globals have been removed from `IgniteUI.Blazor.Lite`, along with its legacy `app.bundle.js` queue shim. Remove any `<script src="_content/IgniteUI.Blazor/app.bundle.js">` tag from Lite apps, since it now returns 404. Import `registerScript`, `removeScript`, and `html` from `./_content/IgniteUI.Blazor/api.js` instead. `registerScript` defaults `shouldCall` to `false`; pass `true` only for parameters whose registered function produces a value, such as `DataScript`.
- **Calendar, Color Picker, Date Picker, Date Range Picker, Date Time Input, Radio, Radio Group, Rating, Select, Slider:** generic over `TValue`, the type of `Value`, or of each date in a Date Range Picker range; each component's API docs list the supported types.

  Razor infers `TValue` from `Value` or `@bind-Value` but not through a method group, so a usage with nothing to infer it from (no value, or an `@ref` field) or a value event handled by a method, such as `Change="OnChange"`, needs `TValue="..."`. Code that names these types, or `IgbSelectGroup`, needs the type argument too, such as `IgbSelect<string>`.

  Event args that carry the value are generic too, such as `IgbComponentDateValueChangedEventArgs<TValue>` and `IgbRadioChangeEventArgs<TValue>`, and the Color Picker's `Change` and `Input` now pass `IgbColorPickerValueEventArgs<TValue>` instead of `IgbComponentValueChangedEventArgs`.

  `IgbDateRangeValue` and `IgbCustomDateRange` take the picker's `TValue`, so a range built in code is written `new IgbDateRangeValue<DateTime> { Start = start, End = end }`. A cleared Date Picker or Date Time Input bound to `DateTime?` reports `null` instead of `DateTime.MinValue`.
- **Combo:** `IgbCombo<T>` is now `IgbCombo<TValue, TItem>` ([#511](https://github.com/IgniteUI/igniteui-blazor/issues/511)). `TValue` is the value type, as `T` was: the `ValueKey` property's type, or the item type without a `ValueKey`. `TItem` is the data item type, so `Data` is an `IEnumerable<TItem>`.

  Razor infers both from `@bind-Value` and `Data`, but not through a `Change` handler, so a combo that handles `Change`, or has nothing to infer them from, needs `TValue="..." TItem="..."`. Code that names the type needs both arguments too, such as `IgbCombo<int, City>`. `Change` passes `IgbComboChangeEventArgs<TValue, TItem>`, whose `Detail.NewValue` is a `TValue[]` and `Detail.Items` a `TItem[]`.

  `LocalJson` and `RemoteJson` are set through the new `DataJson` parameter instead of `Data`. `Select`, `Deselect` and their async forms take a `TValue[]`. `ItemTemplate` is a `RenderFragment<TItem>`, and `GroupHeaderTemplate` a `RenderFragment<IgbComboGroupHeaderContext>`, whose `Key` is the group's value.
- **Radio, Select Item:** `Value` is a `TValue`, so Razor reads it as C# rather than text, and each option's value must match the type of its Radio Group or Select. Enum, number and loop values need no conversion, such as `Value="Plan.Pro"`, `Value="1"`, or `@foreach (var plan in plans) { <IgbRadio Value="plan">@plan</IgbRadio> }`, where a non-string value previously needed `.ToString()`. A string literal no longer compiles as text and is written as `Value="@("basic")"`.
- **`Width` and `Height` removed:** size a component with CSS, like any other element. Usually the layout decides it: a flex or grid container sizes and aligns the components in it. For an explicit size, give the component a `class` and target it from your stylesheet, or from the [isolated CSS](https://learn.microsoft.com/aspnet/core/blazor/components/css-isolation) of the component that renders it, through `::deep`.
- **Calendar, Chat, Color Picker, Combo, Date Picker, Date Range Picker, Date Time Input, Mask Input:** render their element directly, like every other component, instead of inside an `inline-block` wrapper `div`. In normal flow all but the Color Picker now fill their row, and sizing the Date Picker with `width` also needs a `display`, as its element is inline. CSS that reached the element through the wrapper, such as `.my-picker igc-date-picker`, now targets it directly: `igc-date-picker.my-picker`.
- **Slider, Range Slider:** `ValueFormatOptions` takes the new `IgbNumberFormatOptions` instead of `IgbNumberFormatSpecifier`, carrying the same [`Intl.NumberFormatOptions`](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Intl/NumberFormat/NumberFormat#options) properties the web component takes. `IgbFormatSpecifier`, `IgbNumberFormatSpecifier` and their modules are removed from `IgniteUI.Blazor.Lite`.
- **Calendar, Date Picker, Date Range Picker, Date Time Input:** the `RoundTripDateConversion` parameter and its enum are removed from the shared base. Dates coming back from the web component now always arrive as the UTC instant, with `Kind = Utc`, instead of being converted to the process's local time. On Blazor Server with a UTC server values remain. On WebAssembly call `.ToLocalTime()` on the value to get the previous reading.
- **Infrastructure:** the `EventBehavior` component parameter was removed and `ControlEventBehavior` was made internal, so code that sets the parameter or references the enum no longer compiles. The public renderer `Type` property was replaced with the internal `RendererType`, so code that reads or overrides `Type` no longer compiles. These changes do not alter default event dispatch, renderer keys or the wire format. `Name` is no longer public on non-component types other than `IgbIconMeta` and `IgbChatMessageAttachment`, so code using those properties must be updated. Form components now expose `Name` as a parameter; markup is unchanged.

## 0.4.0 - 2026-09-30

This release updates Ignite UI for Blazor to the latest [igniteui-webcomponents@7.4.1 release](https://github.com/IgniteUI/igniteui-webcomponents/releases/tag/7.4.1) with highlights noted below:

### Added

#### New Components

- `IgbBreadcrumbs` and `IgbBreadcrumb` - A navigation trail. `IgbBreadcrumbs` has the `list` role and `Separator` sets the icon between the items (`tree_expand` when not set); put it in a `<nav aria-label="...">` element, as the ARIA breadcrumb pattern requires. Each `IgbBreadcrumb` takes its content, usually an anchor, in the default slot, with `prefix` / `suffix` slots around it and a `separator` slot that replaces the icon of that item. `Current` sets `aria-current="page"`, and `Disabled` sets `aria-disabled` and removes the slotted content from the tab sequence. [#1881](https://github.com/IgniteUI/igniteui-webcomponents/pull/1881)

#### Combo, Color Picker, Date Picker, Date Range Picker, Tooltip
- New `ScrollStrategy` property, already available on Dropdown and Select. It sets what the popup does when a container scrolls: `PopoverScrollStrategy.Hide` (default) hides it while its anchor is fully out of view, `Scroll` keeps it visible and anchored, `Close` closes the component, including a `Sticky` tooltip. The date pickers ignore it in `Dialog` mode. [#2355](https://github.com/IgniteUI/igniteui-webcomponents/pull/2355)

#### Button Group
- The single selection modes now use the radio group keyboard pattern: the group is one tab stop, and the arrow keys move the focus and the selection together, skipping disabled buttons and wrapping at both ends. `Alignment` selects the keys - ArrowLeft / ArrowRight following the text direction, or ArrowUp / ArrowDown - and sets the `aria-orientation` of the group. `Multiple` mode is unchanged. [#2385](https://github.com/IgniteUI/igniteui-webcomponents/pull/2385)

### Changed

- **Combo, Color Picker, Date Picker, Date Range Picker, Dropdown, Select, Tooltip:** the popup now hides while its anchor is fully scrolled out of view, as `ScrollStrategy` defaults to `Hide`. Before, it stayed visible. Set `ScrollStrategy="PopoverScrollStrategy.Scroll"` to keep the previous behavior. [#2355](https://github.com/IgniteUI/igniteui-webcomponents/pull/2355)
- **Dropdown, Select, Tooltip:** the popup no longer moves along the viewport edge to stay in view; it only flips to the opposite side.
- **Popups:** positioned with native CSS anchor positioning in browsers that support it (Chrome/Edge 133+, Firefox 147+, Safari 26+). Other browsers use `@floating-ui/dom` as before, now loaded only when needed.
- **Button Group:** the `radiogroup` / `group` role and the disabled state are now on the `igc-button-group` element itself, so an `aria-label` or `aria-labelledby` set on `IgbButtonGroup` names the group.

### Fixed

For the complete list of fixes arriving with the updated web components, see the [7.4.0](https://github.com/IgniteUI/igniteui-webcomponents/releases/tag/7.4.0) and [7.4.1](https://github.com/IgniteUI/igniteui-webcomponents/releases/tag/7.4.1) release notes - highlights include a `<label>` bound through `for` or wrapping the component now naming Checkbox, Switch, Radio, Rating and Slider (a click on it toggles or focuses the control), an `aria-label` / `aria-labelledby` set on a form component now naming its native editor, the Combo `Label` no longer replaced by its selection status text as the accessible name, a Combo or Select that opened and immediately closed again on a click of its label, a single `click` event (none when disabled) from a click on the label of Input, Date Time Input, Date Range Picker, File Input, Mask Input and Textarea, a Date Picker `Label` set after the first render reaching the native input in dropdown mode, and the documented `container` (Date Picker) and `ranges` (Date Range Picker) CSS parts now being exported.

### Breaking Changes

- **`PopoverScrollStrategy`:** `Block` is replaced by `Hide`. The web component no longer supports blocking the scroll while a popup is open; replace `PopoverScrollStrategy.Block` with `Hide`, `Scroll` or `Close`.

## 0.3.0 - 2026-09-21

### Changed

- **Infrastructure:** API that was unintentionally public is now internal: the members of `IIgniteUIBlazor`, the runtime and JavaScript callback classes, the serialization, rendering and data-source plumbing of the component base classes, and the data-source adapters and helpers around them. Injecting `IIgniteUIBlazor` and passing it to a module's `Register`, the settings passed to `AddIgniteUIBlazor`, and every component parameter and method are unchanged. The manual data change notifications (`NotifyInsertItem` and the other `Notify*Item` methods, `SuspendNotifications`, `ResumeNotifications`) moved from the base class to `IgbCombo<T>`, the one component with a bound collection, as the `IDataSourceNotifications` interface.

### Fixed

- Removed `[Parameter]` from non-component option/context types (`ChatOptions`, `FocusOptions`, `RegisterIconOptions`, `CalendarResourceStrings`, and others), which caused spurious `BL0005` warnings when assigned outside markup. [#436](https://github.com/IgniteUI/igniteui-blazor/pull/436)
- **Packaging:** the NuGet package now correctly includes `THIRD-PARTY-LICENSES.md`. [#450](https://github.com/IgniteUI/igniteui-blazor/pull/450)
- Tightened concurrency handling of async component method calls (`ShowAsync`, `ToggleAsync`, etc) that could have potentially caused errors or hang under certain conditions. Disposing a component while a call was still in flight is also race-free now. [#394](https://github.com/IgniteUI/igniteui-blazor/pull/394)

## 0.2.0 - 2026-09-17

This release updates Ignite UI for Blazor to the latest [igniteui-webcomponents@7.3.2 release](https://github.com/IgniteUI/igniteui-webcomponents/releases/tag/7.3.2) with highlights noted below:

### Added

#### New Components

- `IgbColorPicker` - A color input component. Users pick a color with the HSV saturation/value canvas, the hue slider and the optional alpha slider, or type a color string (hex, rgb(a), hsl(a) or a named CSS color). Supports two-way binding via `@bind-Value`, pre-defined `Swatches`, a trigger-button or editable-input anchor (`Mode`), and the native EyeDropper API where the browser provides one.
- `IgbQrCode` - Renders a scannable QR code as an SVG from the `Value` property. Supports an explicit `Version` (1-40) and `ErrorLevel`, `Size` and `Margin` (quiet zone), `DotStyle`/`SquareStyle` shapes, an optional centered logo (`LogoSrc`, `LogoSize`, `LogoMargin`), and theming via CSS custom properties. [#2308](https://github.com/IgniteUI/igniteui-webcomponents/pull/2308)

#### QR Code
- New `ToImage` / `ToImageAsync` methods. They export the code as an image file in `Svg`, `Png`, `Jpeg` or `Webp` format via `IgbQrCodeExportOptions`. The `Scale` option multiplies the component `Size` - a 256px code with a scale of 2 exports as a 512x512 image - and the file is delivered to the user through the browser download dialog. [#2367](https://github.com/IgniteUI/igniteui-webcomponents/pull/2367)

#### Chip
- New `Outlined` property. When set, the chip shows an outlined style. [#2307](https://github.com/IgniteUI/igniteui-webcomponents/pull/2307)

#### Splitter
- New `StartCollapsed` and `EndCollapsed` properties. Use them to read and to set the collapsed state of each pane.
- New `LayoutChanged` event. Emitted after a user-driven resize or expansion change, with a full snapshot of the current layout (`StartSize`, `EndSize`, `StartCollapsed`, `EndCollapsed`).

#### Tabs
- New `GetSelectedTab` / `GetSelectedTabAsync` methods. They return the selected `IgbTab`, or `null` when no tab is selected.
- `Select()` now also matches the `Label` of a tab, in addition to its IDREF.

#### Icon
- `RegisterIcon` and `RegisterIconFromText` now accept an `IgbRegisterIconOptions` argument, in addition to the plain collection string. `StripMeta = true` removes the `<title>` and `<desc>` elements from the stored SVG, preventing the native browser tooltip on hover; the title text stays available as the `aria-label` of the host icon element. [#1822](https://github.com/IgniteUI/igniteui-webcomponents/issues/1822)

#### Mask Input, Date Time Input, Date Range Picker
- The masked editors now support the standard undo and redo shortcuts: `Ctrl + Z` / `Cmd + Z` to undo, and `Ctrl + Y`, `Ctrl + Shift + Z` / `Cmd + Shift + Z` to redo.

#### Packaging and release
- Public ES module at `_content/IgniteUI.Blazor/api.js` (typings at `api.d.ts`): `registerScript(name, fn, shouldCall = false)` / `removeScript(name)` for `*Script` component parameters, and `html` — the lit-html template tag for client templates, the same instance the components render with. Importing these functions is now the preferred way to register `*Script` parameters:

  ```js
  import { registerScript, html } from './_content/IgniteUI.Blazor/api.js';

  registerScript('CityItem', ({ item }) => html`<b>${item.Name}</b>`);
  ```
- Every release now publishes an SPDX 2.2 SBOM, an SPDX 3.0 SBOM, and a CycloneDX SBOM covering the NuGet and npm dependencies the package actually ships, plus three Sigstore attestations — build provenance, the SPDX SBOM, and the CycloneDX SBOM — each bound to the SHA-256 digest of the signed package. All of it is attached to the GitHub release next to the package and its checksum. Verify with `gh attestation verify <package>.nupkg -R IgniteUI/igniteui-blazor`.
- Every release additionally scans the NuGet and npm dependencies it actually ships and attaches the report to the GitHub release.
- XML documentation was expanded across public component APIs and existing enums for improved discoverability in IDEs and generated API documentation.

### Changed

- **Chip:** the `Remove` event now carries `IgbVoidEventArgs` instead of `IgbComponentBoolValueChangedEventArgs`, matching the corrected `igcRemove: CustomEvent<void>` typing of the web component - the event never carried a boolean detail. Update `Remove` handler signatures accordingly.
- **Date Time Input, Date Picker, Date Range Picker:** the components no longer change `Value` while the user types. `Value` now holds only a committed value and changes together with the `Change` event, which the components still emit on blur. The value being typed is available in the detail of the `Input` event. Thus the components can be used in templates that bind `Value` externally, such as grid edit templates. [#1346](https://github.com/IgniteUI/igniteui-webcomponents/issues/1346)
- **Calendar, Date Picker, Date Range Picker:** when `WeekStart` is not set, the week starts on the first day of the week of the `Locale`, as reported by the browser's `Intl.Locale` week info - for example `bg` starts on Monday while `en` stays on Sunday. An explicit `WeekStart` has priority, and browsers without week-info support keep the Sunday default. The header date and the month/year navigation also follow the field order of the locale. [#1020](https://github.com/IgniteUI/igniteui-webcomponents/issues/1020) [#1712](https://github.com/IgniteUI/igniteui-webcomponents/issues/1712)
- **Dropdown:** the component no longer emits `Change` when the item that is already selected is selected again. The list still closes, as before.
- **Button Group:** a disabled group no longer sets `Disabled` on its buttons - the buttons inherit the state. A button that is disabled on its own stays disabled when the group is enabled again.
- **Tooltip:** a tooltip that closes from a hide trigger now waits exactly `HideDelay` (an undocumented extra 180 ms stage was removed); in sticky mode the default close button hides the tooltip immediately; and `focusin` / `focusout` are now part of the default show/hide triggers, so a tooltip opens when its anchor gets keyboard focus.
- **Tabs:** the scroll buttons now scroll to the nearest tab that is not fully visible, instead of a fixed step of 180px.
- **Binary compatibility:** shipped assemblies are now strong-name signed. This changes the assembly identity, so `PublicKeyToken` moves from null to `7dd5c3163f2cd0cb`. Normal NuGet consumers that rebuild should require no source changes, but precompiled dependents, binding redirects, and explicit fully-qualified assembly references may need updating.
- The client build now emits native ES modules; the package's JS initializer loads the whole script graph during Blazor startup, so no `<script src="_content/IgniteUI.Blazor/app.bundle.js">` tag is needed on any hosting model (Blazor Server, standalone WASM, Blazor Web App, BlazorWebView). Existing tags keep working — including wrapped in `@Assets[...]`. When removing the tag, use the preferred `api.js` module above to register `*Script` parameters; the deprecated globals are not available until the library loads unless the tag is present to queue earlier calls.
- A component whose `*Script` parameter names a function that is not registered now logs a console warning naming it (previously the parameter was silently dropped).
- Hosting the library's assets elsewhere (CDN/self-host) is done with a standard [import map](https://learn.microsoft.com/en-us/aspnet/core/blazor/fundamentals/static-files?view=aspnetcore-10.0#importmap-component) prefix entry — e.g. `{"imports": {"./_content/IgniteUI.Blazor/": "https://cdn.example.com/ig/"}}` relocates the entire module graph, initializer included.
- Authenticode signatures are now validated against a repository-pinned certificate fingerprint allowlist (`eng/IG.authenticode-certificates.sha256`) rather than only checking that a signature is valid.
- Nullable reference type analysis is enabled for the public API, making nullability contracts explicit for consumers.
- `IgniteUI.Blazor.Lite` is now trim-compatible, including the required serializer and reflection annotations.

### Deprecated

- The `window.igRegisterScript`, `window.igRemoveScript`, and `window.igTemplating.html` globals — use the `api.js` module exports instead. The globals keep working with the same signatures and log a one-time console notice; they exist once `api.js` has loaded, so a classic script calling them while the page parses still needs the `app.bundle.js` tag, which queues those calls. Note the defaults differ: `igRegisterScript` still defaults `shouldCall` to `true` (call the function and use its result), `registerScript` defaults to `false` (the function is the script) so passing one explicitly in most cases is no longer needed.

### Fixed

- The `FocusComponent` / `FocusComponentAsync` and `BlurComponent` / `BlurComponentAsync` methods now work on all components that expose them - Button, Icon Button, Toggle Button, Checkbox, Switch, Radio, Input, Mask Input, Date Time Input, Select and Combo. Two client-side defects were fixed: the `IgbFocusOptions` argument was not registered for by-value marshalling, and methods a component inherits from `HTMLElement` without overriding them - the focus and blur of the buttons, which rely on `delegatesFocus` - were not recognized as invokable. [#297](https://github.com/IgniteUI/igniteui-blazor/issues/297)

For the complete list of fixes arriving with the updated web components, see the [7.3.0](https://github.com/IgniteUI/igniteui-webcomponents/releases/tag/7.3.0), [7.3.1](https://github.com/IgniteUI/igniteui-webcomponents/releases/tag/7.3.1) and [7.3.2](https://github.com/IgniteUI/igniteui-webcomponents/releases/tag/7.3.2) release notes - highlights include per-element selection tracking in Button Group, correct `WeekStart` on the Calendar's initial render, form-associated components keeping their validation messages after a failed form submission (including hosts that start invalid), Highlight painting matches in recent Firefox versions, Select keyboard-navigation and type-ahead fixes, significantly faster large Tree operations, Tooltip show/hide race fixes, Chip accessibility reworks, and touch input on the Color Picker canvas.
- Loading no longer breaks under .NET 9+ static asset fingerprinting — a script tag wrapped in `@Assets[...]` previously left the app blank with no error. [#233](https://github.com/IgniteUI/igniteui-blazor/issues/233)
- The package's `.nuspec` now carries the repository URL alongside the commit, and both are asserted against the released tag before the package is signed. `0.1.1` shipped a `<repository>` element with a commit but no URL, which left consumers unable to reach the source for the version they restored.
- `<Authors>` is now set explicitly, so the package no longer reports its own package id as its author.
- Async `EventCallback` faults from component event dispatch and generated two-way bindings are now observed instead of being dropped.
- Nested public fields in unmarshalled data are now transferred correctly as data columns.
- Combo change event values now decode to the correct `ChangeType`.

### Breaking Changes

#### Public API nullability

> [!NOTE]
> As part of this release the public API was annotated for nullable reference types. Beyond the members listed below, reference-type parameters, properties, and return values now declare whether they accept or produce `null`. Consumers building with nullable reference types enabled may see new nullable warnings — or errors, if warnings are treated as errors — and may need to update their code accordingly.

The following public members changed from nullable to non-nullable. Value-type changes (`double?` → `double`) are binary-breaking.

| Type | Member | Before | After |
|------|--------|--------|-------|
| `IgbTile` | `ColStart` | `double?` | `double` |
| `IgbTile` | `RowStart` | `double?` | `double` |
| `IgbCalendar` | `SpecialDates` | `IgbDateRangeDescriptor[]?` | `IgbDateRangeDescriptor[]` |
| `IgbCalendar` | `DisabledDates` | `IgbDateRangeDescriptor[]?` | `IgbDateRangeDescriptor[]` |

## 0.1.0 - 2026-07-14

This release updates the Ignite UI for Blazor to the latest [igniteui-webcomponents@7.2.4 release](https://github.com/IgniteUI/igniteui-webcomponents/releases/tag/7.2.4) and matching related changes from `IgniteUI.Blazor` [25.2.77 (March 2026)](https://www.infragistics.com/products/ignite-ui-blazor/blazor/components/general-changelog-dv-blazor#25277-march-2026), [25.2.102 (May 2026)](https://www.infragistics.com/products/ignite-ui-blazor/blazor/components/general-changelog-dv-blazor#252102-may-2026) and [26.1.51 (June 2026)](https://www.infragistics.com/products/ignite-ui-blazor/blazor/components/general-changelog-dv-blazor#26151-june-2026) with highlights noted below:

### Added

#### New Components
<!-- From 26.1.51 (June 2026) -->
- [IgbChat](https://www.infragistics.com/products/ignite-ui-blazor/blazor/components/interactivity/chat) (preview) - A Chat UI component for displaying messages and input interaction. This component is in preview and under active development. Some features are not yet implemented, and APIs may evolve in upcoming releases.
- [IgbSplitter](https://www.infragistics.com/products/ignite-ui-blazor/blazor/components/layouts/splitter) - The Splitter component provides a resizable split-pane layout that divides the view into two panels — *start* and *end* — separated by a draggable bar.
- [IgbHighlight](https://www.infragistics.com/products/ignite-ui-blazor/blazor/components/inputs/highlight) - The Highlight component provides efficient searching and highlighting of text projected into it via its default slot.
<!-- From 25.2.77 (March 2026) -->
- `IgbThemeProvider` - allows scoping themes to specific page sections using Lit's context API, enabling multiple themes on a single page. Works in both Shadow and Light DOM.

#### Badge
 - New dot type, improved outline implementation following WCAG AA accessibility standards and theme based sizing. [#1889](https://github.com/IgniteUI/igniteui-webcomponents/pull/1889)
#### Checkbox
  - New --tick-width CSS property. [#1897](https://github.com/IgniteUI/igniteui-webcomponents/pull/1897)
#### Combo
  - New disableClear property which disables the clear button of the combo component. [#1896](https://github.com/IgniteUI/igniteui-webcomponents/pull/1896)
#### Mask input
  - Transform unicode digit code points to ASCII numbers for numeric patterns. [#1907](https://github.com/IgniteUI/igniteui-webcomponents/pull/1907)

<!-- From 26.1.51 (June 2026) -->
#### AI Skills
- Ignite UI for Blazor now provides 4 skills for improving AI assistants coding results. Please, find more information in the [AI Skills documentation](./ai/skills.md).


### Fixed

<!-- From 25.2.77 (March 2026) -->
| Bug Number | Control | Description |
|------------|---------|-------------|
| [#2079](https://github.com/IgniteUI/igniteui-webcomponents/pull/2079) | Calendar | `aria-hidden` state for weeks outside of the current month |
| [#2078](https://github.com/IgniteUI/igniteui-webcomponents/pull/2078) | Date Picker | CSS border for slotted actions in dialog mode |
| [#2068](https://github.com/IgniteUI/igniteui-webcomponents/pull/2068) | Input | Placeholder color on focus |
| [#2073](https://github.com/IgniteUI/igniteui-webcomponents/pull/2073) | Input | CSS border when suffix slot content is present |
| [#2069](https://github.com/IgniteUI/igniteui-webcomponents/pull/2069) | Textarea | Align bottom padding to the design system |
| [#2063](https://github.com/IgniteUI/igniteui-webcomponents/pull/2063) | Validation | Slotted validation text follows the current theme |
| [#2059](https://github.com/IgniteUI/igniteui-webcomponents/pull/2059) | Tile Manager | Header is hidden only when there is no content and maximize/fullscreen are disabled |
| [#2061](https://github.com/IgniteUI/igniteui-webcomponents/pull/2061) | Theming | Resolve initial theme based on document computed styles rather than stylesheets |
| [#2030](https://github.com/IgniteUI/igniteui-webcomponents/pull/2030) | Calendar | Focus styles for month/year views |
| [#1965](https://github.com/IgniteUI/igniteui-webcomponents/pull/1965) | Combo | Notch border styles |
| [#1964](https://github.com/IgniteUI/igniteui-webcomponents/pull/1964) | Checkbox & Switch | Internal ripple opacity when hovering over slotted content in the `helper-text` slot |
| [#1947](https://github.com/IgniteUI/igniteui-webcomponents/pull/1947) | Dialog | Underlying dialog element now has `display: contents` and won't participate in DOM layout |
| [#1986](https://github.com/IgniteUI/igniteui-webcomponents/pull/1986) | Dialog | `keepOpenOnEscape` not preventing the dialog from closing when Escape is pressed |
| [#1997](https://github.com/IgniteUI/igniteui-webcomponents/pull/1997) | Dialog | Base styles and theming |
| [#1985](https://github.com/IgniteUI/igniteui-webcomponents/pull/1985) | List & List Item | Added missing styles for slotted `igc-icon` in the list item |
| [#2010](https://github.com/IgniteUI/igniteui-webcomponents/pull/2010) | List & List Item | Icon and icon button sizes for the Indigo theme |
| [#2006](https://github.com/IgniteUI/igniteui-webcomponents/pull/2006) | Mask Input | Auto-fill behavior for mask patterns with literals |
| [#1956](https://github.com/IgniteUI/igniteui-webcomponents/pull/1956) | Navbar | Icon and icon button sizes |
| [#1957](https://github.com/IgniteUI/igniteui-webcomponents/pull/1957) | Select | Color for outlined type |
| [#1998](https://github.com/IgniteUI/igniteui-webcomponents/pull/1998) | Tabs | Add active pseudo-elements backgrounds for the active tab in Material theme |
| [#2008](https://github.com/IgniteUI/igniteui-webcomponents/pull/2008) | Tabs | Take scale factor when positioning the active tab indicator |
| [#2028](https://github.com/IgniteUI/igniteui-webcomponents/pull/2028) | Tabs | Selected indicator alignment |
| [#1828](https://github.com/IgniteUI/igniteui-webcomponents/issues/1828) | Tooltip | Do not show the tooltip when the tooltip target is clicked |
| [#1936](https://github.com/IgniteUI/igniteui-webcomponents/pull/1936) | Tooltip | Removed the max-width constraint for slotted content |
| 2754 <!-- From 25.2.102 (May 2026) --> | IgbTabs | Changing the check state for IgbSwitch inside the tab causes the tab content to disappear |
