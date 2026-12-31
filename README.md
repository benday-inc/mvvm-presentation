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

| Light | Dark |
|-------|------|
| <img src="./assets/images/demo-maui-macos-light.png" alt="The field controls in the light theme, in the .NET MAUI demo app on macOS" width="420" /> | <img src="./assets/images/demo-maui-macos-dark.png" alt="The field controls in the dark theme, in the .NET MAUI demo app on macOS" width="420" /> |

The .NET MAUI demo app on macOS: every control is bound to one view model object.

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

### What that buys you day to day

**Simple bindings.** A control binds to the whole field with one binding. Without that, one
field is a block of XAML with a binding and a converter for each concern:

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

**Logic stays out of the code-behind.** Everything a screen decides is in the view model:
what is visible, what is enabled, what is valid, what Save does, what the user is told.
The code-behind is left with creating the view model. Logic in a code-behind can only be
tested by running the application; logic in a view model is tested in milliseconds.

**The awkward parts are done for you.** Two things that usually pull code into the view, or
get copied from screen to screen:

- *Exceptions in commands.* `ExceptionHandlingRelayCommand` and
  `ExceptionHandlingAsyncRelayCommand` catch an exception and show it to the user. No
  `try`/`catch` in every command, and no unhandled exception closing the application. The
  async command also reports that it cannot run while it is still running.
- *Message boxes.* A view model shows one through `IMessageManager`. The WPF and .NET MAUI
  packages each bring an implementation, and a test passes a fake and checks what was shown.

```csharp
SaveCommand = new ExceptionHandlingAsyncRelayCommand(Messages, SaveAsync);

private async Task SaveAsync()
{
    await _service.SaveAsync(FirstName.Value);          // if this throws, the user is told
    await Messages.ShowMessage("Saved.", "Person");     // a message box, from the view model
}
```

**The controls are a standard way to show a field.** `TextboxField`, `TextEditorField`,
`ComboboxField`, `ListboxField` and `LabelField` look and behave the same in WPF and in .NET
MAUI, and each one handles, with no extra XAML:

- the label
- visibility and enabled state
- validation: the field's rules, an error for text that is not a valid value, and the
  messages for both
- for a list, the options and a single selection that stays in step with the view model

The view models also support selecting several items (`MultiSelectListViewModel`, or
`AllowMultipleSelections` on a `SelectableCollectionViewModel<T>`). The list controls in this
library select one item at a time, and the demos do not show multiple selection; bind the
items to check boxes of your own for that. See the
[lists guide](docfx_project/articles/lists.md).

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

## What's new in 4.1

- **Typed text input.** A text box bound to a `ViewModelField<int>` used to turn "7abc" into
  `0` without a word. Now the field keeps its last good value, `IsValid` is false and the
  control shows "Enter a whole number." `double`, `decimal`, dates, times and nullable types
  work the same way, in the current culture.
- **Validation rules on the field**: `ValidateWith(...)` takes a function, a
  `System.ComponentModel.DataAnnotations` attribute or your own `IFieldValidator<T>`, and
  `ValidateRange(min, max)` is built in. `Validate()` runs them.
- **A list of messages per field**: `Messages`, `AddError(...)` and `ClearErrors()`. `IsValid`
  and `ValidationMessage` read from the list, and their setters still work.
- **`LabelText` on the view model.** A control shows it unless its own `LabelText` is set, and
  validation messages use it as the field's name.

Nothing in 4.1 breaks 4.0 code. See [Validation and typed input](#validation-and-typed-input).

## What's new in 4.0

- **Light and dark themes for .NET MAUI.** The field controls have a designed look out of the
  box, follow the device's light or dark setting, and can be switched while the app runs.
- **One line of setup for .NET MAUI**: `UseBendayPresentation()` in `MauiProgram.cs`. Nothing
  is needed in App.xaml any more.
- **`ListboxField` on .NET MAUI uses `CollectionView`** in place of the deprecated `ListView`.
- **A `FieldControlBase` for the MAUI controls**, like the WPF one.
- **`SelectableCollectionViewModel<T>` has `IsVisible` and `ValidationMessage`**, so every
  list view model can be hidden and can show a validation message.

See [Upgrading from 3.x](#upgrading-from-3x) for what changes in an existing app.

## Key Features

### Benday.Presentation.Core

- **ViewModelField<T>** - One object per form field: `Value`, `Text`, `LabelText`, `IsVisible`, `IsEnabled`, `IsValid` and `ValidationMessage`, with typed text input and validation rules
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

In `MauiProgram.cs`, call `UseBendayPresentation()` after `UseMauiApp<App>()`. It loads the theme,
the field styles and the value converters; nothing is needed in App.xaml.

```csharp
builder
    .UseMauiApp<App>()
    .UseBendayPresentation();
```

The controls automatically handle labels, validation messages, visibility, and enabled state.

## Validation and typed input

A field knows its label, parses what the user types, and can check itself.

```csharp
using System.ComponentModel.DataAnnotations;
using Benday.Presentation;

public class SignUpViewModel
{
    public ViewModelField<string> Email { get; } =
        new ViewModelField<string>(string.Empty) { LabelText = "Email" }
            .ValidateWith(new RequiredAttribute())
            .ValidateWith(new EmailAddressAttribute(), "{0} does not look like an email address.");

    public ViewModelField<int> Age { get; } =
        new ViewModelField<int>(0) { LabelText = "Age" }
            .ValidateRange(18, 120, "{0} must be from 18 to 120.");

    public ViewModelField<decimal> Price { get; } =
        new ViewModelField<decimal>(19.99m)
        {
            LabelText = "Price",
            TextConverter = new CurrencyTextConverter()   // "$19.99"
        };

    public bool Save()
    {
        var fields = new IValidatableField[] { Email, Age, Price };

        // run every field's rules, then save only if all of them passed
        var results = fields.Select(field => field.Validate()).ToList();

        return results.All(isValid => isValid);
    }
}
```

```xml
<!-- the label, the text and the messages all come from the field -->
<controls:TextboxField DataContext="{Binding Age}" />
```

- **Typed input.** Letters typed into `Age` do not become `0`. The field keeps its last good
  value, shows "Enter a whole number." and fails `Validate()` until the text is fixed.
- **Rules.** `ValidateWith` takes a function, a `System.ComponentModel.DataAnnotations`
  attribute or your own `IFieldValidator<T>`; `ValidateRange` is built in. `{0}` in a message
  is the field's label.
- **Messages.** `AddError(...)` reports what a rule cannot know, such as "That email is
  already registered." Setting `IsValid` and `ValidationMessage` by hand still works.

**[The validation guide](docfx_project/articles/validation.md)** has a sample for each of
these: nullable fields, money, dates, a converter for your own value object, a validator
class, rules across two fields, and how to unit test a form.

## Themes (.NET MAUI)

The MAUI packages come with a light and a dark theme. By default the controls follow the
device's setting. To choose one, or to switch while the app is running:

```csharp
BendayTheme.Apply(BendayTheme.Dark);    // or BendayTheme.Light
BendayTheme.Apply(BendayTheme.System);  // follow the device again
```

To change the look, define a resource with the same key in your application's resources; the
application's value wins. The colors are roles such as `BendayTextColor`,
`BendayFieldBackgroundColor` and `BendayPrimaryButtonBackgroundColor`, the sizes are tokens such
as `DefaultFieldControlHeight`, and the styles are `FieldLabelStyle`, `FieldErrorStyle`,
`FieldTextboxStyle`, `FieldTextEditorStyle`, `FieldPickerStyle` and `FieldValueLabelStyle`.
`BendayPageStyle` and `BendayPrimaryButtonStyle` are there for your own pages and buttons.

The WPF package does not have themes yet. Its look is restyled through the `Field*Style` keys.

## Upgrading from 3.x

Version 4.0 changes how the .NET MAUI controls look and how they are built. The view models
and the WPF package have no breaking changes.

- **The default look is new.** Colors, spacing and the field height (44, was 32) come from the
  theme. An app that defined its own `Field*Style` keys keeps them.
- **App.xaml no longer needs to merge `Styles/Styles.xaml`** or declare
  `NotVisibilityValueConverterInstance`. An App.xaml that still does keeps working. Add
  `UseBendayPresentation()` to `MauiProgram.cs`.
- **`ListboxField` is a `CollectionView`.** It sizes to its rows and no longer scrolls inside a
  fixed box, so give the field a `HeightRequest` for a long list. Code that reached into the
  control for its `ListView` needs changing.
- **The MAUI controls derive from `FieldControlBase`.** `LabelTextProperty` is declared there, so
  an assembly compiled against 3.x that used a control's `LabelTextProperty` field needs
  recompiling. XAML and the `LabelText` property are unchanged.
- **A disabled field is dimmed** and keeps its colors, in place of the platform's disabled gray.
- **`SingleSelectListViewModel.IsVisible` and `ValidationMessage` moved to its base class**,
  `SelectableCollectionViewModel<T>`. Source code is unaffected.

## Documentation

The guides, each with samples that are also unit tests in this repository:

- [Getting started](docfx_project/articles/intro.md): install, write a view model, show it in WPF and in .NET MAUI, test it
- [Validation and typed input](docfx_project/articles/validation.md)
- [Lists](docfx_project/articles/lists.md)
- [Testing your view models](docfx_project/articles/testing.md)

The same guides and the API reference are at https://benday-inc.github.io/mvvm-presentation/

## Demo Applications

Two demo apps show every control over the same `MainPageViewModel` (in **Benday.Presentation.DemoApp.Api**, a plain .NET project):

- **Benday.Presentation.Wpf.DemoApp** - WPF. `dotnet run --project Benday.Presentation.Wpf.DemoApp`
- **Benday.Presentation.DemoApp** - .NET MAUI 11, on iOS, Android, Mac Catalyst and Windows.
  The screenshots on this page are this app.

| iOS, light | iOS, dark | Android |
|------------|-----------|---------|
| <img src="./assets/images/demo-maui-ios-light.png" alt="The MAUI demo app on iOS in the light theme" width="240" /> | <img src="./assets/images/demo-maui-ios-dark.png" alt="The MAUI demo app on iOS in the dark theme" width="240" /> | <img src="./assets/images/demo-maui-android-light.png" alt="The MAUI demo app on Android in the light theme" width="240" /> |

On Windows, the same view model in the .NET MAUI demo and in the WPF demo:

| .NET MAUI, light | .NET MAUI, dark | WPF |
|------------------|-----------------|-----|
| <img src="./assets/images/demo-maui-windows-light.png" alt="The MAUI demo app on Windows in the light theme" width="280" /> | <img src="./assets/images/demo-maui-windows-dark.png" alt="The MAUI demo app on Windows in the dark theme" width="280" /> | <img src="./assets/images/demo-wpf-windows.png" alt="The WPF demo app on Windows" width="280" /> |

## Core Classes

| Class | Purpose |
|-------|---------|
| `ViewModelBase` | Base class with `INotifyPropertyChanged` implementation and `DebuggingTag` |
| `ViewModelField<T>` | Wraps a field value with `Value`, `Text`, `LabelText`, `IsVisible`, `IsEnabled`, `IsValid`, `ValidationMessage`, `Messages` and validation rules |
| `IFieldTextConverter<T>`, `ParsableTextConverter<T>`, `CurrencyTextConverter` | Turn a field's value into text and back |
| `IFieldValidator<T>`, `IValidatableField` | A reusable validation rule; a field that can validate itself |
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
