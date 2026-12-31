# Field input and validation plan

The design for typed text input, field messages and validation on `ViewModelField<T>`
(Ben and Claude, 2026-12-31). Built in 4.1.0, with no source-breaking changes to 4.0.0.
"What was built differently" at the end lists where the code departs from this plan.

## The problem

`TextboxField` binds its text to `ViewModelField<T>.Value` through `SmartValueConverter`.
When the text does not parse, the converter catches the exception and returns a default:
`0` for an `int`, 1900-01-01 for a `DateTime`. The screen shows "7abc", the view model
holds `0`, and `IsValid` is still true. A Save at that moment stores a number the user
never typed.

A converter cannot fix this. It has no reference to the field, so it cannot report a
failure, and it lives in the two UI packages where a unit test cannot reach it.

By the two goals in `CLAUDE.md`, "the text did not parse" is a concern of the field. It
belongs on the field object in Core, with a unit test.

## Decisions

| # | Decision |
| --- | --- |
| 1 | The field holds the text. Controls bind to `Text`; the field parses it into `Value`. |
| 2 | A failed parse leaves `Value` at the last good value. |
| 3 | A field holds a list of messages. An input error, a rule failure and a hand-set error are entries in it, each tagged with its source. |
| 4 | `IsValid` and `ValidationMessage` keep their names and their setters. They read from the list. Nothing is marked obsolete. |
| 5 | A field can validate itself: `ValidateWith(...)` and `Validate()`. A range rule ships with it. |
| 6 | Core takes no dependency on a third-party validation library such as FluentValidation. `System.ComponentModel.DataAnnotations` is part of .NET and is welcome in Core's public API. |
| 7 | `SmartValueConverter` loses its `int` and `DateTime` handling, so there is one parsing path. |
| 8 | A field can carry its label: `LabelText` on the view model. Controls show it unless their own `LabelText` is set. |

## Text and parsing

### `IFieldTextConverter<T>`

The one new interface. It turns a value into text and text into a value.

```csharp
public interface IFieldTextConverter<T>
{
    string ToText(T value);
    bool TryParse(string text, out T value);
    string InputErrorMessage { get; }       // the default text, e.g. "Enter a whole number."
}
```

`IParsable<T>` is Microsoft's (`System`, .NET 7 and later). `int`, `double`, `decimal`,
`DateTime`, `DateOnly`, `TimeOnly`, `Guid` and `string` implement it. It is the default
behavior, not the interface, for three reasons:

- It only parses. Formatting (currency, a date pattern) needs an owner too.
- `Nullable<T>` does not implement it, and an empty box meaning "no value" is common.
- It cannot be a constraint on `ViewModelField<T>` without breaking `ViewModelField<int?>`
  and `ViewModelField<Phone>`.

The default converter is chosen once per `T`:

| `T` | Default converter |
| --- | --- |
| `string` | identity; `Text` and `Value` are the same |
| implements `IParsable<T>` | `T.TryParse` and `ToString`, with the current culture |
| `Nullable<U>` where `U` implements `IParsable<U>` | the same; empty text is `null` |
| anything else | none. `ToText` is `ToString()`; setting `Text` is an input error |

A value object (`Phone`) or a display format (currency) is a custom converter.

### Added to `ViewModelField<T>`

```csharp
public string Text { get; set; }
public IFieldTextConverter<T> TextConverter { get; set; }
public bool HasInputError { get; }
public string InputErrorMessage { get; set; }   // overrides the converter's default text
```

### Rules

1. Setting `Value` from code rewrites `Text` and clears the input error.
2. Setting `Text` never rewrites `Text`. A good parse sets `Value` and clears the input
   error; a bad one sets the input error. This is what stops "1." being rewritten to "1"
   while the user is still typing.
3. A bad parse leaves `Value` unchanged.
4. Parsing and formatting use `CultureInfo.CurrentCulture`.
5. Parsing never adds, changes or removes a rule message or a hand-set message.

## Messages

```csharp
public sealed class FieldMessage          // no public constructor
{
    public string Message { get; }
    public FieldMessageSource Source { get; }
}

public enum FieldMessageSource { Input, Rule, Manual }

// on ViewModelField<T>
public IReadOnlyList<FieldMessage> Messages { get; }
public void AddError(string message);     // adds a Manual message
public void ClearErrors();                // removes every Manual message
```

Each source has its own lifetime:

| Source | Added by | Removed by |
| --- | --- | --- |
| `Input` | a failed parse (at most one) | the next good parse, or setting `Value` |
| `Rule` | `Validate()` | the next `Validate()` |
| `Manual` | `AddError`, or the `IsValid` and `ValidationMessage` setters | `ClearErrors()`, or `IsValid = true` for the setters' own entry |

### `IsValid` and `ValidationMessage`

Both keep their setters, so 4.0 code compiles unchanged and without warnings.

**Getters**

- `IsValid` is true when `Messages` is empty.
- `ValidationMessage` is:
  - the input error alone, when there is one. The rule messages at that moment describe
    the last good value, not what is on screen.
  - otherwise every message, joined with line breaks.
  - otherwise (no messages) the last message set by hand, as it is today.

**Setters** manage one `Manual` entry of their own, found by source, never by position.

| Call | Effect |
| --- | --- |
| `IsValid = false` | adds the setters' entry, with the last message set by hand |
| `ValidationMessage = "..."` | stores the message; updates the entry if it exists |
| `IsValid = true` | removes the setters' entry only |
| `AddError("...")` | adds a separate entry; the setters never touch it |
| `ClearErrors()` | removes the setters' entry and every added one |

The one intended behavior change: `IsValid` reads false while there is an input or rule
message, even straight after `IsValid = true`. An app that checks `IsValid` on each field
before saving now refuses to save "7abc" without changing a line.

Controls keep binding to `IsValid` and `ValidationMessage`. Application XAML bound to
those two keeps working and shows input errors.

## Validation

```csharp
public interface IFieldValidator<T>
{
    IEnumerable<string> Validate(T value);    // the failure messages; empty when valid
}

// on ViewModelField<T>
public ViewModelField<T> ValidateWith(IFieldValidator<T> validator);
public ViewModelField<T> ValidateWith(Func<T, bool> isValid, string message);
public ViewModelField<T> ValidateWith(ValidationAttribute attribute, string? message = null);
public bool Validate();
public bool ValidateOnValueChanged { get; set; }    // false by default
```

```csharp
public ViewModelField<string> FirstName { get; } =
    new ViewModelField<string>(string.Empty)
        .ValidateWith(value => !string.IsNullOrWhiteSpace(value), "First name is required.");

public ViewModelField<string> Email { get; } =
    new ViewModelField<string>(string.Empty) { LabelText = "Email" }
        .ValidateWith(new RequiredAttribute())                       // "The Email field is required."
        .ValidateWith(new EmailAddressAttribute(), "{0} does not look like an email address.");

public ViewModelField<int> Age { get; } =
    new ViewModelField<int>(0).ValidateRange(1, 120);
```

Rules:

- A field can have several validators. `Validate()` runs all of them and adds one `Rule`
  message per failure.
- `Validate()` first removes the old `Rule` messages. It returns `IsValid`.
- While there is an input error, `Validate()` runs no validator and returns false. The
  validators would otherwise check the last good value.
- A field with no validators: `Validate()` changes nothing and returns `IsValid`.
- Nothing validates on its own unless `ValidateOnValueChanged` is on, so a new form does
  not open covered in errors.

### DataAnnotations attributes

`ValidateWith(ValidationAttribute)` makes every standard attribute a rule: `Required`,
`StringLength`, `Range`, `EmailAddress`, `RegularExpression`, and an application's own.
The attributes are ordinary classes, so the field calls `attribute.IsValid(Value)`. No
reflection is involved.

- The attributes come with .NET; Core needs no package reference for them.
- The failure message is `attribute.FormatErrorMessage(name)`, which honors the
  attribute's own `ErrorMessage` and resource properties, so messages can be localized
  the standard way.
- The `message` argument is the same as setting the attribute's `ErrorMessage`, so it
  takes the attribute's own tokens: `{0}` is the field's name, and an attribute may
  define more (`{1}` and `{2}` are the minimum and maximum of a `RangeAttribute`).
- The name is the field's `LabelText`, read when `Validate()` runs, so a label set or
  changed later is used. A field with no `LabelText` uses the word "value" ("The field
  value must be between 1 and 120.").

### The label token

`{0}` in a message is replaced by the field's name, in every form of `ValidateWith` and
in `ValidateRange`. It is the token DataAnnotations already uses, so there is one
convention and not two.

```csharp
.ValidateWith(value => value.Length > 0, "{0} is required.")
.ValidateWith(new RangeAttribute(1, 120), "{0} must be from {1} to {2}.")
```

- In the lambda form and `ValidateRange`, only `{0}` is replaced, as plain text
  replacement, so any other brace in the message is left alone and cannot throw.
- In the attribute form the attribute formats the message with `string.Format`, as it
  does everywhere else in .NET; a literal brace there is written `{{` or `}}`.

### Range

`ValidateRange(min, max)` stays as Core's own rule, for any `T` that is `IComparable<T>`,
with a default message that needs no name ("Enter a value from 1 to 120.") and an
overload that takes the message. `RangeAttribute` also works through `ValidateWith`, but
its constructors take `int` or `double`; a `decimal` or a date needs the form that takes
a type and two strings.

## Label text

`ViewModelField<T>` has no label today; the label is the control's `LabelText`, set in
XAML. Adding it to the field fits the second goal (the label is a concern of the field),
gives validation messages a name to use, and lets a view model set or localize a label
and a test check it.

```csharp
// on ViewModelField<T>, and on the list view models
public string LabelText { get; set; }     // empty by default; raises PropertyChanged
```

```xml
<!-- the label comes from the view model -->
<controls:TextboxField BindingContext="{Binding Email}" />

<!-- the control's own label wins, as it does today -->
<controls:TextboxField LabelText="Email address" BindingContext="{Binding Email}" />
```

Rules:

- The control's `LabelText`, when set, wins. Existing XAML behaves exactly as it does now.
- Otherwise the control shows the view model's `LabelText` and follows changes to it. A
  view model without that property shows no label, as today.
- It is set with an object initializer or a property, never a constructor argument. The
  constructor argument stays the initial value; `new ViewModelField<string>("Email")`
  must keep meaning a field whose value is "Email".
- Core already has an `ILabeledField` interface, implemented by the controls
  (`SetLabelText`). The controls find the view model's property by name, as they do for
  `IsVisible`, so no second interface is needed.

## Flow

```mermaid
sequenceDiagram
    actor User
    participant Control as TextboxField
    participant Field as ViewModelField of int
    participant Conv as IFieldTextConverter
    participant Rule as Validator (range 1 to 10)
    participant VM as Screen view model

    Note over User,VM: 1. The user types text that parses
    User->>Control: types 7
    Control->>Field: set Text = 7
    Field->>Conv: TryParse(7)
    Conv-->>Field: true, value 7
    Field->>Field: Value = 7, Input message removed
    Field-->>Control: PropertyChanged
    Note right of Field: Text is not rewritten

    Note over User,VM: 2. The user types text that does not parse
    User->>Control: types 7abc
    Control->>Field: set Text = 7abc
    Field->>Conv: TryParse(7abc)
    Conv-->>Field: false
    Field->>Field: Input message added, Value stays 7
    Field-->>Control: PropertyChanged (IsValid, ValidationMessage)
    Control-->>User: shows the input error

    Note over User,VM: 3. Code sets the value
    VM->>Field: set Value = 42
    Field->>Conv: ToText(42)
    Conv-->>Field: 42
    Field->>Field: Text = 42, Input message removed
    Field-->>Control: PropertyChanged
    Control-->>User: shows 42

    Note over User,VM: 4. Save
    User->>VM: Save
    VM->>Field: Validate()
    alt there is an input error
        Field-->>VM: false (no validator runs)
    else the text parsed
        Field->>Field: Rule messages removed
        Field->>Rule: Validate(Value)
        alt in range
            Rule-->>Field: no messages
            Field-->>VM: IsValid
        else out of range
            Rule-->>Field: one message
            Field->>Field: Rule message added
            Field-->>Control: PropertyChanged (IsValid, ValidationMessage)
            Control-->>User: shows the message
            Field-->>VM: false
        end
    end
    VM->>VM: save only if every field returned true
```

## The UI packages

- `TextboxField` and `TextEditorField` (MAUI and WPF) bind to `Text`, with no converter.
- `LabelField` binds to `Text`, read-only.
- `SmartValueConverter` keeps `ZeroIsEmptyString` and its to-text side for applications
  that use it directly, but its convert-back no longer swallows a failed parse into `0`
  or 1900-01-01. To decide when building: remove the `int` and `DateTime` branches, or
  remove the converter.
- `FieldControlBase` (MAUI and WPF) falls back to the view model's `LabelText` when its
  own is not set. This covers all five controls.
- MAUI `TextboxField` picks a numeric keyboard when the field's `T` is a number.
- Both demo apps show an input error and a range rule through `MainPageViewModel`.

## Compatibility with 4.0.0

No source breaks. What changes for existing code:

- `IsValid` reads false while there is an input or rule message (intended).
- A `ViewModelField<int>` in a text box no longer becomes `0` on bad input; it keeps its
  last good value and reports an input error.
- An application whose own XAML binds a text box to `Value` through `SmartValueConverter`
  keeps working, without input errors, until it binds to `Text`.

4.0.0 cannot be deleted from nuget.org or its number reused; it is unlisted and the fix
ships as 4.1.0.

## Reserved, not built

Names were chosen so these can be added later without a breaking change.

- **Message severity.** `Messages` and `FieldMessage` were named for it. A `Severity`
  property (default `Error`) and `AddWarning(...)` can be added; `IsValid` would ignore
  warnings. The cost is in showing them: a second label style, a color role in both
  theme files, a contrast check, and the same in WPF. `Info` is better served by a help
  text property on the field; `Debug` is logging, not a field concern.
- **Clearing behavior for hand-added messages.** An `AddError(message, FieldMessageClearing)`
  overload, for a message such as "This email is taken." that should disappear when the
  value changes. The default stays "until cleared".
- **Attributes on the property.** `[Range(1, 120)] public ViewModelField<int> Age { get; }`,
  with a call in the view model's constructor that finds the attributes and attaches them
  to each field. It needs reflection on the owner, and it can take the display name from
  the property name or a `[Display]` attribute. It builds on `ValidateWith(ValidationAttribute)`.
- **Date and time controls.** `DateOnly`, `TimeOnly` and `DateTime` fields. MAUI has a
  native date picker and time picker; WPF has only a date picker, so time on WPF is a
  text box on the parse state above.
- **Currency.** A `decimal` field with a custom converter that formats on leaving the
  field. No new control.

## What was built differently

- **`SmartValueConverter` was left as it is** (decision 7). The field controls no longer
  use it, so the bug is fixed for them. Its convert-back still turns bad text into `0` or
  1900-01-01 for an application that uses the converter in its own XAML; changing that
  would change behavior the WPF tests pin down, and those tests cannot run on the Mac the
  work was done on.
- **No numeric keyboard on .NET MAUI.** The iOS number pad has no minus sign. It is in
  `ideas-backlog.md`.
- **Empty text.** For a number, empty text is an input error. For `DateTime`, `DateOnly`
  and `DateTimeOffset`, empty text is the default value and the default value shows as
  empty text, as `SmartValueConverter` showed it; `ParsableTextConverter<T>.EmptyTextIsDefault`
  is the switch. For a nullable type, empty text is null.
- **The default converters are listed type by type** (`FieldTextConverters.cs`), so that
  nothing builds a generic type at run time on platforms that compile ahead of time. Any
  other `IParsable<T>` type is found by reflection, and falls back to "no text form" where
  that is not allowed; set `TextConverter` there.
- **An attribute that needs a `ValidationContext`** gets one, with the field as the
  instance and its label as the display name.

## The open questions, as settled

1. `FieldMessage` is a sealed class with no public constructor.
2. The list view models got `LabelText` only. Messages and rules for them are in
   `ideas-backlog.md`.
3. `IValidatableField` was added, with `IsValid` and `Validate()`.
4. `Text` is reformatted when a `TextboxField` loses focus: the control calls
   `FormatText()` through the `ITextField` interface. Nothing is rewritten while the user
   is typing, and nothing while there is an input error.

## Added after trying the demo

- **`CurrencyTextConverter`**, for a `decimal` field. It shows the culture's currency
  symbol and decimal places ("$19.50"), reads text with or without the symbol, and treats
  text with more decimal places than the currency has as an input error. Options:
  `ShowCurrencySymbol`, `DecimalPlaces` and `Culture`. This replaces the "Currency" item
  under "Reserved, not built".
- **`NullableTextConverter<T>` wraps any `IFieldTextConverter<T>`**, so a `decimal?` field
  can use the currency converter.
- **Both demos show a currency, a double, a date and time, a date and a time field**, each
  in a `TextboxField` with its label set in the view model.
