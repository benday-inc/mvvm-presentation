# Benday.Presentation & Benday.Presentation.Controls

MVVM toolkit and controls for .NET MAUI that reduce boilerplate and simplify data binding.

[![NuGet](https://img.shields.io/nuget/v/Benday.Presentation.svg)](https://www.nuget.org/packages/Benday.Presentation/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/Benday.Presentation.svg)](https://www.nuget.org/packages/Benday.Presentation/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)

Written by Benjamin Day
Pluralsight Author | Microsoft MVP | Scrum.org Professional Scrum Trainer
https://www.benday.com
https://www.slidespeaker.ai
info@benday.com
YouTube: https://www.youtube.com/@_benday

## Packages

| Package | Description | NuGet |
|---------|-------------|-------|
| **Benday.Presentation** | Core MVVM toolkit | [![NuGet](https://img.shields.io/nuget/v/Benday.Presentation.svg)](https://www.nuget.org/packages/Benday.Presentation/) |
| **Benday.Presentation.Controls** | MAUI UI controls | [![NuGet](https://img.shields.io/nuget/v/Benday.Presentation.Controls.svg)](https://www.nuget.org/packages/Benday.Presentation.Controls/) |

## Key Features

### Benday.Presentation

- **ViewModelField<T>** - Wrap form fields with built-in support for labels, validation messages, visibility, and enabled state
- **SelectableCollectionViewModel<T>** - Observable collections with automatic selection tracking (single or multi-select), drag-and-drop reordering via `Move()`, and selection interception via `BeforeSetSelectedItem`
- **MessagingViewModelBase** - Display message boxes and dialogs from your ViewModels
- **ExceptionHandlingRelayCommand** - Commands that catch and display exceptions automatically
- **Value Converters** - Common converters for MAUI data binding including `VisibleIfNullValueConverter` and `VisibleIfNotNullValueConverter`

### Benday.Presentation.Controls

- **TextboxField** - Text input with label and validation
- **ComboboxField** - Dropdown selection bound to SelectableCollectionViewModel
- **ListboxField** - List selection with single or multi-select support
- **LabelField** - Display-only field with consistent styling

## Suggestions, Problems, or Bugs?

*Got ideas for features you'd like to see? Found a bug? Let us know by submitting an issue https://github.com/benday-inc/mvvm-presentation/issues*. *Want to contribute? Submit a pull request.*

## Installing

```bash
dotnet add package Benday.Presentation
dotnet add package Benday.Presentation.Controls
```

## Quick Start

### ViewModel

```csharp
public class PersonViewModel : ViewModelBase
{
    public ViewModelField<string> FirstName { get; } = new("First Name");
    public ViewModelField<string> LastName { get; } = new("Last Name");
    public SingleSelectListViewModel Country { get; } = new();

    public void Validate()
    {
        FirstName.IsValid = !string.IsNullOrEmpty(FirstName.Value);
        FirstName.ValidationMessage = FirstName.IsValid ? "" : "First name is required";
    }
}
```

### XAML

```xml
<ContentPage xmlns:controls="clr-namespace:Benday.Presentation.Controls;assembly=Benday.Presentation.Controls">

    <VerticalStackLayout>
        <controls:TextboxField BindingContext="{Binding FirstName}" />
        <controls:TextboxField BindingContext="{Binding LastName}" />
        <controls:ComboboxField BindingContext="{Binding Country}" />
    </VerticalStackLayout>

</ContentPage>
```

The controls automatically handle labels, validation messages, visibility, and enabled state.

## Documentation

Full documentation: https://benday-inc.github.io/mvvm-presentation/

## Demo Application

The **Benday.Presentation.DemoApp** project demonstrates all features across platforms:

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
| `ExceptionHandlingRelayCommand` | Command that catches and displays exceptions |

## License

MIT License - see [LICENSE](LICENSE) for details.
