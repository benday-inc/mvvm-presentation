# Benday.Presentation - MAUI MVVM Toolkit

MVVM toolkit for unit testable .NET MAUI applications. Each form field and each list is one view
model object, with its visibility, enabled state and validation, in place of loose `string`, `int`
and `bool` properties.

Since version 3.0 the view models themselves live in
[Benday.Presentation.Core](https://www.nuget.org/packages/Benday.Presentation.Core/), which has no
MAUI dependency and is shared with the WPF package. This package depends on it and adds the MAUI
pieces: value converters, styles and `MessageBoxMessageManager`. Namespaces did not change, so
code written against 2.x compiles as it is.

Runs on Windows, macOS, iOS (iPhone and iPad) and Android.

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

## Setup

Call `UseBendayPresentation()` after `UseMauiApp<App>()` in `MauiProgram.cs`. It loads the theme,
the field styles and the value converters; nothing is needed in App.xaml.

```csharp
builder
    .UseMauiApp<App>()
    .UseBendayPresentation();
```

## Themes

New in 4.0: a light and a dark theme. By default the controls follow the device's setting.

| Light | Dark |
|-------|------|
| <img src="https://raw.githubusercontent.com/benday-inc/mvvm-presentation/master/assets/images/demo-maui-macos-light.png" alt="The field controls in the light theme" width="340" /> | <img src="https://raw.githubusercontent.com/benday-inc/mvvm-presentation/master/assets/images/demo-maui-macos-dark.png" alt="The field controls in the dark theme" width="340" /> |

```csharp
BendayTheme.Apply(BendayTheme.Dark);    // or BendayTheme.Light
BendayTheme.Apply(BendayTheme.System);  // follow the device again
```

To change the look, define a resource with the same key (a color such as `BendayTextColor`, or a
style such as `FieldTextboxStyle`) in your application's resources; the application's value wins.

## Key Features

- **ViewModelField<T>** - Wrap form fields with built-in support for labels, validation messages, visibility, and enabled state
- **SelectableCollectionViewModel<T>** - Observable collections with automatic selection tracking (single or multi-select), drag-and-drop reordering via `Move()`, and selection interception via `BeforeSetSelectedItem`
- **MessagingViewModelBase** - Display message boxes and dialogs from your ViewModels
- **ExceptionHandlingRelayCommand / ExceptionHandlingAsyncRelayCommand** - Commands that catch and display exceptions automatically
- **Value Converters** - Common converters for MAUI data binding including `VisibleIfNullValueConverter` and `VisibleIfNotNullValueConverter`

## Suggestions, Problems, or Bugs?

*Got ideas for features you'd like to see? Found a bug? Let us know by submitting an issue https://github.com/benday-inc/mvvm-presentation/issues*. *Want to contribute? Submit a pull request.*

## Installing

```bash
dotnet add package Benday.Presentation
```

## Quick Start

```csharp
public class MyViewModel : ViewModelBase
{
    public ViewModelField<string> FirstName { get; } = new(string.Empty);
    public ViewModelField<string> LastName { get; } = new(string.Empty);

    public void Validate()
    {
        FirstName.IsValid = !string.IsNullOrEmpty(FirstName.Value);
        FirstName.ValidationMessage = FirstName.IsValid ? "" : "Required";
    }
}
```

## Documentation

Full documentation: https://benday-inc.github.io/mvvm-presentation/

## Related Packages

- **[Benday.Presentation.Core](https://www.nuget.org/packages/Benday.Presentation.Core/)** - The view models, with no UI framework (required dependency)
- **[Benday.Presentation.Wpf](https://www.nuget.org/packages/Benday.Presentation.Wpf/)** - The WPF equivalent of this package and the controls
- **[Benday.Presentation.Controls](https://www.nuget.org/packages/Benday.Presentation.Controls/)** - Ready-to-use MAUI controls that bind to ViewModelField objects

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
