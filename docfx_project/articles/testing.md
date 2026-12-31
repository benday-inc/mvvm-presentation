# Testing your view models

A view model built on `Benday.Presentation.Core` is plain .NET. A unit test creates it,
does what the user would do, and reads the result, with no window, no device and no UI
thread.

The samples use xunit and the `PersonViewModel` from [Getting started](intro.md) and the
`SignUpViewModel` from [Validation and typed input](validation.md). Each one is also a
test in the repository (`DocsSamplesFixture` and `ValidationGuideSamplesFixture`).

## Setting up

The test project references the view models and `Benday.Presentation.Core`. It does not
need WPF, .NET MAUI or a Windows machine.

A view model reaches the outside world through interfaces, so a test hands it fakes. Two
cover most screens.

**A message manager that remembers what it was asked to show:**

```csharp
public class FakeMessageManager : IMessageManager
{
    public List<Exception> Exceptions { get; } = new();

    public List<(string Message, string Title)> Messages { get; } = new();

    public Task ShowMessage(Exception ex)
    {
        Exceptions.Add(ex);

        return Task.CompletedTask;
    }

    public Task ShowMessage(string message, string title)
    {
        Messages.Add((message, title));

        return Task.CompletedTask;
    }
}
```

**A fake of whatever the view model saves to:**

```csharp
public class FakePersonService : IPersonService
{
    public List<string> Saved { get; } = new();

    public Exception? ThrowThis { get; set; }

    public Task SaveAsync(string firstName, string lastName, int age, string country)
    {
        if (ThrowThis != null)
        {
            throw ThrowThis;
        }

        Saved.Add($"{firstName} {lastName}, {age}, {country}");

        return Task.CompletedTask;
    }
}
```

**A test class that builds the view model:**

```csharp
public class PersonViewModelFixture
{
    private readonly FakeMessageManager _messages = new();
    private readonly FakePersonService _service = new();

    private PersonViewModel CreateViewModel()
    {
        return new PersonViewModel(_messages, _service);
    }

    private PersonViewModel CreateValidViewModel()
    {
        var viewModel = CreateViewModel();

        viewModel.FirstName.Value = "Ada";
        viewModel.LastName.Value = "Lovelace";
        viewModel.Age.Value = 36;

        return viewModel;
    }
}
```

`CreateValidViewModel` matters more than it looks. Each validation test then starts from
a form that would save, breaks one thing, and so proves that one thing is what stopped it.

## Doing what the user does

| The user | The test |
| --- | --- |
| types in a text box | sets the field's `Text` |
| leaves the text box | calls the field's `FormatText()` |
| picks from a combobox or listbox | sets an item's `IsSelected`, or the list's `SelectedItem` |
| clicks a button | calls the command's `Execute(null)`, or `await ExecuteAsync(null)` |

Setting a field's `Value` is the shortcut for "the user typed something that parsed". Use
`Text` when the test is about what was typed.

## Commands

Await an async command so the test waits for it to finish.

```csharp
[Fact]
public async Task Save_WithAValidPerson_SavesAndSaysSo()
{
    var viewModel = CreateValidViewModel();

    await viewModel.SaveCommand.ExecuteAsync(null);

    Assert.Equal("Ada Lovelace, 36, Canada", Assert.Single(_service.Saved));
    Assert.Equal(("Saved.", "Person"), Assert.Single(_messages.Messages));
}
```

### When something throws

The exception-handling commands catch an exception and show it through the message
manager. A test checks that the user was told, and that the success message was not shown.

```csharp
[Fact]
public async Task Save_WhenTheServiceFails_ShowsTheExceptionToTheUser()
{
    var viewModel = CreateValidViewModel();
    _service.ThrowThis = new InvalidOperationException("The server is down.");

    await viewModel.SaveCommand.ExecuteAsync(null);

    var shown = Assert.Single(_messages.Exceptions);
    Assert.Equal("The server is down.", shown.Message);
    Assert.Empty(_messages.Messages);       // "Saved." was not shown
}
```

## Validation

### One broken thing per test

Start from a valid form, break one field, and check three things: the field is not valid,
it says why, and nothing was saved.

```csharp
[Fact]
public async Task Save_WithNoFirstName_ShowsTheMessageAndDoesNotSave()
{
    var viewModel = CreateValidViewModel();
    viewModel.FirstName.Value = string.Empty;

    await viewModel.SaveCommand.ExecuteAsync(null);

    Assert.False(viewModel.FirstName.IsValid);
    Assert.Equal("First name is required.", viewModel.FirstName.ValidationMessage);
    Assert.True(viewModel.LastName.IsValid);
    Assert.Empty(_service.Saved);
}
```

The last line is the one that is easy to leave out and the one that matters: a message on
screen is no use if the bad data was saved anyway.

### Text that does not parse

Set `Text`, as the text box does. The field keeps its last good value, so check that the
value was not saved.

```csharp
[Fact]
public async Task Save_WithTextInAgeThatIsNotANumber_DoesNotSave()
{
    var viewModel = CreateValidViewModel();

    viewModel.Age.Text = "thirty-six";      // what the text box does as the user types

    await viewModel.SaveCommand.ExecuteAsync(null);

    Assert.True(viewModel.Age.HasInputError);
    Assert.Equal("Enter a whole number.", viewModel.Age.ValidationMessage);
    Assert.Equal(36, viewModel.Age.Value);  // the last good value, which is not saved
    Assert.Empty(_service.Saved);
}
```

This test would have caught the bug that 4.1 fixed. A Save method that reads `Age.Value`
without calling `Validate()` saves 36 here.

### The edges of a rule

Call the field's `Validate()` directly, with a row for each side of each boundary.

```csharp
[Theory]
[InlineData(-1, false)]
[InlineData(0, true)]
[InlineData(120, true)]
[InlineData(121, false)]
public void Age_IsValidFromZeroTo120(int age, bool expected)
{
    var viewModel = CreateViewModel();
    viewModel.Age.Value = age;

    Assert.Equal(expected, viewModel.Age.Validate());
}
```

### Every field shows its message

A Save that stops at the first failure leaves the later fields looking fine, and the user
fixes one error only to be shown the next. Test that an empty form marks every field.

```csharp
[Fact]
public void Save_OnAnEmptyForm_ShowsAMessageOnEveryFieldThatNeedsOne()
{
    var viewModel = new SignUpViewModel();

    viewModel.Save();

    Assert.False(viewModel.Email.IsValid);
    Assert.False(viewModel.Age.IsValid);
    Assert.False(viewModel.Password.IsValid);
}
```

It fails if Save is written as `fields.All(field => field.Validate())`, which stops at the
first false. Collect the results first: `fields.Select(field => field.Validate()).ToList()`.

### The messages go away

Run Save twice: once to get the messages, once after fixing the fields.

```csharp
[Fact]
public async Task Save_AfterTheProblemsAreFixed_ClearsTheMessages()
{
    var viewModel = CreateViewModel();

    await viewModel.SaveCommand.ExecuteAsync(null);

    Assert.False(viewModel.FirstName.IsValid);

    viewModel.FirstName.Value = "Ada";
    viewModel.LastName.Value = "Lovelace";

    await viewModel.SaveCommand.ExecuteAsync(null);

    Assert.True(viewModel.FirstName.IsValid);
    Assert.Single(_service.Saved);
}
```

### Which kind of message

When it matters why a field is not valid, read `Messages`. Each entry has a `Source`:
`Input` for text that did not parse, `Rule` for a failed rule, `Manual` for one the view
model added.

```csharp
[Fact]
public void Age_TextThatIsNotANumber_IsAnInputErrorAndNotARuleFailure()
{
    var viewModel = new SignUpViewModel();

    viewModel.Age.Text = "abc";
    viewModel.Age.Validate();

    var message = Assert.Single(viewModel.Age.Messages);
    Assert.Equal(FieldMessageSource.Input, message.Source);
}
```

### A validator class, by itself

A rule written as an `IFieldValidator<T>` needs no field and no view model.

```csharp
[Fact]
public void StrongPasswordValidator_ReportsEachProblem()
{
    var sut = new StrongPasswordValidator();

    Assert.Empty(sut.Validate("correct horse 1"));
    Assert.Equal(2, sut.Validate("secret").Count());
}
```

### A converter, by itself

The same goes for an `IFieldTextConverter<T>`. Test what it accepts, and that text goes
out the way you want it shown.

```csharp
[Theory]
[InlineData("K1A 0B1", true)]
[InlineData("k1a0b1", true)]
[InlineData("12345", false)]
[InlineData("", false)]
public void PostalCodeTextConverter_AcceptsOnlyPostalCodes(string text, bool expected)
{
    var sut = new PostalCodeTextConverter();

    Assert.Equal(expected, sut.TryParse(text, out _));
}

[Fact]
public void PostalCodeTextConverter_TidiesWhatWasTyped()
{
    var sut = new PostalCodeTextConverter();

    sut.TryParse("k1a0b1", out var value);

    Assert.Equal("K1A 0B1", sut.ToText(value));
}
```

### Numbers and dates depend on the culture

`"1.5"` is one and a half in the United States and not a number in Germany. A test that
parses or formats a number, a date or money passes on one machine and fails on another
unless it sets the culture. A small helper does it for the length of a test:

```csharp
public sealed class CultureScope : IDisposable
{
    private readonly CultureInfo _before;

    public CultureScope(string name = "en-US")
    {
        _before = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo(name);
    }

    public void Dispose()
    {
        CultureInfo.CurrentCulture = _before;
    }
}
```

```csharp
[Fact]
public void Price_InGermany_UsesACommaAndTheEuro()
{
    using var culture = new CultureScope("de-DE");

    var price = new ViewModelField<decimal>(0m) { TextConverter = new CurrencyTextConverter() };

    price.Text = "25,5";
    price.FormatText();

    Assert.Equal(25.5m, price.Value);
    Assert.Equal("25,50 €", price.Text.Replace('\u00a0', ' '));
}
```

The `Replace` is there because .NET puts a non-breaking space before the euro sign. If a
comparison of formatted text fails and the two strings look the same, that is usually why.

### Errors from outside

For an error the view model adds itself, such as one from a server, have the fake report
the problem and check that the field shows it. The view model calls
`Email.AddError("That email is already registered.")`; the test reads `Email.IsValid` and
`Email.ValidationMessage` as in the samples above.

## Lists

Selecting an item is setting `IsSelected`, which is what a combobox does.

```csharp
[Fact]
public void Country_StartsOnCanadaAndCanBeChanged()
{
    var viewModel = CreateViewModel();

    Assert.Equal("Canada", viewModel.Country.SelectedItem?.Text);

    viewModel.Country.Items[1].IsSelected = true;   // what the combobox does

    Assert.Equal("United States", viewModel.Country.SelectedItem?.Text);
    Assert.False(viewModel.Country.Items[0].IsSelected);
}
```

## Visibility and enabled state

These are plain properties on the field, so a rule such as "the age box is hidden for a
company" is a test that sets up the case and reads `IsVisible`.

```csharp
[Fact]
public void AField_CanBeHiddenAndDisabled()
{
    var viewModel = CreateViewModel();

    viewModel.Age.IsVisible = false;
    viewModel.LastName.IsEnabled = false;

    Assert.False(viewModel.Age.IsVisible);
    Assert.False(viewModel.LastName.IsEnabled);
}
```

## Change notifications

A screen only updates if the view model raises `PropertyChanged`. The fields do that for
you. For a property of your own, subscribe and collect the names:

```csharp
[Fact]
public void FirstName_TellsTheScreenWhenItChanges()
{
    var viewModel = CreateViewModel();
    var changed = new List<string?>();
    viewModel.FirstName.PropertyChanged += (sender, e) => changed.Add(e.PropertyName);

    viewModel.FirstName.Value = "Ada";

    Assert.Contains("Value", changed);
    Assert.Contains("Text", changed);
}
```

## What a view model test does not cover

- **The XAML.** A binding with a misspelled property name still passes these tests. Open
  the screen once, or use the demo applications as a guide.
- **How it looks**: layout, themes, fonts.
- **Platform behavior**, such as the keyboard on a phone.

The library's own controls are tested separately, in `Benday.Presentation.Wpf.UnitTests`
and `Benday.Presentation.Maui.UnitTests`, so you do not need to test that a `TextboxField`
shows its field's message.
