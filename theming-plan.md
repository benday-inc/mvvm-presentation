# Plan: themed controls for Benday.Presentation 4.0

Written 2026-12-27, updated 2026-12-28 (custom picker added). This is a plan for Ben to approve. No code has been written.

## Status

- **Phase 1 is implemented** (2026-12-28) using the recommended answers to the decisions below. Not released: `<TheVersion>` is still 3.0.0.
- Differences from the plan as first written:
  - Setup is `UseBendayPresentation()` only. `UseBendayControls()` comes with the handler work in phase 2.
  - The field controls load the theme themselves if the app has not, so an app that calls nothing still works.
  - The plain `net10.0` and `net11.0` targets on the Controls project and the MAUI test project moved up from phase 2, so phase 1 could be tested.
  - `FieldListStyle` waits for phase 2. `ListboxField` is already on `CollectionView` (2026-12-29).
- Verified by 51 tests on .NET 10 and .NET 11, headless on Linux. Not verified: the look on any device, and the demo app, which cannot be built on Linux.

## What you get

- A set of design tokens (colors, type sizes, spacing, field height, corner radius) as resource dictionaries, with a light and a dark theme that can be swapped while the app runs.
- Field controls that draw their own border and change it for focused, invalid and disabled states, instead of showing each platform's default underline or box.
- A picker of our own inside `ComboboxField`, so the open list is themed too and the MAUI `Picker` bug (dotnet/maui#41308) no longer applies.
- A message box that matches the theme, as a second `IMessageManager`.
- One line in `MauiProgram.cs` that sets all of it up. An app that does nothing new keeps building.

Not included: other fully drawn controls or an anchored dropdown. The keyboard, permission prompts and share sheets stay native.

## Decisions I need from you

1. **Resting border colors.** Both proposed resting borders fall well under the 3:1 contrast that WCAG asks for on input boundaries. Light border on a white field is 1.46; slate on raised navy is 1.35. I recommend `#8A857C` in light (3.67 on white, 3.25 on paper) and `#6C83A8` in dark (3.68 on raised navy). The brand colors stay as the faint rule for dividers. Yes, or keep the brand colors and rely on the fill difference?
2. **WPF.** `CLAUDE.md` says the two UI layers stay in step. I recommend WPF gets the same tokens, the same two themes and the same border states in 4.0, as the last phase. WPF is the easier side, because every part of a WPF control can be restyled. The alternative is MAUI only in 4.0 and WPF in 4.1. Which?
3. **Default look for existing apps.** I recommend the new look is the default in 4.0, since it is a major version and the point is to look good with no work. The old look would not be kept as a theme. Agree?
4. **Light and dark.** I recommend the default follows the system setting, with an explicit override. Agree?
5. **Font.** The library's styles name the font `OpenSansRegular`, which only exists if the app registers it (the MAUI template does). I recommend the tokens name no font by default, so text uses the platform font, and a theme can set one. Agree, or do you want a specific typeface shipped?
6. **ListboxField.** It uses `ListView`, which MAUI has deprecated, and its selection highlight is hard to theme. I recommend moving it to `CollectionView` in 4.0. **Done 2026-12-29:** Ben asked for it to clear the build's deprecation warnings. It is single-select, as the `ListView` was.
7. **Picker on WPF.** The MAUI `ComboboxField` moves to our own picker (see "Picker" below). WPF's `ComboBox` has no bug and can be fully restyled, so I recommend the WPF `ComboboxField` keeps it. That is a deliberate exception to "keep the two UI layers in step". Agree?
8. **Palette source.** The handoff's hex values were sampled from rendered slides. Can you confirm them from the SlideSpeaker renderer, or point me at it?

## Token names

All keys start with `Benday` so they cannot collide with an app's own keys. Colors are roles, not palette names, so a theme only has to define roles.

| Key | Light | Dark |
| --- | --- | --- |
| `BendayPageBackgroundColor` | `#F3F1EC` paper | `#16233A` navy |
| `BendayFieldBackgroundColor` | `#FFFFFF` | `#1D2B44` raised navy |
| `BendayFieldDisabledBackgroundColor` | `#E8E6E1` | `#101A2C` deep navy |
| `BendayFieldBorderColor` | `#8A857C` (see decision 1) | `#6C83A8` (see decision 1) |
| `BendayFieldBorderFocusedColor` | `#0072BB` logo blue | `#8CC8F5` sky |
| `BendayFieldBorderInvalidColor` | `#B3261E` | `#FF8A80` |
| `BendayTextColor` | `#16233A` navy | `#FFFFFF` |
| `BendayMutedTextColor` | `#6B665E` warm gray | `#9DAABC` |
| `BendayErrorTextColor` | `#B3261E` | `#FF8A80` |
| `BendayDividerColor` | `#D8D5D0` light border | `#2C3F62` slate |
| `BendayPrimaryButtonBackgroundColor` | `#0072BB` blue | `#0072BB` blue |
| `BendayPrimaryButtonTextColor` | `#FFFFFF` | `#FFFFFF` |
| `BendayAccentColor` (decoration only) | `#EFAD00` amber | `#EFAD00` amber |
| `BendayOverlayColor` (behind the message box) | navy at 40% | black at 50% |

Sizes are the same in both themes:

| Key | Value | Notes |
| --- | --- | --- |
| `BendaySpace1` to `BendaySpace6` | 4, 8, 12, 16, 24, 32 | 4-point grid |
| `BendayFontSizeCaption`, `Label`, `Body`, `Title`, `Headline` | 12, 14, 16, 20, 28 | |
| `BendayFieldHeight` | 44 | today 32; 44 is the usual minimum touch target |
| `BendayFieldCornerRadius` | 6 | |
| `BendayFieldBorderThickness`, `BendayFieldBorderFocusedThickness` | 1, 2 | |

The existing keys stay and are fed from the tokens: `FieldLabelStyle`, `FieldErrorStyle`, `FieldTextboxStyle`, `FieldTextEditorStyle`, `LabelFontSize`, `DefaultFieldControlHeight`, `DefaultFieldMargin`. New style keys: `FieldBorderStyle`, `FieldPickerStyle`, `FieldListStyle`, `FieldValueLabelStyle` (WPF already has the last one), `BendayPrimaryButtonStyle`, `BendayPageStyle`.

Contrast, computed from the hex values:

| Pair | Ratio |
| --- | --- |
| Body text on field, light / dark | 15.7 / 14.2 |
| Muted text on page, light / dark | 5.1 / 6.7 |
| Muted text on field, light / dark | 5.7 / 6.0 |
| Error text on field, light / dark | 6.5 / 6.2 |
| Focus border on field, light / dark | 5.1 / 7.9 |
| Muted text on disabled field, light / dark | 4.6 / 7.4 |
| Primary button text, light / dark | 5.1 / 5.1 |
| Amber on paper | 1.75, decoration only |

A unit test will compute these from the theme dictionaries, so a later palette change that breaks contrast fails the build.

## How themes are packaged and merged

What is there today, checked in the repo:

- `Benday.Presentation/Styles/Styles.xaml` holds the styles. The app has to merge it in `App.xaml` and also declare `NotVisibilityValueConverterInstance`, or the controls throw at load.
- The MAUI controls use `StaticResource`, so a style cannot change after the control is built. The WPF controls already use `DynamicResource`.
- The MAUI controls have no shared base class. WPF has `FieldControlBase`, which loads the default styles itself.

Proposed files in `Benday.Presentation` (MAUI):

```
Themes/Tokens.xaml        sizes, the same in every theme
Themes/BendayLight.xaml   the color roles
Themes/BendayDark.xaml    the color roles
Styles/Styles.xaml        the Field*Style keys, reading tokens through DynamicResource
```

Setup becomes one call:

```csharp
builder.UseMauiApp<App>()
       .UseBendayPresentation();              // follows the system theme

// or
       .UseBendayPresentation(o => o.Theme = BendayTheme.Dark);
```

That call merges the dictionaries into the application's resources, registers the converters under their existing keys, and registers the handler changes described below. At run time, `BendayTheme.Apply(BendayTheme.Dark)` swaps the color dictionary, and every control follows because the styles use `DynamicResource`. A custom theme is a resource dictionary that defines the color roles.

An app that still merges `Styles/Styles.xaml` by hand keeps working: `Styles.xaml` will merge the tokens and the light theme itself. Keys an app defines in its own resources win over the library's, as they do today.

Where the code goes matters. `Benday.Presentation` has no Android target, so anything with platform code has to live in `Benday.Presentation.Controls`, which targets all four platforms. So `UseBendayPresentation()` (dictionaries, converters, theme switching) goes in `Benday.Presentation`, and the handler changes go in `Benday.Presentation.Controls` behind `UseBendayControls()`, which calls the first.

## Tier 2: the library draws the field border

Each MAUI control gets the same structure:

```xml
<Border x:Name="_FieldBorder" Style="{DynamicResource FieldBorderStyle}">
    <Entry x:Name="_Textbox" ... />
</Border>
```

A new MAUI `FieldControlBase : ContentView` (the counterpart of the WPF one) owns the state logic. It listens to the inner control's focus events and to `IsValid` and `IsEnabled` on the bound view model, and moves `_FieldBorder` between four visual states. When more than one applies, the order is Disabled, then Invalid, then Focused, then Normal. `FieldBorderStyle` defines what each state looks like, so an app can restyle the states without touching the controls.

The inner controls are private subclasses (`BorderlessEntry`, `BorderlessEditor`), and the handler changes apply only to those types. An `Entry` the app uses elsewhere keeps its native look.

| Platform | Change to remove the native border | Check |
| --- | --- | --- |
| Android | Clear the `EditText` background and its tint | The underline also carries the focus color; confirm nothing is left after clearing |
| iOS and Mac Catalyst | `UITextField.BorderStyle = None`; `UITextView` has no border | The Mac Catalyst focus ring |
| Windows | `BorderThickness = 0` and a transparent background on the `TextBox` | WinUI draws an accent line under a focused `TextBox` from theme resources; it may need resource overrides |

These are from general MAUI knowledge. Each row gets checked on the real platform before it is called done. I can build Android and Windows targets but can only run Android headless at best; iOS, Mac Catalyst and Windows need your machines or screenshots from you.

`LabelField` has no input, so it gets tokens only.

## Themed message box

`Benday.Presentation/MessageBoxMessageManager.cs` calls `Shell.Current.CurrentPage.DisplayAlertAsync(...)`, which is a native alert and also fails in an app that does not use Shell.

Add `ThemedMessageManager : IMessageManager` next to it. It pushes a modal page with a dimmed background and a card in the middle (title, message, one primary button), styled from the tokens, and completes its task when the user dismisses it. It finds the current page through the application's window, so it works with or without Shell. No new package dependency.

`IMessageManager` does not change, so no view model changes. `MessageBoxMessageManager` stays as it is for apps that want the native alert.

## The seams

| Surface | Plan |
| --- | --- |
| Message boxes | `ThemedMessageManager`, above |
| Template purple in the demo | Replace `Primary` (`#512BD4`) in the demo's `Colors.xaml` and the three values in `Platforms/Android/Resources/values/colors.xml` |
| Platform tint (cursor, selection handles, switch and checkbox accents) | Document the one-time setting per platform in the README and do it in the demo. The library cannot set Android's `colors.xml` for an app |
| Picker's open list | Ours, and themed, through `ModalPicker`. See "Picker" below |
| ListboxField selection highlight | Themed through `CollectionView` visual states, if decision 6 is yes |
| Shell chrome | A `BendayShellStyle` the app can opt into; shown in the demo |
| Native dialogs in the wrong theme | Following the system theme by default avoids it. The README says so for apps that force a theme |
| Permission prompts, file pickers, share sheets, keyboard | Left alone |

## Picker

`ComboboxField` wraps the stock MAUI `Picker` today. That has two problems: the `Picker` corrupts selections when the field is re-bound to another view model (dotnet/maui#41308, measured on 10.0.20 through 11.0.20, fix merged upstream but unreleased), and its open list is native, so the theme stops at the edge of the field.

4.0 replaces it inside `ComboboxField` with a control of our own. 3.x stays as it is, with the documented known issue and no workaround.

**The control.** `Benday.Presentation.Controls.ModalPicker`, public so it can also be used on its own:

- `ItemsSource` and a two-way `SelectedItem`, as plain bindable properties with no reset logic. That is the design of `CustomPicker` in MauiPickerBug, which kept every selection when I ran it against `SingleSelectListViewModel`.
- `ItemDisplayBinding`, so an item shows the property you choose. `ComboboxField` will show what it shows today; how the current control displays an item (`ToString()` or `Text`) gets checked first so nothing changes by accident.
- Closed, it is a field like `TextboxField`: the same border, the same four states, the selected text and a chevron.
- Opened, it presents a modal list styled from the tokens: a title (the field's label), the items with the current one marked, and a way to cancel. It reuses the modal page from `ThemedMessageManager`. No anchored dropdown.
- Follows `IsEnabled`. Keyboard: Enter or Space opens, arrows move, Enter chooses, Escape cancels. Screen readers get the label, the current value and the role. `AutomationId`s on the parts, for UI tests.

**In `ComboboxField`.** The `Picker` element is replaced by `ModalPicker`. The control's public surface (`LabelText` and the bound view model) does not change, so no app XAML or view model changes.

**What changes for users.** The open list is no longer the platform's: no wheel on iOS, no system dialog on Android, no flyout on Windows. Anything that reached into `ComboboxField` to find the `Picker` breaks.

**Going back to `Picker` later.** You want the release notes to say that `ComboboxField` will likely return to the stock `Picker` once the MAUI fix has shipped. So the swap is kept to that one element, and `ModalPicker` stays in the package as its own control either way. One thing to weigh when that time comes: going back also brings back the native open list, which the theme cannot reach. The fix is on MAUI's `net11` branch only, so net10 would still need `ModalPicker`.

**Tests.** A `ComboboxFieldFixture` runs the re-binding sequence from MauiPickerBug (apple, banana, none, apple, banana) against the real control and checks every selection, plus a user pick that has to survive further re-binding.

## WPF

If decision 2 is "in 4.0":

- The same token keys and the same two themes in `Benday.Presentation.Wpf/Themes/`. WPF has no theme-follows-system support built in, so the WPF side gets `BendayTheme.Apply(...)` and the app chooses.
- `FieldTextboxStyle` and the others get control templates with the same four states, using triggers on focus, `IsEnabled` and the view model's `IsValid`. The controls already use `DynamicResource`, so no control changes are needed for switching.
- `FieldControlBase` keeps loading the defaults when the app has not defined `FieldLabelStyle`.
- A `ThemedMessageManager` as a styled window. `MessageBoxMessageManager` stays.
- The WPF demo gets a theme switch, as a dropdown and not the MAUI demo's toggle button (Ben, 2026-12-29). The choices are Light and Dark, since WPF cannot follow the system; a System choice joins them if the WPF `BendayTheme` ever supports it. The demo also gets a Theme status pill like the MAUI one.
- The WPF demo already has the MAUI demo's layout (cards, wrapping action buttons, status pills). Its page, card and pill colors are hardcoded in `MainWindow.xaml`, copied from the MAUI light theme; they become theme resources in this phase, and the demo's buttons take `BendayPrimaryButtonStyle`.

## Tests

- **Core and WPF:** as today, `*Fixture` classes with `AssertThat`.
- **MAUI controls:** there are no tests for them now. While checking the Picker bug I found that the real MAUI controls can be built and created on plain .NET with no workload. Adding `net10.0;net11.0` to the Controls project's targets would let a new `Benday.Presentation.Controls.UnitTests` project test state priority, that every style key and token resolves in both themes, theme switching, and the contrast ratios.
- **Demo apps:** both get a theme switch and show every control in every state through `MainPageViewModel`.
- **Not covered by tests:** how it looks on each platform. That needs eyes on a device per platform, per theme.

## Phases

Each phase ends in a pull request you can review on its own. `<TheVersion>` stays at 3.0.0 until the last one, so merging the earlier ones to `master` publishes nothing.

1. **Tokens and themes (MAUI).** Dictionaries, `UseBendayPresentation()`, `StaticResource` to `DynamicResource`, theme switching, contrast test, demo palette cleanup. No handler work.
2. **Field border and states (MAUI).** `FieldControlBase`, `Border` wrappers, visual states, handler changes, the Controls test project. (`ListView` to `CollectionView` is already done.)
3. **Themed message box (MAUI).**
4. **`ModalPicker` and the new `ComboboxField` (MAUI).** After the message box, because it reuses the modal page.
5. **WPF**, if decision 2 is "in 4.0".
6. **Release.** READMEs (the known-issue note becomes "fixed in 4.0"), docfx, release notes, bump all four packages.

Phases 1 and 3 do not depend on device checks. Phases 2 and 4 do.

Held for later (Ben, 2026-12-29), not in any phase yet:

- **A status pill** like the ones in the MAUI demo's status row. Try it in phase 2 as a second look for `LabelField` before adding a sixth control; it needs that phase's `Border` wrapper and visual states.
- **A `BendayShellStyle`** next to `BendayPageStyle`, for the navy title bar and themed tab bar the demo sets on its own Shell style. Not a title bar control: on MAUI the bar belongs to Shell or `NavigationPage`.

## Version

4.0.0 for all four packages. It is a major version because the default look changes, the MAUI controls' visual tree changes (anything that reaches into a control by structure breaks), `ComboboxField` no longer opens the native picker, and field height goes from 32 to 44.

The Controls release notes will include, in substance: "ComboboxField now uses ModalPicker in place of the MAUI Picker, because of dotnet/maui#41308. It will likely go back to Picker once a MAUI release contains the fix." 

If you want to try it in your own apps before 4.0.0, a prerelease such as `4.0.0-preview.1` needs a small csproj change first: `AssemblyVersion` is built as `$(TheVersion).0`, which is not valid with a suffix. Note that the deploy job pushes whatever version is on `master`, prerelease or not.
