# Benday.Presentation.Wpf - WPF MVVM Toolkit and Controls

WPF controls that bind to a whole field view model with one binding, plus value converters,
styles and a MessageBox-based `IMessageManager`. Built on
[Benday.Presentation.Core](https://www.nuget.org/packages/Benday.Presentation.Core/), the
same view models the .NET MAUI packages use.

The field view model carries the value, visibility, enabled state, validity and validation
message together, and the list view models carry the options and the selection, so a screen's
behavior can be unit tested on plain .NET with no window.

[![NuGet](https://img.shields.io/nuget/v/Benday.Presentation.Wpf.svg)](https://www.nuget.org/packages/Benday.Presentation.Wpf/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)

Written by Benjamin Day  
Pluralsight Author | Microsoft MVP  
https://www.benday.com  
https://www.honestcheetah.com  
info@benday.com  
YouTube: https://www.youtube.com/@_benday  

> 📖 **New book:** [*Azure Cosmos DB for .NET Developers: From Document Thinking to Production Patterns*](https://a.co/d/0dYOd6D8) — It's the book on Cosmos DB for .NET developers! Document modeling with aggregate roots, hierarchical partition keys, request unit economics, Change Feed patterns, and a complete production case study — all in C# and ASP.NET Core.

## Key Features

- **TextboxField** - Single-line text input for a `ViewModelField` (string, int or DateTime)
- **TextEditorField** - Multi-line text input with wrapping, scrolling and spell check
- **ComboboxField** - Drop-down bound to a `SingleSelectListViewModel` or `SelectableCollectionViewModel`
- **ListboxField** - List box bound to the same view models
- **LabelField** - Read-only value
- **MessageBoxMessageManager** - `IMessageManager` that shows a `MessageBox` owned by the active window, from any thread
- **Value converters** - `VisibilityValueConverter`, `NotVisibilityValueConverter`, `VisibleIfNullValueConverter`, `VisibleIfNotNullValueConverter`, `SmartValueConverter`, `ShortDateValueConverter`, `StringFormatValueConverter`, `StringOrInt32ValueConverter`, `ToUpperCaseValueConverter`

Every field control shows its label, hides when the view model's `IsVisible` is false,
disables when `IsEnabled` is false, and shows `ValidationMessage` when `IsValid` is false.

## Installing

```bash
dotnet add package Benday.Presentation.Wpf
```

## Quick Start

```xml
<Window xmlns:controls="clr-namespace:Benday.Presentation.Wpf.Controls;assembly=Benday.Presentation.Wpf">
    <StackPanel>
        <controls:TextboxField LabelText="First Name" DataContext="{Binding FirstName}" />
        <controls:TextboxField LabelText="Age" DataContext="{Binding Age}" />
        <controls:ComboboxField LabelText="Country" DataContext="{Binding Country}" />
        <Button Content="Save" Command="{Binding SaveCommand}" />
    </StackPanel>
</Window>
```

```csharp
using Benday.Presentation.Wpf;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        DataContext = new PersonViewModel(new MessageBoxMessageManager());
    }
}
```

The view model is plain .NET (see Benday.Presentation.Core for `PersonViewModel`), so it
can be unit tested without WPF.

## Styles

The controls need no setup: they carry their own default styles. To change how they look,
define a style with one of these keys in `Application.Resources`: `FieldLabelStyle`,
`FieldErrorStyle`, `FieldValueLabelStyle`, `FieldTextboxStyle`, `FieldTextEditorStyle`,
`FieldComboBoxStyle`, `FieldListBoxStyle`. Defining `FieldLabelStyle` tells the controls the
application has its own styles, so define all the ones you use.

To use the styles or the converters in your own XAML, merge the dictionary:

```xml
<Application.Resources>
    <ResourceDictionary>
        <ResourceDictionary.MergedDictionaries>
            <ResourceDictionary Source="pack://application:,,,/Benday.Presentation.Wpf;component/Styles/Styles.xaml" />
        </ResourceDictionary.MergedDictionaries>
    </ResourceDictionary>
</Application.Resources>
```

That gives you `VisibilityValueConverterInstance`, `NotVisibilityValueConverterInstance`,
`VisibleIfNullValueConverterInstance`, `VisibleIfNotNullValueConverterInstance`,
`ToUpperCaseValueConverterInstance`, `ShortDateValueConverterInstance` and
`SmartValueConverterInstance`.

## Documentation

Full documentation: https://benday-inc.github.io/mvvm-presentation/

## Suggestions, Problems, or Bugs?

*Got ideas for features you'd like to see? Found a bug? Let us know by submitting an issue https://github.com/benday-inc/mvvm-presentation/issues*. *Want to contribute? Submit a pull request.*

## Related Packages

- **[Benday.Presentation.Core](https://www.nuget.org/packages/Benday.Presentation.Core/)** - The view models (required dependency)
- **[Benday.Presentation](https://www.nuget.org/packages/Benday.Presentation/)** and **[Benday.Presentation.Controls](https://www.nuget.org/packages/Benday.Presentation.Controls/)** - The .NET MAUI equivalents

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
