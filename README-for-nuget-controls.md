# Benday.Presentation.Controls - MAUI MVVM Controls

Ready-to-use .NET MAUI controls for MVVM apps. Bind entire ViewModelField objects for automatic label, validation, and visibility support.

[![NuGet](https://img.shields.io/nuget/v/Benday.Presentation.Controls.svg)](https://www.nuget.org/packages/Benday.Presentation.Controls/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/Benday.Presentation.Controls.svg)](https://www.nuget.org/packages/Benday.Presentation.Controls/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)

Written by Benjamin Day
Pluralsight Author | Microsoft MVP | Scrum.org Professional Scrum Trainer
https://www.benday.com
https://www.slidespeaker.ai
info@benday.com
YouTube: https://www.youtube.com/@_benday

## Available Controls

- **TextboxField** - Text input with label and validation
- **ComboboxField** - Dropdown selection bound to SelectableCollectionViewModel
- **ListboxField** - List selection with single or multi-select support
- **LabelField** - Display-only field with consistent styling

## Suggestions, Problems, or Bugs?

*Got ideas for features you'd like to see? Found a bug? Let us know by submitting an issue https://github.com/benday-inc/mvvm-presentation/issues*. *Want to contribute? Submit a pull request.*

## Installing

```bash
dotnet add package Benday.Presentation.Controls
```

## Quick Start

```xml
<!-- In your XAML -->
<controls:TextboxField BindingContext="{Binding FirstName}" />
<controls:TextboxField BindingContext="{Binding LastName}" />
<controls:ComboboxField BindingContext="{Binding Country}" />
```

```csharp
// In your ViewModel
public ViewModelField<string> FirstName { get; } = new("First Name");
public ViewModelField<string> LastName { get; } = new("Last Name");
public SingleSelectListViewModel Country { get; } = new();
```

The controls automatically handle:
- Displaying the field label
- Showing/hiding based on `IsVisible`
- Enabling/disabling based on `IsEnabled`
- Displaying validation messages when `IsValid` is false

## Documentation

Full documentation: https://benday-inc.github.io/mvvm-presentation/

## Related Packages

- **[Benday.Presentation](https://www.nuget.org/packages/Benday.Presentation/)** - Core MVVM toolkit (required dependency)
