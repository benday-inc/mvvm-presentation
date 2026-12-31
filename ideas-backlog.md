# Ideas backlog

Ideas for Benday.Presentation that are not planned. None of them is a bad idea; each
was set aside because the payoff was not clear enough for the effort (Ben, 2026-12-30).
An idea moves out of here when a real application needs it.

Judge each one against the two goals in `CLAUDE.md`: unit testable WPF and .NET MAUI
applications, and a fix for primitive obsession in view models.

4.0.0 shipped the MAUI themes (tokens, light and dark, `BendayTheme`), the
`CollectionView` `ListboxField` and the MAUI `FieldControlBase`. `theming-plan.md` is
the plan those came from; its later sections are the design notes for several ideas
below.

## View models (Core)

4.1.0 built three ideas that used to be here: validation hooks on `ViewModelField<T>`,
`System.ComponentModel` validation, and value objects as field types (through
`IFieldTextConverter<T>`). `field-input-and-validation-plan.md` is the design. What that
work left for later:

### Messages and rules on the list view models

`SelectableCollectionViewModel<T>` still has a hand-set `IsValid` and `ValidationMessage`.
Give it `Messages`, `AddError`, `ValidateWith` and `Validate()` like a field, for rules such
as "pick a country", and have it implement `IValidatableField`.

### Validation attributes on the property

`[Range(1, 120)] public ViewModelField<int> Age { get; }`, with a call in the view model's
constructor that finds the attributes and attaches them to each field. It needs reflection
on the owner, and it can take the display name from the property name or a `[Display]`
attribute. It builds on `ValidateWith(ValidationAttribute)`.

### Message severity: warnings

`Messages` and `FieldMessage` were named so that a `Severity` (default `Error`) and an
`AddWarning(...)` can be added without a breaking change; `IsValid` would ignore warnings.
The cost is in showing them: a second label style, a color role in both theme files, a
contrast check, and the same in WPF. Informational text is better served by a help text
property on the field; debug text is logging, not a field concern.

### Clearing behavior for hand-added messages

An `AddError(message, FieldMessageClearing)` overload, for a message such as "This email
is taken." that should disappear when the value changes. The default stays "until cleared".

### Date and time controls

`DateOnly`, `TimeOnly` and `DateTime` fields already work in a `TextboxField` (both demos
show them). The idea is
a control over each platform's native picker. .NET MAUI has a date picker and a time
picker; WPF has only a date picker, so time on WPF stays a text box.

### Numeric keyboard on .NET MAUI

Have `TextboxField` pick a numeric keyboard when the field's type is a number. Not built
in 4.1 because the iOS number pad has no minus sign, so it would stop negative numbers;
it needs an opt-in or a per-platform choice.

### Composite and nested fields: `ViewModelField<Address>`, a field group

Several fields that act as one (street, city, postal code), each with its own state, plus
a rolled-up validity, visibility and enabled state. Ben's view: there is no clear case
for it yet, and it risks being a solution in search of a problem. If it comes back,
start with the smallest version: a group with a rolled-up `IsValid` and a `Validate()`
that calls its children.

## Controls and look (MAUI)

### The library draws the field border (was theming phase 2)

Remove each platform's native border from the text box, editor and picker, wrap the
field in a `Border`, and draw four states: resting, focused, invalid and disabled. It
would make the fields look the same on every platform and fix the Notes editor's square
corners.

Set aside because 4.0's look is good enough and this goes out on a custom limb: handler
code to maintain on four platforms, against each platform's own rendering. The Windows
`ListboxField` fixes show the cost; they lean on WinUI internals and cannot be unit
tested. Design notes: "Tier 2: the library draws the field border" in `theming-plan.md`.

Known problems to solve first:

- A visual state or a trigger that sets a themed color stops following `DynamicResource`
  once it is released (found 2026-12-30). The disabled and invalid looks need another
  mechanism; 4.0's disabled state only sets `Opacity` for this reason.
- The proposed resting border colors fall under the 3:1 contrast guideline for input
  borders. Darker ones were recommended: `#8A857C` in light, `#6C83A8` in dark.

### An invalid state you can see on the field

Today an invalid field shows a message above it and nothing else. A cheaper version of
the idea above: an error-colored outline or background on the field, without taking over
the native border.

### Themed message box (was theming phase 3)

A second `IMessageManager` for MAUI, `ThemedMessageManager`, that shows a modal page with
a dimmed background and a themed card in place of the native alert. Design notes:
"Themed message box" in `theming-plan.md`.

One part of it is a bug fix worth doing on its own: `MessageBoxMessageManager` uses
`Shell.Current`, so it fails in an app that does not use Shell. Finding the current page
through the application's window fixes that without a custom page.

### `ModalPicker` and a `ComboboxField` built on it (was theming phase 4)

Replace the MAUI `Picker` inside `ComboboxField` with the library's own picker, to avoid
[dotnet/maui#41308](https://github.com/dotnet/maui/issues/41308) (a re-bound `Picker`
writes a selection into the wrong view model). Design notes: "Picker" in
`theming-plan.md`; [MauiPickerBug](https://github.com/benday-inc/MauiPickerBug) has the
repro and a `CustomPicker` that avoids it.

Set aside in favor of waiting for the MAUI fix, which is merged upstream
([dotnet/maui#42431](https://github.com/dotnet/maui/pull/42431)) but not released. The
READMEs keep the known-issue note until a MAUI release contains it. Ben's earlier
decisions still stand: no workaround in the view models, and no `BeforeSetSelectedItem`
guard in Core.

### A status pill

A small rounded label like the ones in the demos' status row, perhaps as a second look
for `LabelField` before adding a sixth control.

### `BendayShellStyle`

A style next to `BendayPageStyle` for the navy title bar and themed tab bar the MAUI demo
sets on its own Shell style. Not a title bar control: on MAUI the bar belongs to Shell or
`NavigationPage`.

### `FieldListStyle`

The `ListboxField` sets its colors in its own XAML. A style key would let an app restyle
the list the way it can restyle the other fields.

### A dedicated color for the selected list row

The selected row reuses `BendayDividerColor`.

## WPF

### Themes for WPF (was theming phase 5)

The same token keys, the same light and dark themes, and `BendayTheme.Apply(...)` for
WPF, with the demo's hardcoded colors moved to theme resources and a theme dropdown in
the demo (Light and Dark; WPF cannot follow the system by itself). Design notes: "WPF" in
`theming-plan.md`. `CLAUDE.md` asks for the two UI layers to stay in step, and this is
the largest place where they are not.

## Other UI frameworks

### A native WinUI 3 package

A fifth package, `Benday.Presentation.WinUI`, for applications written directly against
WinUI 3 and the Windows App SDK with no .NET MAUI: the five field controls, the value
converters, the styles and a `MessageBoxMessageManager`, as the WPF package has them.

Set aside (Ben, 2026-12-31) because:

- A .NET MAUI app on Windows is already a WinUI 3 app, so the MAUI packages run there
  today. This would only serve applications that do not use MAUI.
- Core already works in a plain WinUI 3 app. The view models, typed input and validation
  are plain .NET and bind in WinUI 3 XAML as they are; only the controls are missing.
- It is a third UI layer to keep in step. Every control change would be made three times.
- It can only be built and tested on Windows, and WinUI controls are harder to unit test
  than WPF ones because they need a running application with a UI thread.
- No application has asked for it.

The cheap version, worth doing first: a README section that shows Core used from a plain
WinUI 3 app, with the application's own text boxes bound to a field's `Text`, `LabelText`,
`IsValid` and `ValidationMessage`.

## Demo apps

- With everything hidden, the MAUI demo's "Text" and "Label" cards stay on screen as
  empty boxes.
- On Android the system navigation bar at the bottom stays light in the dark theme, and
  two action buttons lose the end of their text on a phone.
- The MAUI demo's app icon is still the .NET template's, and the Open Sans font files are
  registered but unused.
- Below about 300 wide on Windows, the MAUI demo's page is clipped at the right edge.
