# Handoff: Benday.Presentation 4.0, after Windows testing

Updated 2026-12-30 at the end of a Claude Code session on Ben's Windows machine. It replaces the handoff written 2026-12-29 for that session. Read `CLAUDE.md` and `theming-plan.md` first; this file is the state of the work. The Windows testing is done; `windows-testing.md` has the detail.

## Where things are

| Repo | Branch | State |
| --- | --- | --- |
| benday-inc/mvvm-presentation | `claude/wizardly-meitner-1h8tb5` | Pushed through `14375c9`. No pull request. `master` untouched. |
| benday-inc/MauiPickerBug | `claude/picker-fix-status` | Pushed. No pull request. `master` untouched. Docs only. |

All four packages are still at `<TheVersion>` 3.0.0. **Do not change it** until the release phase: a merge to `master` with a new version publishes to NuGet. Pushing this branch publishes nothing.

CI has never run on this branch, because it only runs on pull requests. Ben has not said yes to opening one.

## What is on the branch

Theming phase 1 (themes, `BendayTheme`, `UseBendayPresentation()`, the MAUI test project) was done in a Linux container. On 2026-12-29 it was checked on Ben's Mac and these went on top:

1. **`ListboxField` is a `CollectionView` with themed rows.** It was a `ListView`, which MAUI has deprecated; the MAUI solution now builds with no warnings on the Mac. The list sizes to its rows, so give the field a `HeightRequest` for a long list. The item template: each row draws its own background and text from the theme, and its own selection from the item's `IsSelected` (a `BoxView` shown when selected, colored `BendayDividerColor`). The template covers the platform's selection highlight, so the control's is the only one. A disabled list is dimmed to half opacity. Rows use `LabelFontSize` and truncate.
2. **`LabelField` shows its `LabelText`.** It did not implement `ILabeledField`, so a label set from XAML never arrived and it always showed "LABEL TEXT". This bug predates 4.0.
3. **`TextboxField` and `TextEditorField` no longer hardcode a bold label.** The other three controls never did.
4. **The primary button is blue.** `BendayPrimaryButtonBackgroundColor` is `#0072BB` with white text in both themes, in place of navy in light and amber in dark.
5. **`SelectableCollectionViewModel<T>` has `IsVisible` and `ValidationMessage`** and implements `IVisibleField`. They moved down from `SingleSelectListViewModel`. `IsValid` and `IsEnabled` were already on the base class.
6. **The MAUI demo was reworked.** `MainPage` is a scrolling form of cards with a wrapping row of action buttons and a status row (visibility, enabled, validation, theme). The cards go side by side from 700 wide. The Shell title bar is navy in both themes. The About page is a centered column. The template's Open Sans is no longer applied, so text uses the platform font. The splash is the BDC mark with www.benday.com. iOS and Mac Catalyst got a `UIApplicationSceneManifest` and a `SceneDelegate`, which the 27 SDKs require.
7. **`MainPageViewModel` has status properties** (`AreFieldsVisible`, `AreFieldsEnabled`, `AreValidationErrorsVisible` and a text version of each), and its toggles now reach `MiscellaneousItems`.

On 2026-12-29 and 2026-12-30 it was checked on Ben's Windows machine and these went on top:

8. **The solutions are `.slnx` files.** `Benday.Presentation-Wpf.slnx` and `Benday.Presentation-Maui.slnx` replace the `.sln` files; the CI workflow and the docs point at them.
9. **The MAUI demo's window caption follows the theme on Windows** (`App.xaml.cs`, commit `6978005`).
10. **The WPF combobox greys its text when disabled, and the WPF demo has the MAUI demo's layout**: cards, wrapping action buttons and the status pills (commit `7e67246`). Its page, card and pill colors are hardcoded in `MainWindow.xaml`, copied from the MAUI light theme. The theme dropdown planned for it is in `theming-plan.md` under WPF.
11. **`ListboxField` has Windows-only code** (`#if WINDOWS` in `ListboxField.xaml.cs`), all of it hung off the platform list in `HandlerChanged`. The other platforms are unchanged, and none of it has an automated test, since it only runs against the real Windows list.
    - **One tab stop per list** (`8c32cc6`). Shift+Tab from a row used to stop on the list as a whole before leaving it.
    - **The first selected row has the theme's color** (`e679134`). WinUI's own selected-row tint is cleared for the list.
    - **Tab and Shift+Tab land on the selected row** (`14375c9`), not on the first row.
12. **A disabled field keeps its colors and is dimmed** (2026-12-30). Disabled text used to be close to unreadable in the dark theme. The cause was not the theme: the implicit styles in the MAUI project template (the demo's `Resources/Styles/Styles.xaml`, and any app made from the template) turn disabled text dark gray, and a control with a `Field*Style` still took those states. Every `Field*Style` now has its own `Normal` and `Disabled` states: the textbox, editor, combobox and label field value go to half opacity, as the list already did, and the labels do not change. The list's row text has empty states for the same reason. This is cross-platform XAML; it was looked at on Windows only, in both themes.

## What has been verified, and where

| Check | Result |
| --- | --- |
| Core tests | Pass on .NET 10 and 11 on the Mac (268 across both targets) |
| MAUI tests | Pass on .NET 10 and 11 on the Mac (56 per target) |
| Demo view model tests | Pass on the Mac (14) |
| Library builds | Plain and Mac Catalyst targets build on .NET 10 and 11; iOS on .NET 11 only. The .NET 10 iOS and all Android targets were not built |
| Demo on Mac Catalyst | Runs; looked at in light and dark, valid and invalid, enabled and disabled |
| Demo on iPhone 17 Pro simulator (iOS 26.5) | Runs; looked at in portrait and landscape, light and dark |
| MAUI solution on Windows | Builds with 0 warnings and 0 errors, including both Windows targets (`net10.0-windows10.0.19041.0`, `net11.0-windows10.0.19041.0`). MAUI tests pass (59 per target), last run 2026-12-30 with the disabled-field change |
| Demo on Windows (MAUI and WPF) | Ben ran both on 2026-12-29, before the `CollectionView` change: looks good. The checklist below was then worked through in the Windows session |
| `CollectionView` `ListboxField` on Windows | The ten checks in `windows-testing.md` pass, three of them after the fixes in item 11. Checked in the MAUI demo with real mouse and keyboard input on Windows 11 ARM64 at 200% scaling |
| Demo on Android | Ben ran it on 2026-12-29: looks good. Run again on the Mac's Android 16 emulator after the `CollectionView` change: the lists select, follow the theme and size to their rows |

## What has not been verified

- **Nothing from the Windows session is unchecked on the other platforms.** On 2026-12-30, at `178e898`, the MAUI solution was rebuilt on the Mac (0 warnings, 0 errors, so the Windows-only code compiles out cleanly) and the MAUI tests pass (59 per target). The disabled-field states were looked at in the demo on Mac Catalyst, the iPhone 17 Pro simulator and the Android 16 emulator: disabled fields and lists are dimmed and readable in the dark theme (and in light on Mac Catalyst), and on Mac Catalyst a field that was disabled follows the theme after it is enabled again.
- **Row text truncation on Windows.** The demo's item text is shorter than a row at every width the page lays out, so the ellipsis never came up.
- The .NET 10 iOS targets were not built on the Mac.

The checklist below is the first Windows pass. It is kept for reference; it has been done.

## Windows checklist

Run these in order and fix what they turn up.

1. **Build and test the WPF solution.** This also covers the Core change.

   ```bash
   dotnet build Benday.Presentation-Wpf.slnx
   dotnet test --solution Benday.Presentation-Wpf.slnx
   ```

2. **Build the MAUI solution.** The Windows targets (`net10.0-windows10.0.19041.0`, `net11.0-windows10.0.19041.0`) only exist on Windows, so this is their first build. It also builds the iOS, Mac Catalyst and Android targets, which need the `maui` workload; if a workload is missing, `dotnet workload restore` installs it.

   ```bash
   dotnet build Benday.Presentation-Maui.slnx
   ```

3. **Run the MAUI tests.**

   ```bash
   dotnet test --project Benday.Presentation.Maui.UnitTests/Benday.Presentation.Maui.UnitTests.csproj
   ```

4. **Run the MAUI demo on Windows and look at it.**

   ```bash
   dotnet build Benday.Presentation.DemoApp -t:Run -f net11.0-windows10.0.19041.0
   ```

   - The list rows: text and background in light and dark, and that the selected row is highlighted once, not twice. On iOS and Mac Catalyst the row template hides the platform highlight; WinUI may draw its own as well (the list is a `CollectionView`, not yet run on Windows). Also check that clicking a row selects it and that a disabled list ignores clicks.
   - "Change Listbox Selection" moves the highlight, and a row that was selected goes back to the normal row color after the theme changes.
   - "Toggle Enabled" dims both lists and disables every field. "Toggle Visibility" hides every control, including the second listbox.
   - "Toggle Validation Errors" shows a message on every control, including the second listbox.
   - The status row follows each toggle.
   - The title bar. The demo's Shell style has a WinUI-only setter (`Shell.ForegroundColor` is `Primary` on WinUI), which was left alone and is now blue on a navy bar.
   - The action buttons wrap, and the two columns of cards collapse to one when the window is narrow.
   - The About page, and that its three links open.
   - The splash image.
   - Field heights: `Entry` and `Picker` should be 44, `Editor` at least 100.

5. **Run the WPF demo.**

   ```bash
   dotnet run --project Benday.Presentation.Wpf.DemoApp
   ```

   It should look as it did. One behavior changed through the shared view model: its toggles now also disable and hide the miscellaneous items list, and mark it invalid.

6. **Android, if an emulator is set up.** Never built or run.

## Known open items

- **Android, small things.** The system navigation bar at the bottom stays light in the dark theme. Two action buttons lose the end of their text on a phone ("Change Listbox Selection" shows as "Change Listbox", "Update Label Field" as "Update Label").
- **Empty cards.** With everything hidden, the demo's "Text" and "Label" cards stay on screen as empty boxes.
- **The WPF demo has no theme switch** and its colors are hardcoded. It has the layout and the status pills now; the dropdown and the theme resources are WPF-phase work in `theming-plan.md`.
- **`ListboxField` leans on WinUI internals on Windows.** The three fixes depend on the platform list being a WinUI `ItemsView` with `ItemContainer` rows and on its `ItemContainerSelected*Background` resource keys. A MAUI or Windows App SDK update that changes those would bring the old behavior back without a build error; rerun checks 1 and 9 in `windows-testing.md` after one.
- **The Notes editor has square corners** while the other fields are rounded. Phase 2 (native borders) covers it.
- **The selected row reuses `BendayDividerColor`.** A dedicated color role is Ben's call.
- **User-facing READMEs and release notes say nothing about themes.** That is the release phase.

## Decisions Ben has made

- **4.0 is the route.** No workaround for the Picker bug (dotnet/maui#41308) ships in 3.x.
- **No view model guard** against the Picker bug in Core. Do not reintroduce it.
- **Custom picker in 4.0.** `ComboboxField` will use a new `ModalPicker` (plan phase 4). The release notes must say it will likely go back to `Picker` once a MAUI release contains the fix.
- **Blue buttons and the platform font** (2026-12-29): Ben said they look a lot better than navy/amber and Open Sans.
- **`IsVisible` on the base list view model** (2026-12-29): Ben asked for it.
- **A status pill control and a `BendayShellStyle` are held for later** (2026-12-29). They are noted under the phases in `theming-plan.md`. A title bar control is not planned.
- The other decisions at the top of `theming-plan.md` still stand on the recommended answers and are provisional. The ones most likely to change are the resting border colors and the palette, which was sampled from rendered slides.

## Things worth knowing

- **Dictionary order is the override mechanism.** `BendayTheme` inserts its dictionaries at the front of the application's merged dictionaries; anything the app defines under the same key wins.
- **Do not use a trigger to change a themed property.** When a trigger's setter is undone, the property stops following `DynamicResource`. The list rows use a `BoxView` overlay for selection for that reason; `ListboxField_RowThatWasSelectedStillFollowsTheTheme` covers it. **A visual state has the same problem** (tried 2026-12-30): a `Disabled` state that set `TextColor` and `BackgroundColor` from `DynamicResource` left the field on the old theme's colors once it was enabled again. So the disabled states only set `Opacity`, and phase 2's disabled look (`BendayFieldDisabledBackgroundColor`) will need another mechanism; `FieldThatWasDisabled_StillFollowsTheTheme` covers it.
- **`Benday.Presentation.DemoApp/Platforms/` is matched by a `platforms/` rule in `.gitignore`** on case-insensitive file systems. A new file there needs `git add -f`.
- **`dotnet test` prints nothing for a project that has not been built** since its csproj changed. Build it once, then test.
- **On Windows, `dotnet build <demo> -t:Run` does not recompile.** Run a plain `dotnet build Benday.Presentation.DemoApp -f net11.0-windows10.0.19041.0` first, then the `-t:Run` line.
- **On Windows the `CollectionView` is not a `ListView`.** Its platform view is `MauiItemsView`, a WinUI `ItemsView`, and each row is an `ItemContainer`. `ListViewItem...` resource keys do nothing. `windows-testing.md` records what was tried and what crashed.
- **On the Mac, builds for Apple platforms needed `-p:ValidateXcodeVersion=false`** because Xcode was 27.3 and the SDK expected 27.2. It does not apply on Windows.

## Next steps

Windows is done. What is left:

1. Go through the decisions in `theming-plan.md` with Ben.
2. Ask Ben whether to open a pull request. It would be the first CI run.
3. Phase 2: native borders, the `Border` wrapper, visual states, a MAUI `FieldControlBase`.
4. Phase 3: `ThemedMessageManager`. Phase 4: `ModalPicker`. Phase 5: WPF. Phase 6: release.

## Out of scope unless Ben asks

- Commenting or opening anything on dotnet/maui.
- Changing `<TheVersion>` or publishing.
- Merging to `master`.
