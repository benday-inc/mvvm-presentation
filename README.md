# Benday.Presentation

MVVM view models and controls for unit testable WPF and .NET MAUI applications.
The .NET MAUI controls run on Windows, macOS, iOS, iPad and Android.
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

**To make it easy to really do the view model pattern.**

MVVM is simple to describe and hard to keep doing. Every screen starts with good intentions,
and then a click handler is quicker than a command, a field needs four more properties, a
message box has to be shown from somewhere, and the logic ends up in the code-behind where
nothing can test it. This library takes away the reasons to give up, one at a time.

```csharp
// one object: the value, label, visibility, enabled state, validation rules and messages
public ViewModelField<string> FirstName { get; } = new(string.Empty);
```

```xml
<!-- one binding -->
<controls:TextboxField LabelText="First Name" DataContext="{Binding FirstName}" />
```

Two goals drive the design, and nine more things follow from them.

1. **Unit testable WPF and .NET MAUI applications.** The view models are plain .NET, so a
   test drives a screen's whole behavior with no window, no device and no UI thread.
2. **A fix for primitive obsession in view models.** A field is one object, not a `string`
   plus four loose properties for visible, enabled, valid and the message. A list is one
   object that holds the options and the selection.
3. **Simple bindings.** One binding per control, to the whole field.
4. **Logic stays out of the code-behind.** The more code in the code-behind, the harder an
   application is to test and maintain. We wanted to make `ICommand` easy to use, because
   commands are the number one reason logic shows up there.
5. **Change notification you do not have to write.** The fields and lists raise
   `PropertyChanged` themselves; `ViewModelBase` gives one reliable pattern for the rest.
6. **Events that keep logic in the view model.** "When this changes, do that" is an event on
   the field or list, not a handler in the view.
7. **What the user types is checked, not trusted.** A text box hands back a string. The
   field turns it into the `int`, `decimal` or date you asked for, and says so when it
   cannot, where "7abc" used to become `0`.
8. **The awkward parts are done for you.** Commands that catch an exception and show it to
   the user, and message boxes shown from a view model.
9. **The controls are a standard way to show a field.** The label, visibility, enabled
   state, validation and its messages, and single selection for lists, the same in WPF and
   in .NET MAUI.
10. **One view model, two UI frameworks.** A desktop application and a phone application
    share the view models and their tests.
11. **No framework to buy into.** WPF and .NET MAUI run on `INotifyPropertyChanged`. We
    didn't want to add a bunch of custom stuff. You can use our controls or use someone
    else's. It's all the same `INotifyPropertyChanged`.

**[Why this exists, in full](docfx_project/articles/why.md)** has the reasoning and the code
behind each of these.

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

The .NET MAUI packages run on **Windows, macOS, iOS (iPhone and iPad) and Android**.
The WPF package runs on Windows.

| | Windows | macOS | iOS and iPadOS | Android |
|---|---|---|---|---|
| **.NET MAUI** (Benday.Presentation, Benday.Presentation.Controls) | 10 version 1809 or later | 13.1 or later (Mac Catalyst) | 16.1 or later | 7.0 (API 24) or later |
| **WPF** (Benday.Presentation.Wpf) | yes | | | |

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

### Known issue (with imminent fix): ComboboxField on .NET MAUI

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
- [Why this exists](docfx_project/articles/why.md): the eleven reasons, with code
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

## More from Benday

And by the way, if this is useful, there is a whole family of these. If you are looking
for good patterns for the service layer, repositories and adapters; if you are doing EF
Core, Cosmos DB or Azure Storage; if you need a way to attach blobs to your domain model
objects; if you need passkeys and ASP.NET Core Identity on Cosmos DB; or if you want helpful
xunit asserts and test data generation: we've got those too.

| If you need | Look at |
| --- | --- |
| The repository, adapter and service layer patterns on Entity Framework Core | [Benday.EfCore](https://github.com/benday-inc/Benday.EfCore) |
| The domain model and repository patterns on Azure Cosmos DB, with hierarchical partition keys | [Benday.CosmosDb](https://github.com/benday-inc/Benday.CosmosDb) |
| ASP.NET Core Identity on Cosmos DB, with passkeys | [Benday.Identity.CosmosDb](https://www.nuget.org/packages/Benday.Identity.CosmosDb/) |
| Blobs, tables and queues in Azure Storage, and blobs attached to your domain model objects | [Benday.AzureStorage](https://github.com/benday-inc/Benday.AzureStorage) |
| Domain model base classes, searching and paging | [Benday.Common](https://github.com/benday-inc/Benday.Common) |
| xunit asserts that say what went wrong, and test data generation | [Benday.Common.Testing](https://www.nuget.org/packages/Benday.Common.Testing/) |
| Command-line utilities with typed, validated arguments | [Benday.CommandsFramework](https://github.com/benday-inc/Benday.CommandsFramework) |

Want to learn what an aggregate root is, and how to model one? That is in the book:
[*Azure Cosmos DB for .NET Developers*](https://a.co/d/0dYOd6D8).

## License

MIT License - see [LICENSE](LICENSE) for details.
