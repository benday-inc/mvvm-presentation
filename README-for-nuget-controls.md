# Benday.Presentation.Controls - MAUI MVVM Controls

Ready-to-use .NET MAUI controls for MVVM apps. Bind a control to a whole field or list view model with one binding; it shows the label, the value and the validation message, and follows visibility and enabled state. The view models stay on plain .NET, so the screen's behavior can be unit tested.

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

Runs on Windows, macOS, iOS (iPhone and iPad) and Android.

## Available Controls

- **TextboxField** - Text input with label and validation
- **TextEditorField** - Multi-line text input
- **ComboboxField** - Dropdown selection bound to SelectableCollectionViewModel
- **ListboxField** - List selection bound to SelectableCollectionViewModel
- **LabelField** - Display-only field with consistent styling

## Known Issue (with imminent fix): ComboboxField and the MAUI Picker

`ComboboxField` wraps the stock MAUI `Picker`. If the field is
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

## Suggestions, Problems, or Bugs?

*Got ideas for features you'd like to see? Found a bug? Let us know by submitting an issue https://github.com/benday-inc/mvvm-presentation/issues*. *Want to contribute? Submit a pull request.*

## New in 4.1

- **Typed text input.** A `TextboxField` bound to a `ViewModelField<int>` no longer turns
  "7abc" into `0`. The field keeps its last good value and the control shows "Enter a whole
  number." `double`, `decimal`, date, time and nullable fields work in a `TextboxField` too.
- **Labels from the view model.** Set `LabelText` on the `ViewModelField` and leave it off the
  control; a `LabelText` on the control still wins.
- **Validation rules** on the field show in the control's validation message. See
  Benday.Presentation.Core.

## New in 4.0

| Light | Dark |
|-------|------|
| <img src="https://raw.githubusercontent.com/benday-inc/mvvm-presentation/master/assets/images/demo-maui-macos-light.png" alt="The field controls in the light theme" width="340" /> | <img src="https://raw.githubusercontent.com/benday-inc/mvvm-presentation/master/assets/images/demo-maui-macos-dark.png" alt="The field controls in the dark theme" width="340" /> |

- The controls have a light and a dark theme and follow the device's setting; see
  [Benday.Presentation](https://www.nuget.org/packages/Benday.Presentation/) for `BendayTheme`.
- `ListboxField` uses `CollectionView` in place of the deprecated `ListView`. It sizes to its
  rows, so give the field a `HeightRequest` for a long list.
- The controls derive from `FieldControlBase`, which owns `LabelText`. XAML is unchanged; an
  assembly compiled against 3.x that used a control's `LabelTextProperty` needs recompiling.
- The default field height is 44 (was 32), and a disabled field is dimmed and keeps its colors.

## Installing

```bash
dotnet add package Benday.Presentation.Controls
```

## Quick Start

```csharp
// In MauiProgram.cs
builder
    .UseMauiApp<App>()
    .UseBendayPresentation();
```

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
