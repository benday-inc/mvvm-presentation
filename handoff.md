# Handoff: Benday.Presentation 4.0 (themes and the Picker bug)

Written 2026-12-29 for a new Claude Code session on Ben's Mac. It replaces the handoff of 2026-12-27. Read `CLAUDE.md` and `theming-plan.md` first; this file is the state of the work and what to do next.

## Where things are

| Repo | Branch | State |
| --- | --- | --- |
| benday-inc/mvvm-presentation | `claude/wizardly-meitner-1h8tb5` | Pushed. No pull request. `master` untouched. |
| benday-inc/MauiPickerBug | `claude/picker-fix-status` | Pushed. No pull request. `master` untouched. |

All four packages are still at `<TheVersion>` 3.0.0. **Do not change it** until the release phase: a merge to `master` with a new version publishes to NuGet.

## What has been done

### MauiPickerBug (one commit, docs only)

- README: a status note, rows for the three upstream fix PRs, an 11.0.20 row in the affected-versions table, source links for the Benday.Presentation packages.
- `CustomPicker.xaml`: the header comment cites dotnet/maui#41308.
- The "11.0.10 still affected" badge was left alone as the old handoff asked. 11.0.20 is now the latest release and is also affected, so Ben may want the badge updated.

### mvvm-presentation

1. **Known-issue docs** for `ComboboxField` and dotnet/maui#41308 in `README.md`, `README-for-nuget-controls.md` and a comment in `ComboboxField.xaml`.
2. **`theming-plan.md`**: the plan for 4.0, with a status section at the top.
3. **Theming phase 1**, implemented:
   - `Benday.Presentation/Themes/`: `Tokens.xaml`, `BendayLight.xaml`, `BendayDark.xaml`.
   - `Benday.Presentation/Styles/Styles.xaml`: rewritten to read the theme through `DynamicResource`.
   - `BendayTheme` (`Apply`, `Light`, `Dark`, `System`, custom themes) and `UseBendayPresentation()`.
   - The five MAUI controls use `DynamicResource` and call `BendayTheme.EnsureInitialized()` in their constructors.
   - `Benday.Presentation.Controls` gained plain `net10.0` and `net11.0` targets so the controls can be unit tested.
   - New `Benday.Presentation.Maui.UnitTests` project (51 tests), in the MAUI solution and the `maui` CI job.
   - Demo app: uses `UseBendayPresentation()`, brand colors in place of the template purple, a "Toggle Light / Dark Theme" button.

## Decisions Ben has made

- **4.0 is the route.** No workaround for the Picker bug ships in 3.x.
- **No view model guard.** A `BeforeSetSelectedItem` guard that refuses items not in the list's own `Items` does keep selections intact, but Ben considers a workaround in his library for Microsoft's bug the wrong fix. It is not in the READMEs and not in Core. Do not reintroduce it.
- **Custom picker in 4.0.** `ComboboxField` will use a new `ModalPicker` in place of the MAUI `Picker` (plan phase 4). The release notes must say that `ComboboxField` will likely go back to `Picker` once a MAUI release contains the fix.
- **Phase 1 went ahead on the recommended answers** to the decisions at the top of `theming-plan.md`. Ben has not gone through them one by one, so treat them as provisional. The ones most likely to change: the resting border colors (`#8A857C` light, `#6C83A8` dark, chosen for 3:1 contrast in place of the brand's light border and slate) and the palette itself, which was sampled from rendered slides and is not confirmed from SlideSpeaker.

## What was verified, and how

Everything was tested in a Linux cloud container with no device.

- **The Picker bug is the MAUI `Picker`'s.** A trace of a bare `Picker` bound to plain view models shows it writing an item from the new list into the old view model on every `BindingContext` change, and later a null. Same on MAUI 10.0.130 and 11.0.20.
- **`ComboboxField` reproduces it** on 10.0.20, 10.0.130, 11.0.0, 11.0.10 and 11.0.20. The symptom there is a wrong item, not a null: `SelectableCollectionViewModel` sets `IsSelected` on the foreign item it is handed and that item's real owner reacts. The library is not at fault; `CustomPicker` over the same view models keeps every selection.
- **11.0.20 does not contain the fix.** It was published 2026-12-07; the fix (dotnet/maui#42431, commit `ab1bee0`) merged to the `net11` branch on 2026-12-25. No release is named for it.
- **Phase 1:** 51 tests pass on .NET 10 and .NET 11. The Core tests still pass.

## What has not been verified

Do these first on the Mac.

1. **The demo app has never been built with these changes.** It has no Linux target.

   ```bash
   dotnet build Benday.Presentation.DemoApp -t:Run -f net11.0-maccatalyst
   ```

2. **The platform builds of the two libraries** (iOS, Mac Catalyst, Android, Windows). Only the plain `net10.0` and `net11.0` targets were built.

   ```bash
   dotnet build Benday.Presentation-Maui.sln
   ```

3. **The MAUI tests on a normal machine.**

   ```bash
   dotnet test --project Benday.Presentation.Maui.UnitTests/Benday.Presentation.Maui.UnitTests.csproj
   ```

   In the container, `dotnet test` only ran the .NET 11 target and the .NET 10 tests were run by starting the test executable directly. Check that both targets run here.
4. **How it looks.** Run the demo, use the theme button, and look at each control in light and dark, valid and invalid, enabled and disabled. Known going in: the native borders and underlines are still there (phase 2 removes them), and the rest of the demo is styled by the MAUI template's `AppThemeBinding` styles, which is why the button also sets `UserAppTheme`.
5. **`MinimumHeightRequest` 44** on `Entry` and `Picker`, and 100 on `Editor`. The old style set `Height`, which is read-only in MAUI, so the old value of 32 may never have applied. Check the fields are a sensible height.
6. **CI.** It only runs on pull requests. The `maui` job now also sets up .NET 10 and runs the MAUI tests; that workflow change has not run.

## Things worth knowing about the phase 1 code

- **Dictionary order is the override mechanism.** `BendayTheme` inserts its four dictionaries at the front of `Application.Resources.MergedDictionaries`. MAUI searches later dictionaries first, so anything the app merges, or defines directly in its resources, wins. Theme switching replaces the color dictionary in the same slot.
- **`UseBendayPresentation()` must come after `UseMauiApp<App>()`.** It wraps the `IApplication` registration so the theme is loaded as soon as the application object exists. It throws a clear error if called first.
- **The controls initialize the theme themselves**, so an app that calls nothing still works, and an `App.xaml` written for 3.x (merging `Styles.xaml`, declaring converters) still works. `LegacyApp.xaml` in the test project is that case.
- **Converters inside `{Binding}` stay `StaticResource`.** Only `Style=` references became dynamic.
- **`FieldListStyle` does not exist yet.** It waits for `ListboxField` to move from the deprecated `ListView` to `CollectionView` in phase 2.
- **User-facing READMEs and release notes are not updated for themes.** That is the release phase, so `master` does not describe an unreleased API.

## Next steps, in order

1. Run the unverified checks above and fix what they turn up.
2. Go through the decisions in `theming-plan.md` with Ben, now that he can see the result.
3. Ask Ben whether to open a pull request for this branch. He has not said yes. It would be the first CI run of the Windows, iOS and Android builds.
4. Phase 2: remove the native borders with handler changes, add the `Border` wrapper and the four visual states, a MAUI `FieldControlBase`, `ListView` to `CollectionView`. This is the phase that needs a device per platform.
5. Phase 3: `ThemedMessageManager`. Phase 4: `ModalPicker` and the new `ComboboxField`. Phase 5: WPF. Phase 6: release.

## Out of scope unless Ben asks

- Commenting or opening anything on dotnet/maui. Two findings may interest him for #41308: the `Picker` writes another view model's item before it writes null, and in his repro Item 1 probably ends up holding Item 2's "Apple" object, which a check on `Text` does not catch. The second was seen with a plain trace view model, not with his `PickerViewModel`.
- Changing `<TheVersion>` or publishing.
- Merging to `master`.

## Leftovers from the cloud session

- A personal cloud environment named `benday-maui` was created so the container could download the .NET 11 SDK. It is harmless and can be deleted in Settings.
- The scratch harness used for the Picker measurements was not committed. It compiled the real `ComboboxField.xaml` into a console project on plain .NET; the MAUI test project now does the same job properly.
