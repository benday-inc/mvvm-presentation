# Validation and typed input

A `ViewModelField<T>` knows its label, parses what the user types, and can check itself.
This guide shows each part with code. It needs version 4.1 or later.

Every sample here is also a unit test, in `ValidationGuideSamplesFixture` in the
`Benday.Presentation.UnitTests` project, so the code compiles and the messages are the ones
you will see.

- [A whole form](#a-whole-form)
- [What the user types](#what-the-user-types)
- [Rules](#rules)
- [Errors that only the view model knows](#errors-that-only-the-view-model-knows)
- [Reading the messages](#reading-the-messages)
- [Testing your validation](#testing-your-validation)
- [Reference](#reference)

## A whole form

The view model is plain .NET. It is the same for WPF and .NET MAUI.

```csharp
using System.ComponentModel.DataAnnotations;
using Benday.Presentation;

public class SignUpViewModel
{
    public SignUpViewModel()
    {
        Email = new ViewModelField<string>(string.Empty) { LabelText = "Email" }
            .ValidateWith(new RequiredAttribute())
            .ValidateWith(new EmailAddressAttribute(), "{0} does not look like an email address.");

        Age = new ViewModelField<int>(0) { LabelText = "Age" }
            .ValidateRange(18, 120, "{0} must be from 18 to 120.");

        Password = new ViewModelField<string>(string.Empty) { LabelText = "Password" }
            .ValidateWith(value => value.Length >= 8, "{0} needs at least 8 characters.");

        // a rule can look at another field
        ConfirmPassword = new ViewModelField<string>(string.Empty) { LabelText = "Confirm password" }
            .ValidateWith(value => value == Password.Value, "The passwords do not match.");
    }

    public ViewModelField<string> Email { get; }
    public ViewModelField<int> Age { get; }
    public ViewModelField<string> Password { get; }
    public ViewModelField<string> ConfirmPassword { get; }

    public bool Save()
    {
        var fields = new IValidatableField[] { Email, Age, Password, ConfirmPassword };

        // ToList() runs every field's rules, so every field shows its messages.
        // fields.All(field => field.Validate()) would stop at the first failure.
        var results = fields.Select(field => field.Validate()).ToList();

        if (results.Contains(false))
        {
            return false;
        }

        // save Email.Value, Age.Value and Password.Value somewhere

        return true;
    }
}
```

The view binds each control to a whole field. The control shows the label, the text and
the messages, with no other bindings.

```xml
<!-- WPF -->
<controls:TextboxField DataContext="{Binding Email}" />
<controls:TextboxField DataContext="{Binding Age}" />

<!-- .NET MAUI -->
<controls:TextboxField BindingContext="{Binding Email}" />
<controls:TextboxField BindingContext="{Binding Age}" />
```

The label comes from the field's `LabelText`. A `LabelText` set on the control wins, so
existing XAML keeps working.

Calling `Save()` on an empty form leaves these messages on the fields:

| Field | Message |
| --- | --- |
| Email | The Email field is required. |
| Age | Age must be from 18 to 120. |
| Password | Password needs at least 8 characters. |
| Confirm password | none: two empty passwords match |

## What the user types

A text control binds to the field's `Text`, not to `Value`. The field turns the text into
a value.

```csharp
var age = new ViewModelField<int>(36);

age.Text = "36abc";          // what a text box does as the user types

// age.Value             is 36: the last good value
// age.HasInputError     is true
// age.IsValid           is false
// age.ValidationMessage is "Enter a whole number."
// age.Validate()        is false until the text is fixed

age.Text = "37";

// age.Value is 37 and age.IsValid is true
```

The rules of text and value:

- Text that parses sets `Value`.
- Text that does not parse leaves `Value` alone and sets `HasInputError`.
- The text is kept exactly as typed while the user is in the field. A `TextboxField` tidies
  it when the user leaves: `007` becomes `7`.
- Setting `Value` from code rewrites `Text` and clears an input error.
- Parsing and formatting use the current culture, so `1,5` is one and a half in Germany.

### Your own message

```csharp
var age = new ViewModelField<int>(0)
{
    InputErrorMessage = "Age is a whole number of years."
};
```

### A field that can be empty

For a number, empty text is an input error. Use a nullable type when a field may be left
empty:

```csharp
var floor = new ViewModelField<int?>();

floor.Text = "12";               // floor.Value is 12
floor.Text = string.Empty;       // floor.Value is null, and the field is valid
```

### Money

```csharp
var price = new ViewModelField<decimal>(19.99m)
{
    LabelText = "Price",
    TextConverter = new CurrencyTextConverter()
};

// price.Text is "$19.99"

price.Text = "25.5";         // typed
price.FormatText();          // what a TextboxField does when the user leaves it

// price.Value is 25.5 and price.Text is "$25.50"

price.Text = "25.555";

// price.ValidationMessage is "Enter an amount with no more than 2 decimal places."
```

The symbol, the separators and the number of decimal places come from the current culture.
`ShowCurrencySymbol = false` shows the number alone. `DecimalPlaces` and `Culture` override
the culture's own. For a `decimal?` field, wrap it:
`new NullableTextConverter<decimal>(new CurrencyTextConverter())`.

### A format

`ParsableTextConverter<T>` takes a format string. A `DateTime` field shows a short date
unless you give it one:

```csharp
var startsAt = new ViewModelField<DateTime>(new DateTime(2027, 1, 15, 9, 30, 0))
{
    // "g" is the short date and the short time
    TextConverter = new ParsableTextConverter<DateTime>("Enter a date and a time.", "g")
};

// startsAt.Text is "1/15/2027 9:30 AM"
```

### A converter of your own

A value object can be a field's type. Write an `IFieldTextConverter<T>` that turns it into
text and back, and say what to show when the text is wrong.

```csharp
public readonly record struct PostalCode(string Value)
{
    public override string ToString()
    {
        return Value;
    }
}

public class PostalCodeTextConverter : IFieldTextConverter<PostalCode>
{
    public string InputErrorMessage => "Enter a postal code like K1A 0B1.";

    public string ToText(PostalCode value)
    {
        return value.Value ?? string.Empty;
    }

    public bool TryParse(string text, out PostalCode value)
    {
        var letters = text.Replace(" ", string.Empty).ToUpperInvariant();

        var isValid = letters.Length == 6 &&
            char.IsLetter(letters[0]) && char.IsDigit(letters[1]) && char.IsLetter(letters[2]) &&
            char.IsDigit(letters[3]) && char.IsLetter(letters[4]) && char.IsDigit(letters[5]);

        value = isValid ? new PostalCode($"{letters[..3]} {letters[3..]}") : default;

        return isValid;
    }
}
```

```csharp
var postalCode = new ViewModelField<PostalCode>
{
    LabelText = "Postal code",
    TextConverter = new PostalCodeTextConverter()
};

postalCode.Text = "k1a0b1";
postalCode.FormatText();

// postalCode.Value is PostalCode("K1A 0B1") and postalCode.Text is "K1A 0B1"

postalCode.Text = "12345";

// postalCode.ValidationMessage is "Enter a postal code like K1A 0B1."
```

A type that implements `IParsable<T>` needs no converter of its own; the field finds it.

## Rules

A rule says whether a value is acceptable. A field can have several. Nothing runs until
you call `Validate()`, so a new form does not open covered in errors.

`{0}` in any message is replaced by the field's `LabelText`, or by the word "value" when
the field has no label.

### A function

```csharp
var userName = new ViewModelField<string>(string.Empty) { LabelText = "User name" }
    .ValidateWith(value => value.Length >= 3, "{0} needs at least 3 characters.");

userName.Validate();

// userName.ValidationMessage is "User name needs at least 3 characters."
```

### A range

`ValidateRange` works for any type that can be compared: numbers, dates, times.

```csharp
var quantity = new ViewModelField<int>(0).ValidateRange(1, 99);

var delivery = new ViewModelField<DateOnly>(new DateOnly(2026, 12, 31)) { LabelText = "Delivery date" }
    .ValidateRange(new DateOnly(2027, 1, 1), new DateOnly(2027, 12, 31), "{0} must be in 2027.");

// after Validate():
// quantity.ValidationMessage is "Enter a value from 1 to 99."
// delivery.ValidationMessage is "Delivery date must be in 2027."
```

### The standard attributes

Any `System.ComponentModel.DataAnnotations` attribute is a rule. Without a message of your
own you get the attribute's standard one, with the field's label in it.

```csharp
var name = new ViewModelField<string>(string.Empty) { LabelText = "Name" }
    .ValidateWith(new RequiredAttribute())
    .ValidateWith(new StringLengthAttribute(50));

var rating = new ViewModelField<int>(11) { LabelText = "Rating" }
    .ValidateWith(new RangeAttribute(1, 10));

var code = new ViewModelField<string>("abc") { LabelText = "Code" }
    .ValidateWith(new RegularExpressionAttribute("^[A-Z]{3}-[0-9]{4}$"), "{0} looks like ABC-1234.");

var stars = new ViewModelField<int>(9) { LabelText = "Stars" }
    .ValidateWith(new RangeAttribute(1, 5), "{0} must be from {1} to {2}.");

// after Validate():
// name.ValidationMessage   is "The Name field is required."
// rating.ValidationMessage is "The field Rating must be between 1 and 10."
// code.ValidationMessage   is "Code looks like ABC-1234."
// stars.ValidationMessage  is "Stars must be from 1 to 5."
```

Two things to know:

- **A message you pass becomes the attribute's `ErrorMessage`.** So it takes the
  attribute's own tokens as well as `{0}`: a `RangeAttribute` has `{1}` and `{2}` for the
  minimum and maximum. A literal brace is written `{{` or `}}`.
- **Only `Required` complains about an empty field.** An empty string field passes
  `EmailAddress`, `StringLength`, `RegularExpression` and the rest, as it does elsewhere in
  .NET. Add `RequiredAttribute` when the field must have a value.

### A validator class

When a rule is reused, or is worth testing by itself, make it a class. It returns one
message for each thing that is wrong.

```csharp
public class StrongPasswordValidator : IFieldValidator<string>
{
    public IEnumerable<string> Validate(string value)
    {
        if (value.Length < 8)
        {
            yield return "{0} needs at least 8 characters.";
        }

        if (value.Any(char.IsDigit) == false)
        {
            yield return "{0} needs a digit.";
        }
    }
}
```

```csharp
var password = new ViewModelField<string>("secret") { LabelText = "Password" }
    .ValidateWith(new StrongPasswordValidator());

password.Validate();

// password.ValidationMessage is two lines:
//   Password needs at least 8 characters.
//   Password needs a digit.
```

### Checking as the user types

```csharp
var quantity = new ViewModelField<int>(1) { ValidateOnValueChanged = true }
    .ValidateRange(1, 99);

quantity.Text = "500";       // "Enter a value from 1 to 99." appears at once
quantity.Text = "50";        // and goes away
```

### A rule across two fields

A function can read another field, as `ConfirmPassword` does in
[the form above](#a-whole-form). Create the fields in the constructor so that one can
refer to the other.

## Errors that only the view model knows

Some errors are not rules: the server rejected the email, the file is locked. Add them
with `AddError`. They stay until `ClearErrors`.

```csharp
var email = new ViewModelField<string>("ada@example.com") { LabelText = "Email" }
    .ValidateWith(new EmailAddressAttribute());

// the server said no
email.AddError("That email is already registered.");

// email.IsValid           is false
// email.ValidationMessage is "That email is already registered."
// email.Validate()        is false: the rules pass, but the added error is still there

// the user changed the email, or tried again
email.ClearErrors();
```

### Setting IsValid by hand

This is how every version before 4.1 worked, and it still does:

```csharp
var firstName = new ViewModelField<string>(string.Empty);

firstName.IsValid = !string.IsNullOrWhiteSpace(firstName.Value);
firstName.ValidationMessage = "First name is required.";
```

The two setters manage one message of their own. `IsValid = true` removes that message
only, so the field still reads as invalid while it has an input error or a failed rule.

## Reading the messages

Everything that is wrong with a field is in its `Messages` list. Each entry has the text
and a source.

```csharp
var age = new ViewModelField<int>(5) { LabelText = "Age" }.ValidateRange(18, 120);

age.Validate();                         // a Rule message
age.AddError("Ask a parent first.");    // a Manual message
age.Text = "five";                      // an Input message

// age.Messages has three entries, in this order: Input, Rule, Manual
// age.ValidationMessage is "Enter a whole number."
```

- `IsValid` is true when the list is empty.
- `ValidationMessage` is what a control shows: the messages, one per line. While the text
  does not parse it is the input error alone, because the other messages describe the
  last good value and not what is on screen.

## Testing your validation

None of this needs a window. A test sets `Text` as a text box would, calls the view
model, and reads the fields.

```csharp
[Fact]
public void Save_WithAnAgeThatIsNotANumber_DoesNotSave()
{
    var viewModel = new SignUpViewModel();
    viewModel.Email.Value = "ada@example.com";
    viewModel.Password.Value = "correct horse";
    viewModel.ConfirmPassword.Value = "correct horse";

    viewModel.Age.Text = "thirty-six";

    Assert.False(viewModel.Save());
    Assert.Equal("Enter a whole number.", viewModel.Age.ValidationMessage);
}
```

A validator class is tested without a field at all:

```csharp
[Fact]
public void StrongPasswordValidator_ReportsEachProblem()
{
    var sut = new StrongPasswordValidator();

    Assert.Empty(sut.Validate("correct horse 1"));
    Assert.Equal(2, sut.Validate("secret").Count());
}
```

Parsing depends on the culture of the machine that runs the tests. Set
`CultureInfo.CurrentCulture` at the start of a test that parses numbers or dates.

[Testing your view models](testing.md) has more: the edges of a rule, a converter by
itself, a helper for the culture, and checking that every field shows its message.

## Reference

### What clears a message

| Source | Added by | Removed by |
| --- | --- | --- |
| `Input` | text that does not parse | the next text that parses, or setting `Value` |
| `Rule` | `Validate()` | the next `Validate()` |
| `Manual` | `AddError`, or `IsValid = false` | `ClearErrors()`, or `IsValid = true` for the one the setters added |

### The types a field can parse without a converter

| Type | Message when the text does not parse |
| --- | --- |
| `string` | never fails |
| `byte`, `short`, `int`, `long` | Enter a whole number. |
| `float`, `double`, `decimal` | Enter a number. |
| `DateTime`, `DateOnly`, `DateTimeOffset` | Enter a date. |
| `TimeOnly`, `TimeSpan` | Enter a time. |
| `Guid` | Enter a GUID. |
| `bool` | Enter true or false. |
| the nullable form of any of these | the same; empty text is null |
| a type that implements `IParsable<T>` | Enter a valid value. |

For the three date types, empty text is the type's default value and the default value
shows as empty text.

### The members

| Member | What it is |
| --- | --- |
| `Text` | the value as text; what a text control binds to |
| `TextConverter` | turns the value into text and back |
| `FormatText()` | rewrites `Text` in the converter's format |
| `HasInputError`, `InputErrorMessage` | whether the text failed to parse, and what to say |
| `LabelText` | the field's label, and its name in messages |
| `ValidateWith(...)`, `ValidateRange(...)` | add a rule |
| `Validate()` | runs the rules; false while there is an input error |
| `ValidateOnValueChanged` | run the rules each time the value changes |
| `Messages` | everything that is wrong, with its source |
| `AddError(...)`, `ClearErrors()` | messages set by the view model |
| `IsValid`, `ValidationMessage` | no messages; the messages as text |
