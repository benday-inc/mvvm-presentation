# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

Four NuGet packages for MVVM development on WPF and .NET MAUI. The view models
are written once, on plain .NET, and each UI framework gets a thin layer on top.

```
Benday.Presentation.Core          net10.0, net11.0           the view models; no UI framework
├── Benday.Presentation.Wpf       net10.0-windows, net11.0-windows  controls, converters, styles, MessageBoxMessageManager
└── Benday.Presentation           .NET MAUI 10 and 11        converters, styles, MessageBoxMessageManager
    └── Benday.Presentation.Controls   .NET MAUI 10 and 11   controls
```

- **Benday.Presentation.Core**: ViewModelBase, ViewModelField, SelectableCollectionViewModel,
  FilterableListViewModel, Single/MultiSelectListViewModel, MessagingViewModelBase,
  IMessageManager, ExceptionHandlingRelayCommand, ExceptionHandlingAsyncRelayCommand.
  **Its namespace is `Benday.Presentation`**, not `Benday.Presentation.Core`
  (`RootNamespace` in the csproj), because these types lived in the MAUI
  package until 3.0. Nothing in here may reference MAUI or WPF.
- **Benday.Presentation** (MAUI): what is left after the split. `TypeForwards.cs`
  forwards every type that moved to Core, so assemblies compiled against 2.x
  still load. A type added to Core later does not need a forward.
- **Benday.Presentation.Controls** (MAUI): TextboxField, TextEditorField,
  ComboboxField, ListboxField, LabelField, all deriving from `FieldControlBase`.
- **Benday.Presentation.Wpf**: one package with the same five controls
  (`Benday.Presentation.Wpf.Controls`), the converters
  (`Benday.Presentation.Wpf.ValueConverters`), `Styles/Styles.xaml` and a
  `MessageBoxMessageManager`.

All four packages share one version number (4.1.0); bump them together.

`ideas-backlog.md` lists the ideas that are not planned, with the design notes for
each. Read it before proposing a feature; it may already be there with a reason.

## Goals

Two goals drive the design (Ben, 2026-12-30). Judge a change against them, and say them
in the docs.

1. **Unit testable WPF and .NET MAUI applications.** A screen's behavior lives in a view
   model on plain .NET, so a test can drive it with no window, device or UI thread.
   That is why Core references no UI framework and why message boxes and command
   exceptions go through `IMessageManager`.
2. **A fix for primitive obsession in view models.** The usual MVVM sample has one
   `string`, `int` or `bool` property per control, and leaves out the other concerns of
   a field: visibility, enabled state, validation status and the validation message.
   Here a field is one object (`ViewModelField<T>`) that carries all of them, and a
   combobox or listbox is one object (`SelectableCollectionViewModel<T>` and the
   Single/MultiSelect list view models) that carries the available options and the
   selection, single or multiple. A control binds to the whole object.

So: a new concern of a field or a list belongs on its view model object, not as a loose
property beside it or as state held only in a control, and it gets a unit test.

The point of all of it, in Ben's words (2026-12-31): **make it easy to really actually do
the ViewModel pattern.** The README opens "Why this exists" with that.

What the goals are meant to buy an application (Ben, 2026-12-31). They are reasons 3 to
11 of "Why this exists": a line each in `README.md`, and in full with code in
`docfx_project/articles/why.md`. Change the two together, and keep them in mind when adding
a feature.

- **Simple bindings.** One binding per control, to the whole field or list.
- **Logic stays out of the code-behind.** The more code there, the harder an application
  is to test and maintain. `ICommand` has to be easy to use, because commands are the
  number one reason logic ends up in a code-behind. If a feature would need code in a view
  to work, move the decision to the view model.
- **A reliable, consistent pattern for `INotifyPropertyChanged`.** The fields and lists
  raise it themselves; `ViewModelBase.RaisePropertyChanged` is the one way to do it by hand.
- **Helpful events on the fields and lists** (`OnValueChanged`, `OnItemSelected`,
  `BeforeSetSelectedItem`, `AfterMove`), so that "when this changes, do that" is written in
  the view model and not in a view's event handler.
- **What the user types is checked, not trusted.** Every UI technology hands back strings
  from its text boxes, so an application has to convert data types or hope they just work.
  The field does the conversion and reports text that does not convert.
- **Difficult-ish things made less difficult**, such as exception handling on commands and
  message boxes from a view model.
- **One view model, two UI frameworks.** A WPF application and a .NET MAUI application
  share the view models and their tests.
- **No framework to buy into.** In Ben's words: "WPF and MAUI run on INotifyPropertyChanged.
  We didn't want to add a bunch of custom stuff. You can use our controls or use someone
  else's. It's all the same INotifyPropertyChanged." So a field must keep working inside
  any class and with any control; do not add a feature that only works through
  `ViewModelBase` or only through the library's own controls.
- **The controls are the standard way to show a field**: label, visible, enabled, input
  errors, validation messages, and single selection for lists. The view models support
  multiple selection, but no control does and the demos do not show it.

## Build Commands

There are two solutions because MAUI needs a workload and WPF needs Windows.

```bash
# Core, WPF, the WPF demo and every test project. No MAUI workload needed.
dotnet build Benday.Presentation-Wpf.slnx

# Core, the MAUI packages and the MAUI demo. Needs the MAUI workload.
dotnet build Benday.Presentation-Maui.slnx

# Tests run on Microsoft.Testing.Platform (see global.json), so it is
# --project / --solution, not a bare path
dotnet test --solution Benday.Presentation-Wpf.slnx
dotnet test --project Benday.Presentation.UnitTests/Benday.Presentation.UnitTests.csproj

# The MAUI tests (needs the MAUI workload; they run without a device)
dotnet test --project Benday.Presentation.Maui.UnitTests/Benday.Presentation.Maui.UnitTests.csproj

# One test class or method (xunit v3 filters, after the --)
dotnet test --project Benday.Presentation.UnitTests/Benday.Presentation.UnitTests.csproj -- --filter-class "*SelectableCollectionViewModelFixture"
dotnet test --project Benday.Presentation.UnitTests/Benday.Presentation.UnitTests.csproj -- --filter-method "*SelectedItemPropertyShouldBePopulated*"

# Demo apps
dotnet run --project Benday.Presentation.Wpf.DemoApp
dotnet build Benday.Presentation.DemoApp -t:Run -f net11.0-windows10.0.19041.0
dotnet build Benday.Presentation.DemoApp -t:Run -f net11.0-maccatalyst
./run-on-iphone-simulator.sh
```

On a Mac whose Xcode is newer than the installed iOS SDK expects, add
`-p:ValidateXcodeVersion=false` to builds for Apple platforms. On Windows,
`dotnet build <demo> -t:Run` does not recompile: run a plain `dotnet build`
of the demo first. `Benday.Presentation.DemoApp/Platforms/` is matched by a
`platforms/` rule in `.gitignore` on case-insensitive file systems, so a new
file there needs `git add -f`.

If `dotnet test` prints nothing or mentions VSTest, the project has not been
restored since a change to its csproj: build it once, then run the tests.

Building a library project also packs it (`GeneratePackageOnBuild`); the
.nupkg lands in that project's `bin/<Configuration>/`.

The `Debug-nuget-pkgs` configuration swaps the project references between the
libraries for package references (the `<Choose>` blocks in the csproj files).
It is for checking that the published packages work together, and only
resolves once the matching versions are on a feed.

## Solution Structure

| Project | Targets | Notes |
| --- | --- | --- |
| Benday.Presentation.Core | net10.0; net11.0 | |
| Benday.Presentation | net10.0 and net11.0, each plain, -ios, -maccatalyst, and -windows10.0.19041.0 on Windows | MAUI |
| Benday.Presentation.Controls | net10.0 and net11.0, each plain, -android, -ios, -maccatalyst, -windows10.0.19041.0 | MAUI; Android min 24 (.NET 11 requires it). The plain targets exist so the controls can be unit tested |
| Benday.Presentation.Wpf | net10.0-windows; net11.0-windows | |
| Benday.Presentation.DemoApp | net11.0 platforms | MAUI demo |
| Benday.Presentation.Wpf.DemoApp | net10.0-windows | WPF demo |
| Benday.Presentation.DemoApp.Api | net10.0 | `MainPageViewModel`, shared by both demos; references Core only |
| Benday.Presentation.UnitTests | net10.0; net11.0 | tests for Core |
| Benday.Presentation.DemoApp.UnitTests | net10.0 | tests for the demo view model |
| Benday.Presentation.Wpf.UnitTests | net10.0-windows; net11.0-windows | converters, controls, message manager |
| Benday.Presentation.Maui.UnitTests | net10.0; net11.0 | MAUI theme, setup and field controls; in the MAUI solution only |

The MAUI projects take their MAUI version from the SDK:
`<PackageReference Include="Microsoft.Maui.Controls" Version="$(MauiVersion)" />`.
Don't pin a number there.

## Architecture

### Key classes (Core)

1. **ViewModelBase**: `INotifyPropertyChanged` via `RaisePropertyChanged()`.

2. **ViewModelField<T>**: one object per form field with `Value`, `Text`,
   `LabelText`, `IsVisible`, `IsEnabled`, `IsValid` and `ValidationMessage`. A
   control binds to the whole field. **The constructor argument is the initial
   value, not a label** (`new ViewModelField<string>(string.Empty)`); the label
   is the field's `LabelText` property or the control's `LabelText`, which wins
   when it is set. Setters raise PropertyChanged even when the value is
   unchanged; existing callers rely on that, so leave it.

   - **Text and parsing.** Text controls bind to `Text`. An
     `IFieldTextConverter<T>` (`TextConverter`) turns the value into text and
     back; the defaults are in `FieldTextConverters.cs`, listed type by type so
     nothing builds a generic type at run time (iOS compiles ahead of time).
     Setting `Text` never rewrites `Text`; setting `Value` and `FormatText()`
     do. `TextboxField` calls `FormatText()` when it loses focus, through
     `ITextField`. Text that does not parse leaves `Value` alone and sets
     `HasInputError`. `CurrencyTextConverter` is the converter for money.
   - **Messages.** `Messages` is the list of what is wrong, each entry with a
     `FieldMessageSource`: `Input` (cleared by the next good parse), `Rule`
     (cleared by the next `Validate()`), `Manual` (cleared by `ClearErrors()`).
     `IsValid` is "no messages". The `IsValid` and `ValidationMessage` setters
     manage one `Manual` entry of their own, for code written before 4.1; do
     not let parsing or `Validate()` touch it.
   - **Validation.** `ValidateWith(...)` (a function, an `IFieldValidator<T>`
     or a DataAnnotations attribute) and `ValidateRange(...)` add rules;
     `Validate()` runs them and runs nothing while there is an input error.
     "{0}" in a message is the field's `LabelText`, or "value" without one.
     Core may use `System.ComponentModel.DataAnnotations` but takes no
     third-party validation library.

   `field-input-and-validation-plan.md` is the design these came from. The
   list view models have `LabelText` but not yet messages or rules.

3. **SelectableCollectionViewModel<T>**: a collection of `ISelectable` items
   with selection tracking. Single-select by default; `AllowMultipleSelections
   = true` for multi-select. It subscribes to each item's PropertyChanged and
   must unsubscribe when an item is removed, the list is cleared, or `Items` is
   replaced. `SubscribedItemCount` exists so tests can check that;
   `SelectableCollectionViewModelSubscriptionFixture` covers it.

4. **SingleSelectListViewModel / MultiSelectListViewModel**: the collection
   over `ISelectableItem` (`SelectableItem(isSelected, text)`), for comboboxes
   and listboxes.

5. **MessagingViewModelBase**: ViewModelBase plus an `IMessageManager`
   (`Messages`) for showing message boxes from a view model.

6. **ExceptionHandlingRelayCommand / ExceptionHandlingAsyncRelayCommand**:
   commands that catch an exception and show it through the `IMessageManager`.
   Both take an optional `canExecute`. The async one reports that it cannot
   execute while it is running.

### Binding pattern

Bind the whole field object as the control's context; the control shows the
label, the value, the validation message, and follows `IsVisible` and
`IsEnabled`.

```xml
<!-- MAUI -->
<controls:TextboxField LabelText="First Name" BindingContext="{Binding StringField}" />

<!-- WPF -->
<controls:TextboxField LabelText="First Name" DataContext="{Binding StringField}" />
```

Both UI packages have a `FieldControlBase` that every field control derives
from. It owns `LabelText`, falls back to the view model's `LabelText` when its
own is empty, and binds the control's visibility to the view model's
`IsVisible` (a view model without those properties has no label of its own and
stays visible). `TextboxField`, `TextEditorField` and `LabelField` bind to the
view model's `Text`, with no converter. Each
control's parts are named (`_Label`, `_ValidationMessage`, `_Textbox`,
`_Combobox`, `_Listbox`, `_Value`); the tests find them by name, and the MAUI
base class finds `_Label` by name to show the label text.

The WPF `FieldControlBase` also loads the package's `Styles/Styles.xaml`
itself unless the application defines `FieldLabelStyle`, so a consuming app
needs nothing in App.xaml. Override the look by defining the `Field*Style`
keys in the app's resources.

A MAUI app calls `UseBendayPresentation()` after `UseMauiApp<App>()` in
MauiProgram.cs (see the demo app). That loads four dictionaries in front of the
application's own merged dictionaries, so anything the application defines
under the same key wins: `Themes/Tokens.xaml` (sizes), the theme's colors
(`Themes/BendayLight.xaml` or `BendayDark.xaml`), `Styles/Styles.xaml` (the
`Field*Style` keys) and the value converters. The MAUI `FieldControlBase` calls
`BendayTheme.EnsureInitialized()` in its constructor, so they also work in
an app that never called `UseBendayPresentation()`, and an App.xaml written
for 3.x that merges `Styles/Styles.xaml` itself keeps working.

### Themes (MAUI)

`BendayTheme.Apply(BendayTheme.Dark)` swaps the color dictionary while the app
runs; `BendayTheme.System` (the default) follows the device. For that to work,
styles and controls read theme values through `DynamicResource`, never
`StaticResource`. A new color role goes in both theme files under the same key
(`BendayThemeFixture` checks that) and, if it is used for text or a border,
in `ThemeContrastFixture`. `theming-plan.md` is the plan the themes came from;
WPF does not have themes (it is in `ideas-backlog.md`).

Things that are easy to get wrong:

- **Dictionary order is the override mechanism.** `BendayTheme` inserts its
  dictionaries at the front of the application's merged dictionaries; anything
  the app defines under the same key wins.
- **Do not use a trigger or a visual state to change a themed property.** Once
  the setter is released, the property stops following `DynamicResource`. The
  list rows use a `BoxView` overlay for selection, and the disabled states only
  set `Opacity`, for that reason.
- **Every `Field*Style` has its own `Normal` and `Disabled` visual states.**
  Without them a control takes the states of the application's implicit style,
  and the MAUI project template's turn disabled text an unreadable gray.
- **On Windows the `CollectionView` in `ListboxField` is a WinUI `ItemsView`**
  with `ItemContainer` rows, not a `ListView`. `ListboxField.xaml.cs` has
  Windows-only code (`#if WINDOWS`) for tab stops and the selected-row tint. It
  leans on WinUI internals and has no automated test: after a MAUI or Windows
  App SDK update, check by hand that a selected row has one highlight and that
  Tab and Shift+Tab stop once per list, on the selected row.

### Keeping the two UI layers in step

A control or converter added to one UI package should be added to the other,
and shown in both demo apps through `MainPageViewModel`.

## Test Conventions

- xunit v3 on Microsoft.Testing.Platform. Test projects are executables
  (`OutputType Exe`), reference `xunit.v3.mtp-v2`, and have an
  `xunit.runner.json`.
- Assertions come from **Benday.Common.Testing**: `AssertThat.AreEqual(expected,
  actual, "message")` and friends, plus the fluent `ShouldContain`,
  `ShouldBeEmpty`, `ShouldHaveSingleElement`, `ShouldAllSatisfy`,
  `ShouldBeOfType`. Every assertion takes a message saying what was expected.
  No FluentAssertions, no MSTest, and prefer `AssertThat` over xunit's `Assert`.
- Test classes are named `*Fixture`; the system under test is reached through
  a `SystemUnderTest` property.
- `NotifyPropertyChangedTester` checks property change notifications;
  `FakeMessageManager` records what a view model tried to show.
- MAUI tests start with `MauiTestApplication.Create()`, which makes a new
  `Application` the current one and resets the theme. They share static state
  (`Application.Current`, `BendayTheme`), so that project does not run tests in
  parallel. Put a control in a page whose `Parent` is the application before
  checking a themed value.
- WPF tests that create controls must run on an STA thread:
  `StaThread.Run(() => { ... })`, with `StaThread.DoEvents()` to let bindings
  settle. `MessageBoxMessageManager.ShowMessageBox` is `protected virtual` so a
  test subclass can record the call instead of opening a dialog.

## Docs

`docfx_project/` is the documentation site: `index.md`, the articles in `articles/`
(`intro.md` is Getting started, `why.md`, `validation.md`, `lists.md`, `testing.md`; `toc.yml`
lists them) and the API reference, which docfx reads from the four package projects.

- **Every sample in an article is a test.** `ValidationGuideSamplesFixture` holds the
  samples of `validation.md`; `DocsSamplesFixture` holds those of `intro.md`, `lists.md`
  and `testing.md`, which share one `PersonViewModel`. Change a sample and its test
  together, and run the test to get the exact messages before quoting them.
- **Build it with `./generate-docfx-docs.sh`**, or `./serve-docfx-docs.sh` to read it in a
  browser. The output (`docfx_project/api/*.yml` and `docfx_project/_site`) is not in git.
- **`.github/workflows/docs.yml` builds the site on a pull request and publishes it to
  GitHub Pages on a push to `master`.** Publishing needs the repository's Pages source set
  to "GitHub Actions". The `docs/` folder is the older, hand-copied site (it was what Pages
  served from `master`); delete it and `copy-docfx-site-to-docs.sh` once the workflow has
  published.

The "More from Benday" section (Ben's other libraries) is the same text in `README.md`,
the four package READMEs and `docfx_project/index.md`; change all six together.

`README.md` is the repo page. Each package has its own NuGet README at the
repo root (`README-for-nuget-core.md`, `-presentation.md`, `-controls.md`,
`-wpf.md`), packed by that project's csproj.

## Versions and releasing

The four packages share one version number and are released together. Each
package csproj sets it once, as `<TheVersion>` (`Version` and
`AssemblyVersion` derive from it); change all four, and add a line to each
`<PackageReleaseNotes>`.

`.github/workflows/benday-presentation.yml` runs on pull requests and on
pushes to `master` (changes only under `docs/` or `docfx_project/` don't
trigger it):

- `core-and-wpf` (Windows): builds `Benday.Presentation-Wpf.slnx` in Release,
  runs every test project, packs Core and Wpf.
- `maui` (Windows): installs the MAUI workload, builds
  `Benday.Presentation.Controls` (and with it `Benday.Presentation` and
  Core), runs `Benday.Presentation.Maui.UnitTests`, packs the two MAUI
  packages. The MAUI demo app is not built.
- `deploy` (push to `master` only): pushes all four packages to nuget.org
  with `--skip-duplicate`, so a push that doesn't change the version
  publishes nothing. It needs the `nuget-deploy` environment and its
  `NUGET_API_KEY` secret on the GitHub repo.

**Merging to `master` with a new `<TheVersion>` publishes.** There is no
separate release step.
