# Why this exists

**To make it easy to really do the view model pattern.**

MVVM is simple to describe and hard to keep doing. Every screen starts with good intentions,
and then a click handler is quicker than a command, a field needs four more properties, a
message box has to be shown from somewhere, and the logic ends up in the code-behind where
nothing can test it. This library takes away the reasons to give up, one at a time.

Two goals drive the design, and nine more things follow from them.

## 1. Unit testable WPF and .NET MAUI applications

The view models are plain .NET classes with no reference to either UI framework. What a screen
does goes through its view model, including the parts that usually leak into code-behind:
showing a message box (`IMessageManager`) and handling an exception thrown by a command
(`ExceptionHandlingRelayCommand`). A unit test can drive a screen's whole behavior with no
window, no device and no UI thread.

## 2. A fix for primitive obsession in view models

Primitive obsession is the anti-pattern where every property ends up as a `string`, `int` or
`bool`. Most MVVM samples work this way: one primitive property per control, holding the value
and nothing else.

A real form has more concerns than the value. For every field, the screen needs to know whether
it is visible, whether it is enabled, whether it is valid, and what the validation message is.
With primitives, each of those is one more loose property, tied to the others only by its name,
and one more binding in the XAML:

```csharp
public string FirstName { get; set; }
public bool IsFirstNameVisible { get; set; }
public bool IsFirstNameEnabled { get; set; }
public bool IsFirstNameValid { get; set; }
public string FirstNameValidationMessage { get; set; }
```

Lists are worse. A combobox or listbox needs the available options and the selection, single or
multiple, and with primitives those live in separate properties that nothing keeps consistent.

Here each of those is one object:

```csharp
// the value, visibility, enabled state, validity and validation message of one field
public ViewModelField<string> FirstName { get; } = new(string.Empty);

// the available options and the selection, kept in step
public SingleSelectListViewModel Country { get; } = new(new[]
{
    new SelectableItem(true, "United States"),
    new SelectableItem(false, "Canada"),
});
```

- **`ViewModelField<T>`** packages a field's `Value` with its label, `IsVisible`, `IsEnabled`,
  `IsValid`, `ValidationMessage` and its validation rules.
- **`SelectableCollectionViewModel<T>`**, `SingleSelectListViewModel` and
  `MultiSelectListViewModel` package the list of options with the selection, single or multiple.

The two goals support each other: because a field's concerns live in one object on the view
model, a test can assert on all of them.

```csharp
viewModel.FirstName.Value = string.Empty;

viewModel.SaveCommand.Execute(null);

AssertThat.IsFalse(viewModel.FirstName.IsValid, "An empty first name should be invalid.");
AssertThat.AreEqual("First name is required.", viewModel.FirstName.ValidationMessage, "Wrong validation message.");
```

## 3. Simple bindings

A control binds to the whole field with one binding. Without that, one field is a block of
XAML with a binding and a converter for each concern:

```xml
<!-- one field, with loose properties -->
<TextBlock Text="First Name"
           Visibility="{Binding IsFirstNameVisible, Converter={StaticResource BoolToVisibility}}" />
<TextBlock Text="{Binding FirstNameValidationMessage}"
           Visibility="{Binding IsFirstNameValid, Converter={StaticResource InvertedBoolToVisibility}}" />
<TextBox Text="{Binding FirstName, Mode=TwoWay, UpdateSourceTrigger=PropertyChanged}"
         IsEnabled="{Binding IsFirstNameEnabled}"
         Visibility="{Binding IsFirstNameVisible, Converter={StaticResource BoolToVisibility}}" />

<!-- the same field, with this library -->
<controls:TextboxField LabelText="First Name" DataContext="{Binding FirstName}" />
```

## 4. Logic stays out of the code-behind

The more code there is in the code-behind, the harder an application is to test and to
maintain. Logic in a code-behind can only be tested by running the application; logic in a
view model is tested in milliseconds.

We wanted to make `ICommand` easy to use, because commands are the number one reason logic
shows up in a code-behind. When wiring up a command is more work than writing a click
handler, the click handler wins, and the logic goes with it. Here a command is one line in
the view model, bound with one attribute in the XAML:

```csharp
SaveCommand = new ExceptionHandlingAsyncRelayCommand(Messages, SaveAsync);
```

```xml
<Button Content="Save" Command="{Binding SaveCommand}" />
```

With that, everything a screen decides is in the view model: what is visible, what is
enabled, what is valid, what Save does, what the user is told. The code-behind is left with
creating the view model.

## 5. Change notification you do not have to write

A screen only updates when the view model raises `PropertyChanged`, and hand-written
notification is where MVVM code goes wrong quietly: a setter that forgets to raise it, or a
property name in a string that no longer matches.

Here the fields and lists raise it themselves, for the value, the text, the label,
visibility, enabled state, validity, the messages and the selection. A view model made of
fields usually has no notification code at all, because its properties are objects that
never get replaced:

```csharp
public ViewModelField<string> FirstName { get; }   // no setter, nothing to raise
```

For a property of your own, `ViewModelBase` gives every view model the same one-line pattern:
`RaisePropertyChanged(nameof(Total))`.

## 6. Events that keep logic in the view model

"When this changes, do that" is the other thing that drifts into a code-behind, as a
`TextChanged` or `SelectionChanged` handler. The fields and lists raise their own events, so
the reaction is written in the view model, next to the data, where a test can reach it:

```csharp
// a field: recalculate when the quantity changes
Quantity.OnValueChanged += (sender, e) => Total.Value = Quantity.Value * UnitPrice.Value;

// a list: load the details when a customer is picked
Customers.OnItemSelected += (sender, e) => LoadOrdersFor(e.SelectedItem);

// a list: refuse to leave a customer that has unsaved changes
Customers.BeforeSetSelectedItem = (sender, customer) => HasUnsavedChanges == false;
```

## 7. What the user types is checked, not trusted

Do you know what's hard? In WPF and .NET MAUI, and in pretty much every UI technology, what
comes back from a text box is a string. Your view model wants an `int`, a `decimal` or a
date. So you have to worry about converting data types, or hope that they just work.

Hoping is how "7abc" in an age box becomes `0` and gets saved.

Here the field does the conversion and owns the result. The control hands it the text; the
field turns it into the type you asked for, in the user's culture.

```csharp
public ViewModelField<int> Age { get; } = new(0);
public ViewModelField<decimal> Price { get; } = new(0m) { TextConverter = new CurrencyTextConverter() };
public ViewModelField<DateOnly> StartDate { get; } = new();
```

- Text that converts sets `Value`, already typed. No parsing in your Save method.
- Text that does not convert leaves `Value` at the last good value, makes the field not
  valid, and shows a message such as "Enter a whole number."
- Numbers, money, dates, times and their nullable forms work out of the box. For a type of
  your own, write one small converter.

See [Validation and typed input](validation.md).

## 8. The awkward parts are done for you

Two things that usually pull code into the view, or get copied from screen to screen:

- **Exceptions in commands.** `ExceptionHandlingRelayCommand` and
  `ExceptionHandlingAsyncRelayCommand` catch an exception and show it to the user. No
  `try`/`catch` in every command, and no unhandled exception closing the application. The
  async command also reports that it cannot run while it is still running.
- **Message boxes.** A view model shows one through `IMessageManager`. The WPF and .NET MAUI
  packages each bring an implementation, and a test passes a fake and checks what was shown.

```csharp
private async Task SaveAsync()
{
    await _service.SaveAsync(FirstName.Value);          // if this throws, the user is told
    await Messages.ShowMessage("Saved.", "Person");     // a message box, from the view model
}
```

## 9. The controls are a standard way to show a field

`TextboxField`, `TextEditorField`, `ComboboxField`, `ListboxField` and `LabelField` look and
behave the same in WPF and in .NET MAUI, and each one handles, with no extra XAML:

- the label
- visibility and enabled state
- validation: the field's rules, an error for text that is not a valid value, and the
  messages for both
- for a list, the options and a single selection that stays in step with the view model

The view models also support selecting several items (`MultiSelectListViewModel`, or
`AllowMultipleSelections` on a `SelectableCollectionViewModel<T>`). The list controls in this
library select one item at a time, and the demos do not show multiple selection; bind the
items to check boxes of your own for that. See the
[lists guide](lists.md).

## 10. One view model, two UI frameworks

The view models reference neither WPF nor .NET MAUI, so the same class drives a WPF window
and a .NET MAUI page. A team with a desktop application and a phone application shares the
view models and their tests, and writes only the XAML twice. Both demo applications in this
repository run on one `MainPageViewModel`.

## 11. No framework to buy into

WPF and .NET MAUI run on `INotifyPropertyChanged`. We didn't want to add a bunch of custom
stuff on top of it. You can use our controls or use someone else's. It's all the same
`INotifyPropertyChanged`.

So you can adopt this one field at a time:

- **A field works inside any class.** There is no base class you have to inherit;
  `ViewModelBase` and `MessagingViewModelBase` are there if you want them. It sits beside
  CommunityToolkit.Mvvm, Prism or your own base class.
- **A field works with any control.** A stock `TextBox` binds to it like anything else:

  ```xml
  <TextBox Text="{Binding Age.Text, UpdateSourceTrigger=PropertyChanged}"
           IsEnabled="{Binding Age.IsEnabled}" />
  <TextBlock Text="{Binding Age.ValidationMessage}" />
  ```

- **It can go into one screen of an existing application** and leave the rest alone.

## Where to go next

- [Getting started](intro.md): install, write a view model, show it in WPF and in .NET MAUI, test it.
- [Validation and typed input](validation.md)
- [Lists](lists.md)
- [Testing your view models](testing.md)
