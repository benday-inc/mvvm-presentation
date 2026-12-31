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

## About

Written by Benjamin Day  
Pluralsight Author | Microsoft MVP  
https://www.benday.com  
https://www.honestcheetah.com  
info@benday.com  
YouTube: https://www.youtube.com/@_benday  

> 📖 **New book:** [*Azure Cosmos DB for .NET Developers: From Document Thinking to Production Patterns*](https://a.co/d/0dYOd6D8) — It's the book on Cosmos DB for .NET developers! Document modeling with aggregate roots, hierarchical partition keys, request unit economics, Change Feed patterns, and a complete production case study — all in C# and ASP.NET Core.

*Got ideas for features you'd like to see? Found a bug? Let us know by submitting an [issue](https://github.com/benday-inc/mvvm-presentation/issues)*. *Want to contribute? Submit a pull request.*
