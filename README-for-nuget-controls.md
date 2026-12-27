# Benday.Presentation.Controls - MAUI MVVM Controls

Ready-to-use .NET MAUI controls for MVVM apps. Bind entire ViewModelField objects for automatic label, validation, and visibility support.

[![NuGet](https://img.shields.io/nuget/v/Benday.Presentation.Controls.svg)](https://www.nuget.org/packages/Benday.Presentation.Controls/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/Benday.Presentation.Controls.svg)](https://www.nuget.org/packages/Benday.Presentation.Controls/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)

Written by Benjamin Day  
Pluralsight Author | Microsoft MVP  
https://www.benday.com  
https://www.honestcheetah.com  
info@benday.com  
YouTube: https://www.youtube.com/@_benday  

> 📖 **New book:** [*Azure Cosmos DB for .NET Developers: From Document Thinking to Production Patterns*](https://a.co/d/0dYOd6D8) — It's the book on Cosmos DB for .NET developers! Document modeling with aggregate roots, hierarchical partition keys, request unit economics, Change Feed patterns, and a complete production case study — all in C# and ASP.NET Core.

## Available Controls

- **TextboxField** - Text input with label and validation
- **TextEditorField** - Multi-line text input
- **ComboboxField** - Dropdown selection bound to SelectableCollectionViewModel
- **ListboxField** - List selection bound to SelectableCollectionViewModel
- **LabelField** - Display-only field with consistent styling

## Known Issue: ComboboxField and the MAUI Picker

`ComboboxField` wraps the stock MAUI `Picker`. If the field is
re-bound to a different view model (a master/detail page, a recycled list row), the `Picker`
writes a selection into the wrong view model, and a view model ends up with the wrong item
selected or with no selection. This is
[dotnet/maui#41308](https://github.com/dotnet/maui/issues/41308). It reproduces on
Microsoft.Maui.Controls 10.x (tested on 10.0.20 and 10.0.130) and on 11.0.0 through 11.0.20. A fix
is merged upstream on the `net11` branch
([dotnet/maui#42431](https://github.com/dotnet/maui/pull/42431)) but is not in a released package
yet. A `ComboboxField` whose `BindingContext` is set once is not affected.

Until a fixed MAUI ships, a view model can refuse the stray writes. The `Picker` hands it items
that belong to another view model's list, so reject anything that is not in its own `Items`:

```csharp
Country.BeforeSetSelectedItem = (sender, value) => value == null || Country.Items.Contains(value);
```

With that on each list view model, selections survived re-binding on all of the versions above.
[MauiPickerBug](https://github.com/benday-inc/MauiPickerBug) has a stand-alone repro of the
`Picker` bug and a `CustomPicker` control that avoids it.

## Suggestions, Problems, or Bugs?

*Got ideas for features you'd like to see? Found a bug? Let us know by submitting an issue https://github.com/benday-inc/mvvm-presentation/issues*. *Want to contribute? Submit a pull request.*

## Installing

```bash
dotnet add package Benday.Presentation.Controls
```

## Quick Start

```xml
<!-- In your XAML -->
<controls:TextboxField LabelText="First Name" BindingContext="{Binding FirstName}" />
<controls:TextboxField LabelText="Last Name" BindingContext="{Binding LastName}" />
<controls:ComboboxField LabelText="Country" BindingContext="{Binding Country}" />
```

```csharp
// In your ViewModel
public ViewModelField<string> FirstName { get; } = new(string.Empty);
public ViewModelField<string> LastName { get; } = new(string.Empty);
public SingleSelectListViewModel Country { get; } = new(new[]
{
    new SelectableItem(true, "Canada"),
    new SelectableItem(false, "United States")
});
```

The controls automatically handle:
- Displaying the field label (`LabelText`)
- Showing/hiding based on `IsVisible`
- Enabling/disabling based on `IsEnabled`
- Displaying validation messages when `IsValid` is false

## Documentation

Full documentation: https://benday-inc.github.io/mvvm-presentation/

## Related Packages

- **[Benday.Presentation](https://www.nuget.org/packages/Benday.Presentation/)** - MAUI converters, styles and message boxes (required dependency)
- **[Benday.Presentation.Core](https://www.nuget.org/packages/Benday.Presentation.Core/)** - The view models (comes with Benday.Presentation)
- **[Benday.Presentation.Wpf](https://www.nuget.org/packages/Benday.Presentation.Wpf/)** - The same controls for WPF
