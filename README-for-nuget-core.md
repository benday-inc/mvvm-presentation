# Benday.Presentation.Core - MVVM view models without a UI framework

The view models, interfaces and commands of the Benday.Presentation MVVM toolkit, with no
dependency on .NET MAUI or WPF. Reference it from the project that holds your view models
and from your unit tests; the UI packages build on it.

[![NuGet](https://img.shields.io/nuget/v/Benday.Presentation.Core.svg)](https://www.nuget.org/packages/Benday.Presentation.Core/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)

Written by Benjamin Day  
Pluralsight Author | Microsoft MVP  
https://www.benday.com  
https://www.honestcheetah.com  
info@benday.com  
YouTube: https://www.youtube.com/@_benday  

> 📖 **New book:** [*Azure Cosmos DB for .NET Developers: From Document Thinking to Production Patterns*](https://a.co/d/0dYOd6D8) — It's the book on Cosmos DB for .NET developers! Document modeling with aggregate roots, hierarchical partition keys, request unit economics, Change Feed patterns, and a complete production case study — all in C# and ASP.NET Core.

## Why

- **Unit testable WPF and .NET MAUI applications.** These view models reference no UI framework,
  so a test can drive a screen's behavior with no window, device or UI thread.
- **A fix for primitive obsession.** In place of loose `string`, `int` and `bool` properties, a
  field is one object that carries its value, visibility, enabled state, validity and validation
  message, and a combobox or listbox is one object that carries the available options and the
  selection, single or multiple.
- **Simple bindings, and logic kept out of the code-behind.** A control binds to a whole field
  with one binding, and everything a screen decides lives in its view model.
- **The awkward parts done for you.** Commands that catch an exception and show it to the user,
  and message boxes shown from a view model through `IMessageManager`, which a test can fake.

## Key Features

- **ViewModelField<T>** - One object per form field: `Value`, `Text`, `LabelText`, `IsVisible`, `IsEnabled`, `IsValid` and `ValidationMessage`, with typed text input and validation rules
- **Typed text input** - Text that does not parse (letters in an `int` field) leaves the value alone and reports an input error; it no longer becomes `0`
- **Validation rules** - `ValidateWith(...)` takes a function, a `System.ComponentModel.DataAnnotations` attribute or an `IFieldValidator<T>`; `ValidateRange(min, max)` is built in
- **SelectableCollectionViewModel<T>** - Observable collection that keeps `SelectedItem` and each item's `IsSelected` in step (single or multi-select), with `Move()` for reordering and `BeforeSetSelectedItem` to veto a selection
- **FilterableListViewModel<T>** - A selectable collection with a `Filter` text property
- **SingleSelectListViewModel / MultiSelectListViewModel** - Lists of `SelectableItem` for drop-downs and list boxes
- **MessagingViewModelBase / IMessageManager** - Show messages from a view model without touching the UI, so tests can fake it
- **ExceptionHandlingRelayCommand / ExceptionHandlingAsyncRelayCommand** - Commands that catch exceptions and show them through `IMessageManager`

The namespace is `Benday.Presentation`.

## Installing

```bash
dotnet add package Benday.Presentation.Core
```

You only need to add it yourself in projects with no UI. `Benday.Presentation` (MAUI) and
`Benday.Presentation.Wpf` bring it in.

## Quick Start

```csharp
using Benday.Presentation;

public class PersonViewModel : MessagingViewModelBase
{
    public PersonViewModel(IMessageManager messages) : base(messages)
    {
        SaveCommand = new ExceptionHandlingAsyncRelayCommand(Messages, SaveAsync);
    }

    public ViewModelField<string> FirstName { get; } =
        new ViewModelField<string>(string.Empty) { LabelText = "First name" }
            .ValidateWith(value => !string.IsNullOrWhiteSpace(value), "{0} is required.");

    public ViewModelField<int> Age { get; } =
        new ViewModelField<int>(0) { LabelText = "Age" }.ValidateRange(0, 120);
    public SingleSelectListViewModel Country { get; } = new(new[]
    {
        new SelectableItem(true, "Canada"),
        new SelectableItem(false, "United States")
    });

    public ExceptionHandlingAsyncRelayCommand SaveCommand { get; }

    private async Task SaveAsync()
    {
        // Validate() is false for a failed rule and for text that did not parse,
        // such as letters typed into Age
        var firstNameIsValid = FirstName.Validate();
        var ageIsValid = Age.Validate();

        if (firstNameIsValid && ageIsValid)
        {
            await Task.Delay(500); // save somewhere; an exception here is shown to the user
        }
    }
}
```

## Documentation

Guides and the API reference: https://benday-inc.github.io/mvvm-presentation/

- [Getting started](https://benday-inc.github.io/mvvm-presentation/articles/intro.html)
- [Validation and typed input](https://benday-inc.github.io/mvvm-presentation/articles/validation.html)
- [Lists](https://benday-inc.github.io/mvvm-presentation/articles/lists.html)
- [Testing your view models](https://benday-inc.github.io/mvvm-presentation/articles/testing.html)

## Suggestions, Problems, or Bugs?

*Got ideas for features you'd like to see? Found a bug? Let us know by submitting an issue https://github.com/benday-inc/mvvm-presentation/issues*. *Want to contribute? Submit a pull request.*

## Related Packages

- **[Benday.Presentation.Wpf](https://www.nuget.org/packages/Benday.Presentation.Wpf/)** - WPF controls, converters and message boxes for these view models
- **[Benday.Presentation](https://www.nuget.org/packages/Benday.Presentation/)** - .NET MAUI converters, styles and message boxes
- **[Benday.Presentation.Controls](https://www.nuget.org/packages/Benday.Presentation.Controls/)** - .NET MAUI controls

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
