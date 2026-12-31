# Benday.Presentation

An MVVM toolkit for WPF and .NET MAUI. A screen's behavior lives in a view model on plain
.NET, so it can be unit tested with no window and no device, and the same view model
drives a WPF window and a .NET MAUI page.

A form field is one object, `ViewModelField<T>`, that carries its value, label, visibility,
enabled state and validation messages. A control binds to the whole object:

```xml
<controls:TextboxField DataContext="{Binding FirstName}" />
```

## Start here

- [Getting started](articles/intro.md): install, write a view model, show it in WPF and in .NET MAUI, test it.
- [Why this exists](articles/why.md): making it easy to really do the view model pattern.
- [Validation and typed input](articles/validation.md): rules, messages, money, dates and your own types.
- [Lists](articles/lists.md): comboboxes and listboxes, one selection or several.
- [Testing your view models](articles/testing.md).

## The packages

| Package | For | API |
| --- | --- | --- |
| [Benday.Presentation.Core](https://www.nuget.org/packages/Benday.Presentation.Core/) | View models and test projects. No UI framework | [Benday.Presentation](xref:Benday.Presentation) |
| [Benday.Presentation.Wpf](https://www.nuget.org/packages/Benday.Presentation.Wpf/) | WPF: the field controls, converters, styles and a message manager | [Benday.Presentation.Wpf.Controls](xref:Benday.Presentation.Wpf.Controls) |
| [Benday.Presentation](https://www.nuget.org/packages/Benday.Presentation/) | .NET MAUI: themes, converters, styles and a message manager | [Benday.Presentation](xref:Benday.Presentation) |
| [Benday.Presentation.Controls](https://www.nuget.org/packages/Benday.Presentation.Controls/) | .NET MAUI: the field controls | [Benday.Presentation.Controls](xref:Benday.Presentation.Controls) |

The four packages share one version number and target .NET 10 and .NET 11.

[Source code](https://github.com/benday-inc/mvvm-presentation)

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

## About

Written by Benjamin Day  
Pluralsight Author | Microsoft MVP  
https://www.benday.com  
https://www.honestcheetah.com  
info@benday.com  
YouTube: https://www.youtube.com/@_benday  

> 📖 **New book:** [*Azure Cosmos DB for .NET Developers: From Document Thinking to Production Patterns*](https://a.co/d/0dYOd6D8) — It's the book on Cosmos DB for .NET developers! Document modeling with aggregate roots, hierarchical partition keys, request unit economics, Change Feed patterns, and a complete production case study — all in C# and ASP.NET Core.

*Got ideas for features you'd like to see? Found a bug? Let us know by submitting an [issue](https://github.com/benday-inc/mvvm-presentation/issues)*. *Want to contribute? Submit a pull request.*
