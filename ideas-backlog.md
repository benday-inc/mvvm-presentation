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

### Validation hooks on `ViewModelField<T>`

`ViewModelField<T>` carries `IsValid` and `ValidationMessage`, but nothing runs a rule:
the view model sets both by hand. The idea is that a field can validate itself.

Proposed design, not built. Ben wants to think about it more; his leaning is an
injected strategy, perhaps with a lambda form.

```csharp
// The strategy. A class implements it when a rule is reused or needs its own tests.
public interface IFieldValidator<T>
{
    FieldValidationResult Validate(T value);
}

public sealed class FieldValidationResult
{
    public bool IsValid { get; }
    public string Message { get; }

    public static FieldValidationResult Valid { get; }
    public static FieldValidationResult Invalid(string message);
}

// added to ViewModelField<T>
public IFieldValidator<T>? Validator { get; set; }      // the injected strategy; null by default
public bool Validate();                                 // runs it, sets IsValid and ValidationMessage
public bool ValidateOnValueChanged { get; set; }        // off by default
public ViewModelField<T> ValidateWith(Func<T, FieldValidationResult> validate);
public ViewModelField<T> ValidateWith(Func<T, bool> isValid, string message);
```

```csharp
public ViewModelField<string> FirstName { get; } =
    new ViewModelField<string>(string.Empty)
        .ValidateWith(value => !string.IsNullOrWhiteSpace(value), "First name is required.");

public ViewModelField<string> Email { get; } =
    new ViewModelField<string>(string.Empty) { Validator = new EmailValidator() };
```

Rules of the design:

- A field with no validator behaves exactly as it does today: `Validate()` returns the
  current `IsValid` and changes nothing, so code that sets `IsValid` by hand keeps working.
- A passing result sets `IsValid` to true and clears `ValidationMessage`.
- Nothing validates on its own unless `ValidateOnValueChanged` is on, so a new form does
  not open covered in errors.
- One validator per field. A validator that needs several checks does them itself.

Open questions:

1. The name of the lambda form: `ValidateWith(...)` or something like `OnValidate`. The
   class already has `OnValueChanged`, which is an event, so `OnValidate` as a property
   that returns a result may read wrongly.
2. One validator or a list of rules. A list reads well for stacked rules but brings
   ordering and first-failure-or-all questions.
3. What the lambda returns: a result object, or just the error message (null when valid).
4. Whether `SelectableCollectionViewModel<T>` gets the same slot ("pick a country").
5. An `IValidatableField { bool Validate(); }` interface, so a view model can validate a
   set of fields in a loop.

### `System.ComponentModel` validation

Let a field use the standard attributes (`Required`, `StringLength`, `Range`) through
`Validator`, as one kind of validator. It depends on the validation hooks above.

### Value objects as field types: `ViewModelField<Phone>`, `ViewModelField<Name>`

A value object already works as `T`. What is missing is the conversion between the text
a user types and the object, and a control that knows how to do it. Ben's concern: this
starts to blur the line between model and view model. Validation hooks would cover most
of the need, since a phone number that does not parse is a validation failure.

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

## Demo apps

- With everything hidden, the MAUI demo's "Text" and "Label" cards stay on screen as
  empty boxes.
- On Android the system navigation bar at the bottom stays light in the dark theme, and
  two action buttons lose the end of their text on a phone.
- The MAUI demo's app icon is still the .NET template's, and the Open Sans font files are
  registered but unused.
- Below about 300 wide on Windows, the MAUI demo's page is clipped at the right edge.
