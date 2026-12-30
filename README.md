# Benday.Presentation

MVVM view models and controls for unit testable WPF and .NET MAUI applications.
Each form field and each list is one view model object, not a handful of loose `string`, `int` and `bool` properties.
Write the view models once, on plain .NET, and put either UI on top.

[![NuGet](https://img.shields.io/nuget/v/Benday.Presentation.svg)](https://www.nuget.org/packages/Benday.Presentation/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/Benday.Presentation.svg)](https://www.nuget.org/packages/Benday.Presentation/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)

Written by Benjamin Day  
Pluralsight Author | Microsoft MVP  
https://www.benday.com  
https://www.honestcheetah.com  
info@benday.com  
YouTube: https://www.youtube.com/@_benday  

> 📖 **New book:** [*Azure Cosmos DB for .NET Developers: From Document Thinking to Production Patterns*](https://a.co/d/0dYOd6D8) — It's the book on Cosmos DB for .NET developers! Document modeling with aggregate roots, hierarchical partition keys, request unit economics, Change Feed patterns, and a complete production case study — all in C# and ASP.NET Core.

## Why this exists

Two goals drive the design.

### 1. Unit testable WPF and .NET MAUI applications

The view models are plain .NET classes with no reference to either UI framework. What a screen
does goes through its view model, including the parts that usually leak into code-behind:
showing a message box (`IMessageManager`) and handling an exception thrown by a command
(`ExceptionHandlingRelayCommand`). A unit test can drive a screen's whole behavior with no
window, no device and no UI thread.

### 2. A fix for primitive obsession in view models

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

- **`ViewModelField<T>`** packages a field's `Value` with `IsVisible`, `IsEnabled`, `IsValid` and
  `ValidationMessage`.
- **`SelectableCollectionViewModel<T>`**, `SingleSelectListViewModel` and
  `MultiSelectListViewModel` package the list of options with the selection, single or multiple.
- **The controls bind to the whole object with one binding** and show the label, the value, the
  validation message, and follow visibility and enabled state.

The two goals support each other: because a field's concerns live in one object on the view
model, a test can assert on all of them.

```csharp
viewModel.FirstName.Value = string.Empty;

viewModel.SaveCommand.Execute(null);

AssertThat.IsFalse(viewModel.FirstName.IsValid, "An empty first name should be invalid.");
AssertThat.AreEqual("First name is required.", viewModel.FirstName.ValidationMessage, "Wrong validation message.");
```

## Packages

| Package | For | What's in it | NuGet |
|---------|-----|--------------|-------|
| **Benday.Presentation.Core** | Any .NET project | The view models, interfaces and commands. No UI framework. | [![NuGet](https://img.shields.io/nuget/v/Benday.Presentation.Core.svg)](https://www.nuget.org/packages/Benday.Presentation.Core/) |
| **Benday.Presentation.Wpf** | WPF | Field controls, value converters, styles, `MessageBoxMessageManager` | [![NuGet](https://img.shields.io/nuget/v/Benday.Presentation.Wpf.svg)](https://www.nuget.org/packages/Benday.Presentation.Wpf/) |
| **Benday.Presentation** | .NET MAUI | Value converters, styles, `MessageBoxMessageManager` | [![NuGet](https://img.shields.io/nuget/v/Benday.Presentation.svg)](https://www.nuget.org/packages/Benday.Presentation/) |
| **Benday.Presentation.Controls** | .NET MAUI | Field controls | [![NuGet](https://img.shields.io/nuget/v/Benday.Presentation.Controls.svg)](https://www.nuget.org/packages/Benday.Presentation.Controls/) |

```
Benday.Presentation.Core          (net10.0, net11.0)
├── Benday.Presentation.Wpf       (net10.0-windows, net11.0-windows)
└── Benday.Presentation           (.NET MAUI 10 and 11)
    └── Benday.Presentation.Controls
```

Up to version 2.1 the view models lived in Benday.Presentation, which required MAUI. In 3.0 they
moved to Benday.Presentation.Core. The namespace is still `Benday.Presentation` and the MAUI
package forwards the moved types, so existing MAUI code keeps working.

## Key Features

### Benday.Presentation.Core

- **ViewModelField<T>** - One object per form field: `Value`, `IsVisible`, `IsEnabled`, `IsValid` and `ValidationMessage`
- **SelectableCollectionViewModel<T>** - Observable collections with automatic selection tracking (single or multi-select), drag-and-drop reordering via `Move()`, and selection interception via `BeforeSetSelectedItem`
- **FilterableListViewModel<T>** - A selectable collection with a `Filter` text property
- **MessagingViewModelBase / IMessageManager** - Display message boxes and dialogs from your ViewModels
- **ExceptionHandlingRelayCommand / ExceptionHandlingAsyncRelayCommand** - Commands that catch and display exceptions automatically

### The controls (Benday.Presentation.Wpf and Benday.Presentation.Controls)

- **TextboxField** - Text input with label and validation
- **TextEditorField** - Multi-line text input
- **ComboboxField** - Dropdown selection bound to SelectableCollectionViewModel
- **ListboxField** - List selection bound to SelectableCollectionViewModel
- **LabelField** - Display-only field with consistent styling

Both UI packages also have value converters (including `VisibleIfNullValueConverter` and
`VisibleIfNotNullValueConverter`) and an `IMessageManager` that shows a native message box.

### Known issue: ComboboxField on .NET MAUI

The MAUI `ComboboxField` (Benday.Presentation.Controls) wraps the stock MAUI `Picker`. If the field is
re-bound to a different view model (a master/detail page, a recycled list row), the `Picker`
writes a selection into the wrong view model, and a view model ends up with the wrong item
selected or with no selection. This is
[dotnet/maui#41308](https://github.com/dotnet/maui/issues/41308). It reproduces on
Microsoft.Maui.Controls 10.x (tested on 10.0.20 and 10.0.130) and on 11.0.0 through 11.0.20. A fix
is merged upstream on the `net11` branch
([dotnet/maui#42431](https://github.com/dotnet/maui/pull/42431)) but is not in a released package
yet. A `ComboboxField` whose `BindingContext` is set once is not affected.

[MauiPickerBug](https://github.com/benday-inc/MauiPickerBug) has a stand-alone repro of the
`Picker` bug and a `CustomPicker` control that avoids it.
The WPF `ComboboxField` uses WPF's `ComboBox` and is not involved.

## Suggestions, Problems, or Bugs?

*Got ideas for features you'd like to see? Found a bug? Let us know by submitting an issue https://github.com/benday-inc/mvvm-presentation/issues*. *Want to contribute? Submit a pull request.*

## Installing

```bash
# WPF
dotnet add package Benday.Presentation.Wpf

# .NET MAUI
dotnet add package Benday.Presentation
dotnet add package Benday.Presentation.Controls

# a view model or test project with no UI
dotnet add package Benday.Presentation.Core
```

## Quick Start

### ViewModel (the same for WPF and MAUI)

```csharp
using Benday.Presentation;

public class PersonViewModel : MessagingViewModelBase
{
    public PersonViewModel(IMessageManager messages) : base(messages)
    {
        SaveCommand = new ExceptionHandlingAsyncRelayCommand(Messages, SaveAsync);
    }

    public ViewModelField<string> FirstName { get; } = new(string.Empty);
    public ViewModelField<string> LastName { get; } = new(string.Empty);
    public SingleSelectListViewModel Country { get; } = new(new[]
    {
        new SelectableItem(true, "Canada"),
        new SelectableItem(false, "United States")
    });

    public ExceptionHandlingAsyncRelayCommand SaveCommand { get; }

    private async Task SaveAsync()
    {
        FirstName.IsValid = !string.IsNullOrEmpty(FirstName.Value);
        FirstName.ValidationMessage = FirstName.IsValid ? "" : "First name is required";

        if (FirstName.IsValid)
        {
            await Task.Delay(500); // save somewhere; an exception here is shown to the user
        }
    }
}
```

### WPF XAML

```xml
<Window xmlns:controls="clr-namespace:Benday.Presentation.Wpf.Controls;assembly=Benday.Presentation.Wpf">

    <StackPanel>
        <controls:TextboxField LabelText="First Name" DataContext="{Binding FirstName}" />
        <controls:TextboxField LabelText="Last Name" DataContext="{Binding LastName}" />
        <controls:ComboboxField LabelText="Country" DataContext="{Binding Country}" />
        <Button Content="Save" Command="{Binding SaveCommand}" />
    </StackPanel>

</Window>
```

Set the window's `DataContext` to `new PersonViewModel(new Benday.Presentation.Wpf.MessageBoxMessageManager())`.
The controls need no styles or converters in App.xaml.

### MAUI XAML

```xml
<ContentPage xmlns:controls="clr-namespace:Benday.Presentation.Controls;assembly=Benday.Presentation.Controls">

    <VerticalStackLayout>
        <controls:TextboxField LabelText="First Name" BindingContext="{Binding FirstName}" />
        <controls:TextboxField LabelText="Last Name" BindingContext="{Binding LastName}" />
        <controls:ComboboxField LabelText="Country" BindingContext="{Binding Country}" />
        <Button Text="Save" Command="{Binding SaveCommand}" />
    </VerticalStackLayout>

</ContentPage>
```

Set the page's `BindingContext` to `new PersonViewModel(new Benday.Presentation.MessageBoxMessageManager())`.
In MAUI, App.xaml has to merge `Styles/Styles.xaml` from Benday.Presentation and declare
`NotVisibilityValueConverterInstance`; see `Benday.Presentation.DemoApp/App.xaml`.

The controls automatically handle labels, validation messages, visibility, and enabled state.

## Documentation

Full documentation: https://benday-inc.github.io/mvvm-presentation/

## Demo Applications

Two demo apps show every control over the same `MainPageViewModel` (in **Benday.Presentation.DemoApp.Api**, a plain .NET project):

- **Benday.Presentation.Wpf.DemoApp** - WPF. `dotnet run --project Benday.Presentation.Wpf.DemoApp`
- **Benday.Presentation.DemoApp** - .NET MAUI 11, across platforms:

| iOS | macOS | Windows |
|-----|-------|---------|
| <img src="./assets/images/demo-app-ios.png" alt="iOS" width="200" /> | <img src="./assets/images/demo-app-macos.png" alt="macOS" width="300" /> | <img src="./assets/images/demo-app-windows.png" alt="Windows" width="300" /> |

## Core Classes

| Class | Purpose |
|-------|---------|
| `ViewModelBase` | Base class with `INotifyPropertyChanged` implementation and `DebuggingTag` |
| `ViewModelField<T>` | Wraps a field value with `Value`, `IsVisible`, `IsEnabled`, `IsValid`, `ValidationMessage` |
| `SelectableCollectionViewModel<T>` | Collection with selection tracking, `OnItemSelected` event, `Move()` for reordering, `BeforeSetSelectedItem` for interception |
| `SingleSelectListViewModel` | Specialized collection for dropdown/combobox scenarios |
| `MessagingViewModelBase` | Extends ViewModelBase with `IMessageManager` for dialogs |
| `FilterableListViewModel<T>` | A selectable collection filtered by its `Filter` text |
| `ExceptionHandlingRelayCommand` | Command that catches and displays exceptions; optional `canExecute` |
| `ExceptionHandlingAsyncRelayCommand` | The async version: awaits the action, cannot be re-run while it is running |

## Building

```bash
dotnet build Benday.Presentation-Wpf.slnx     # Core, WPF, WPF demo, all tests (no MAUI workload needed)
dotnet build Benday.Presentation-Maui.slnx    # Core, MAUI packages, MAUI demo (needs the MAUI workload)
dotnet test --solution Benday.Presentation-Wpf.slnx
```

Pull requests and pushes to `master` are built and tested by GitHub Actions
(`.github/workflows/benday-presentation.yml`); a push to `master` also publishes
any package version that is not on nuget.org yet.

## License

MIT License - see [LICENSE](LICENSE) for details.
