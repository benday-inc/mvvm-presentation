# Blog planning brief: Benday.Presentation 3.0 and MVVM

I want help planning a blog series that comes out of recent work on my open source MVVM library. I already brainstormed with Claude Code inside the repo. This brief carries that over so we can decide what fits my business, which you know better than the repo does.

## What the library is

**Benday.Presentation** is a set of NuGet packages for MVVM on WPF and .NET MAUI. GitHub repo: `benday-inc/mvvm-presentation`. All four packages are released together as version 3.0.0.

- **Benday.Presentation.Core** contains the view models and references no UI framework (`ViewModelBase`, `ViewModelField<T>`, `SingleSelectListViewModel`, `MultiSelectListViewModel`, `MessagingViewModelBase`, `IMessageManager`, `ExceptionHandlingRelayCommand`, `ExceptionHandlingAsyncRelayCommand`).
- **Benday.Presentation** and **Benday.Presentation.Controls** are the .NET MAUI layer: converters, styles, and field controls.
- **Benday.Presentation.Wpf** is the WPF layer and is new: the same five field controls, converters, styles, and a message box manager.

## What I did in one day (with Claude Code)

- Split the library into Core, MAUI, and WPF packages. One view model (`MainPageViewModel`) drives both a WPF demo app and a MAUI demo app without changes.
- Kept 2.x users working by adding `TypeForwardedTo` attributes for every type that moved to Core.
- Added the WPF package, which didn't exist before.
- Upgraded everything to .NET 10 and .NET 11 and dropped .NET 8. I briefly added netstandard2.0, then removed it because nothing used it.
- Moved the tests from MSTest and FluentAssertions to xunit v3 on Microsoft.Testing.Platform with Benday.Common.Testing, and added WPF control tests that run on an STA thread.
- Built a GitHub Actions pipeline: build and test on pull requests, and merging to master with a new version publishes all four packages to nuget.org.

## Positioning decision (already made)

- **I don't sell UI work.** I'm not a UI designer, and I don't want to be known as "the WPF/MAUI person."
- **I do architecture: testable, maintainable code.** The angle for this content is MVVM as a testability and separation-of-concerns pattern, not UI development.
- The controls are plain but they work. They're the delivery mechanism, not the pitch. The ideas are what I'm selling.
- The audience I want: team leads and architects on line-of-business apps (lots of WPF in the enterprise) whose real problems are testability, technical debt, and maintainability. Those problems connect to the rest of what I do.

## The core ideas I want to get across

1. **ViewModelField<T> simplifies a ton of stuff.** One object per form field holds value, visibility, enabled state, and validation. No more `FirstName` + `IsFirstNameVisible` + `IsFirstNameEnabled` + `FirstNameValidationMessage`. The rules live in the view model, where they can be tested.
2. **SingleSelectListViewModel handles a really common list scenario.** Load items, track the selection, react when it changes. The same class drives a combobox or a listbox.
3. **ExceptionHandlingRelayCommand plus IMessageManager.** Commands don't crash the app or swallow exceptions, and a fake message manager lets a unit test assert "the user was told the save failed" with no UI.
4. **Pretty damned simple bindings.** Bind a control to the whole field, so one binding replaces five:
   `<controls:TextboxField LabelText="First Name" DataContext="{Binding StringField}" />`
   Less logic in XAML means less untestable code.

## Draft series plan

- **Hub post:** "Why my view models don't know which UI they're running in." Covers the Core/WPF/MAUI split, the shared view model as proof, and the 3.0 release announcement. Links to the posts below.
- **Post 1:** ViewModelField: stop writing four properties per field.
- **Post 2:** SingleSelectListViewModel: the dropdown you write in every app.
- **Post 3:** Commands that don't crash and message boxes you can test.
- **Post 4:** Simple bindings are an architecture choice.

## Other post ideas (lower priority)

- Splitting a NuGet package without breaking users: `TypeForwardedTo`
- Moving from MSTest/FluentAssertions to xunit v3 on Microsoft.Testing.Platform
- Unit testing WPF controls: STA threads, bindings, and dialogs that don't open
- Merge-to-publish: a GitHub Actions pipeline for a family of NuGet packages
- Unsubscribing from child `PropertyChanged` events (a memory leak most MVVM tutorials skip)
- A day of library maintenance with Claude Code (behind the scenes)
- A broader "MVVM rules I've learned" listicle: keep view models off the UI framework, never call MessageBox from a view model, async commands disable themselves while running, test property change notifications

## What I want from you

1. Tell me how this series fits with my business, my existing content, and the audiences I'm trying to reach, and whether the order or emphasis should change.
2. Tell me which posts are worth writing and which to skip or merge.
3. Suggest how each post should connect back to what I sell (calls to action, related services, training, or other content).
4. Point out anything in my voice, style, or past posts that these should match.
5. Then help me outline and draft the first post.
