# Getting started

Benday.Presentation is a small MVVM toolkit for WPF and .NET MAUI. You write a screen's
behavior once, in a view model on plain .NET, and bind the same view model to a WPF
window or a .NET MAUI page. Because the view model needs no UI framework, a unit test can
drive it with no window and no device.

This page builds one screen, shows it in both frameworks, and tests it. Every sample is
also a unit test in the repository (`DocsSamplesFixture`), so the code compiles as shown.

## The idea: one object per field

The usual MVVM sample has one property per control and leaves the rest to you:

```csharp
public string FirstName { get; set; }
public bool IsFirstNameVisible { get; set; }
public bool IsFirstNameEnabled { get; set; }
public bool IsFirstNameValid { get; set; }
public string FirstNameValidationMessage { get; set; }
```

Here a field is one object that carries all of it, and a control binds to the whole
object:

```csharp
public ViewModelField<string> FirstName { get; }
```

```xml
<controls:TextboxField DataContext="{Binding FirstName}" />
```

A combobox or a listbox is one object too: it holds the options and the selection.

## Install

There are four packages. Pick by the kind of project:

| Project | Packages |
| --- | --- |
| A WPF application | `Benday.Presentation.Wpf` |
| A .NET MAUI application | `Benday.Presentation` and `Benday.Presentation.Controls` |
| A class library of view models, or a test project | `Benday.Presentation.Core` |

```bash
dotnet add package Benday.Presentation.Wpf
```

The .NET MAUI packages run on Windows, macOS, iOS (iPhone and iPad) and Android. The UI
packages bring Core in. The namespace for the view model types is
`Benday.Presentation` in every case. They target .NET 10 and .NET 11.

A layout that works well: put the view models in a class library that references only
`Benday.Presentation.Core`, and reference that library from the application and from the
test project.

## Write the view model

This one has two text fields, a number, a list and a Save command.

```csharp
using Benday.Presentation;

public interface IPersonService
{
    Task SaveAsync(string firstName, string lastName, int age, string country);
}

public class PersonViewModel : MessagingViewModelBase
{
    private readonly IPersonService _service;

    public PersonViewModel(IMessageManager messages, IPersonService service) : base(messages)
    {
        _service = service;

        FirstName = new ViewModelField<string>(string.Empty) { LabelText = "First name" }
            .ValidateWith(value => !string.IsNullOrWhiteSpace(value), "{0} is required.");

        LastName = new ViewModelField<string>(string.Empty) { LabelText = "Last name" }
            .ValidateWith(value => !string.IsNullOrWhiteSpace(value), "{0} is required.");

        Age = new ViewModelField<int>(0) { LabelText = "Age" }
            .ValidateRange(0, 120);

        Country = new SingleSelectListViewModel(new[]
        {
            new SelectableItem(true, "Canada"),
            new SelectableItem(false, "United States")
        })
        {
            LabelText = "Country"
        };

        SaveCommand = new ExceptionHandlingAsyncRelayCommand(Messages, SaveAsync);
    }

    public ViewModelField<string> FirstName { get; }
    public ViewModelField<string> LastName { get; }
    public ViewModelField<int> Age { get; }
    public SingleSelectListViewModel Country { get; }

    public ExceptionHandlingAsyncRelayCommand SaveCommand { get; }

    private async Task SaveAsync()
    {
        var fields = new IValidatableField[] { FirstName, LastName, Age };

        // run every field's rules, so every field shows its messages
        var results = fields.Select(field => field.Validate()).ToList();

        if (results.Contains(false))
        {
            return;
        }

        // an exception here is caught by the command and shown to the user
        await _service.SaveAsync(
            FirstName.Value, LastName.Value, Age.Value, Country.SelectedItem?.Text ?? string.Empty);

        await Messages.ShowMessage("Saved.", "Person");
    }
}
```

What each piece does:

- **`ViewModelField<T>`** holds a field's value with its label, visibility, enabled state
  and validation messages. The constructor argument is the starting value, not the label.
- **`ValidateWith` and `ValidateRange`** add rules. `{0}` in a message is the field's label.
  See [Validation and typed input](validation.md).
- **`SingleSelectListViewModel`** holds a list's options and its selection. See
  [Lists](lists.md).
- **`MessagingViewModelBase`** gives the view model `Messages`, an `IMessageManager`, for
  showing a message box without touching the UI.
- **`ExceptionHandlingAsyncRelayCommand`** runs the method, cannot run again while it is
  running, and shows any exception through `Messages`.

## Show it in WPF

```xml
<Window
    xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    xmlns:controls="clr-namespace:Benday.Presentation.Wpf.Controls;assembly=Benday.Presentation.Wpf"
    x:Class="MyApp.MainWindow">

    <StackPanel Margin="16">
        <controls:TextboxField DataContext="{Binding FirstName}" />
        <controls:TextboxField DataContext="{Binding LastName}" />
        <controls:TextboxField DataContext="{Binding Age}" />
        <controls:ComboboxField DataContext="{Binding Country}" />
        <Button Content="Save" Command="{Binding SaveCommand}" />
    </StackPanel>

</Window>
```

```csharp
public MainWindow()
{
    InitializeComponent();

    DataContext = new PersonViewModel(
        new Benday.Presentation.Wpf.MessageBoxMessageManager(),
        new PersonService());
}
```

Nothing is needed in App.xaml. The controls load their own styles.

## Show it in .NET MAUI

```xml
<ContentPage
    xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
    xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
    xmlns:controls="clr-namespace:Benday.Presentation.Controls;assembly=Benday.Presentation.Controls"
    x:Class="MyApp.MainPage">

    <VerticalStackLayout Padding="16" Spacing="8">
        <controls:TextboxField BindingContext="{Binding FirstName}" />
        <controls:TextboxField BindingContext="{Binding LastName}" />
        <controls:TextboxField BindingContext="{Binding Age}" />
        <controls:ComboboxField BindingContext="{Binding Country}" />
        <Button Text="Save" Command="{Binding SaveCommand}" />
    </VerticalStackLayout>

</ContentPage>
```

```csharp
public MainPage()
{
    InitializeComponent();

    BindingContext = new PersonViewModel(
        new Benday.Presentation.MessageBoxMessageManager(),
        new PersonService());
}
```

In `MauiProgram.cs`, call `UseBendayPresentation()` after `UseMauiApp<App>()`. It loads the
light and dark themes, the field styles and the value converters.

```csharp
builder
    .UseMauiApp<App>()
    .UseBendayPresentation();
```

## What the controls do for you

Each control reads everything from its field:

| The field's | The control |
| --- | --- |
| `LabelText` | shows it above the field. A `LabelText` set on the control wins |
| `Text` (or `Items` for a list) | shows it, and writes back what the user types or picks |
| `IsVisible` | hides when it is false |
| `IsEnabled` | disables when it is false |
| `IsValid` and `ValidationMessage` | shows the message while the field is not valid |

So hiding a field, or showing an error on it, is one line in the view model:

```csharp
Age.IsVisible = false;
LastName.IsEnabled = false;
```

There are five controls, the same in both frameworks: `TextboxField`, `TextEditorField`
(several lines), `ComboboxField`, `ListboxField` and `LabelField` (read-only).

## Test it

The view model is plain .NET, so a test needs two small fakes and nothing else:

```csharp
[Fact]
public async Task Save_WithNoFirstName_ShowsTheMessageAndDoesNotSave()
{
    var messages = new FakeMessageManager();
    var service = new FakePersonService();
    var viewModel = new PersonViewModel(messages, service);
    viewModel.LastName.Value = "Lovelace";

    await viewModel.SaveCommand.ExecuteAsync(null);

    Assert.False(viewModel.FirstName.IsValid);
    Assert.Equal("First name is required.", viewModel.FirstName.ValidationMessage);
    Assert.Empty(service.Saved);
}
```

[Testing your view models](testing.md) has the fakes and a test for each kind of behavior.

## Where to go next

- [Validation and typed input](validation.md): rules, messages, money, dates, your own types.
- [Lists](lists.md): comboboxes and listboxes, one selection or several.
- [Testing your view models](testing.md).
- The API reference, in the menu above.
- The [demo applications](https://github.com/benday-inc/mvvm-presentation#demo-applications)
  show every control in WPF and in .NET MAUI over one shared view model.
