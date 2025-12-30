# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

This repository contains two NuGet packages for .NET MAUI MVVM development:
- **Benday.Presentation**: Core MVVM utilities (ViewModelBase, SelectableCollectionViewModel, ViewModelField, value converters)
- **Benday.Presentation.Controls**: MAUI UI controls (TextboxField, ListboxField, ComboboxField, LabelField) that bind to Benday.Presentation view models

## Build Commands

```bash
# Build entire solution
dotnet build Benday.Presentation-Maui.sln

# Build specific project
dotnet build Benday.Presentation/Benday.Presentation.csproj

# Run all tests
dotnet test

# Run specific test project
dotnet test Benday.Presentation.UnitTests/Benday.Presentation.UnitTests.csproj

# Run single test
dotnet test --filter "FullyQualifiedName~SelectableCollectionViewModelFixture.SelectedItemPropertyShouldBePopulatedWhenIsSelectedIsSetOnAnItem"

# Run demo app on iOS simulator (update device UDID as needed)
dotnet build Benday.Presentation.DemoApp -t:Run -f net8.0-ios -p:_DeviceName=:v2:udid=<DEVICE_UDID>

# Run demo app on Mac Catalyst
dotnet build Benday.Presentation.DemoApp -t:Run -f net8.0-maccatalyst
```

## Solution Structure

- **Benday.Presentation**: Core library targeting net8.0, net8.0-ios, net8.0-maccatalyst, net8.0-windows
- **Benday.Presentation.Controls**: MAUI controls with XAML files
- **Benday.Presentation.DemoApp**: Sample MAUI app demonstrating all features
- **Benday.Presentation.DemoApp.Api**: ViewModels for the demo app (platform-independent)
- **Benday.Presentation.UnitTests**: xUnit tests for Benday.Presentation
- **Benday.Presentation.DemoApp.UnitTests**: xUnit tests for demo app ViewModels

## Architecture

### Key MVVM Pattern Classes

1. **ViewModelBase**: Base class providing `INotifyPropertyChanged` implementation via `RaisePropertyChanged()`

2. **ViewModelField<T>**: Wraps a single form field value with observable properties for `Value`, `IsVisible`, `IsEnabled`, `IsValid`, and `ValidationMessage`. Controls bind to a single ViewModelField instance rather than individual properties.

3. **SelectableCollectionViewModel<T>**: Collection of `ISelectable` items with automatic selection management. Single-select by default; set `AllowMultipleSelections = true` for multi-select. Automatically manages `IsSelected` property on items and raises `OnItemSelected` event.

4. **SingleSelectListViewModel**: Specialized collection for dropdown/combobox scenarios using `ISelectableItem` items

5. **MessagingViewModelBase**: Extends ViewModelBase with `IMessageManager` for displaying message boxes from ViewModels

6. **ExceptionHandlingRelayCommand**: Command wrapper that catches exceptions and displays them via `IMessageManager`

### Test Conventions

- Tests use xUnit with FluentAssertions
- Test classes follow `*Fixture` naming convention
- System under test accessed via `SystemUnderTest` property pattern
- Tests verify property change notifications and selection behavior

### MAUI Controls Binding Pattern

Controls in Benday.Presentation.Controls bind to ViewModelField instances:
```xml
<controls:TextboxField BindingContext="{Binding StringField}" />
```

Rather than binding to individual properties, bind the entire field object as the BindingContext.
