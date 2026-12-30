# Windows testing: the ListboxField on CollectionView

Written 2026-12-29 for a Claude Code session on Ben's Windows machine. Read `CLAUDE.md` first. `handoff.md` has the wider state of the branch; this file is one job.

## What changed

Commit `af59f94` on `claude/wizardly-meitner-1h8tb5` moved the MAUI `ListboxField` from `ListView` (deprecated) to `CollectionView`, and added the `Microsoft.Maui.Controls` package reference to the MAUI test project. It was checked on Mac Catalyst, the iPhone simulator and the Android emulator. It has not been built or run on Windows.

Nothing else on the branch is new since Ben's last Windows pass. WPF was not touched.

## Rules

- Do not change `<TheVersion>`, merge to `master`, publish, or open a pull request.
- Fix what you find, commit and push to this branch, and record the results at the bottom of this file.
- If a fix would change how the control behaves on the other platforms, stop and write down the options for Ben instead.

## Steps

1. Get the branch.

   ```bash
   git fetch origin
   git checkout claude/wizardly-meitner-1h8tb5
   git pull
   ```

2. Build the MAUI solution without incremental build, so every warning shows. Expect 0 errors. On the Mac it gives 0 warnings; list any warning Windows adds, with its code and project.

   ```bash
   dotnet build Benday.Presentation-Maui.slnx --no-incremental
   ```

3. Run the MAUI tests. Expect 56 passing on each of net10.0 and net11.0.

   ```bash
   dotnet test --project Benday.Presentation.Maui.UnitTests/Benday.Presentation.Maui.UnitTests.csproj
   ```

4. Run the MAUI demo and look at the two lists in the "Pickers and lists" card.

   ```bash
   dotnet build Benday.Presentation.DemoApp -t:Run -f net11.0-windows10.0.19041.0
   ```

## What to look at

| # | Check | Expected |
| --- | --- | --- |
| 1 | Click a row in each list | That row is highlighted, and only once. WinUI may draw its own selection (a background, a border, or an accent bar at the left edge) on top of the control's. This is the most likely problem. |
| 2 | Hover and press a row | No WinUI hover or pressed color that fights the theme. A subtle one is fine; say what you see. |
| 3 | "Change Listbox Selection" button | The highlight in the first list moves to the next item. |
| 4 | "Toggle Light / Dark Theme", with a row selected | Rows, text, dividers and the highlight all change. Then change the selection: the row that was selected has the normal row color, not the other theme's. |
| 5 | "Toggle Enabled" | Both lists are dimmed, and clicking a row does not change the selection. Toggle back and clicking works again. |
| 6 | "Toggle Visibility" and "Toggle Validation Errors" | Both lists hide and show; both show a validation message. |
| 7 | List height | Each list is as tall as its seven rows, with no scrollbar inside it and no large empty area under it. The page scrolls, not the list. |
| 8 | Row height and dividers | Rows are about 44 high with a thin line between them, like the other platforms. |
| 9 | Keyboard | Tab reaches the list, and the arrow keys move the selection. Note if they do not; do not fix it without asking. |
| 10 | Resize the window narrow, then wide | Rows keep the full width of the card; long text truncates with an ellipsis. |

## If WinUI draws its own selection

The control lives in `Benday.Presentation.Controls/ListboxField.xaml`. Each row is a `Grid` that draws its own background and a `BoxView` shown when the item's `IsSelected` is true. It declares empty `Normal` and `Selected` visual states so MAUI adds no selection color of its own.

Things to try, smallest first:

1. In the `Selected` visual state, set the row's `BackgroundColor` to `Transparent`. Check item 4 again afterwards: a setter that is undone can stop a property following `DynamicResource`, which is why the selection is a `BoxView` and not a trigger.
2. Override the WinUI list resources for this control only (for example `ListViewItemBackgroundSelected` and the selection indicator brushes), in Windows-only code in the Controls project (`#if WINDOWS`; the project has no `Platforms` folder).

Do not set `SelectionMode="None"` and handle taps by hand: that loses keyboard selection.

## Results

Run 2026-12-29 on Windows 11 ARM64 at 200% scaling, at `3cee4e9`. The demo was the `net11.0-windows10.0.19041.0` build. Rows were clicked, hovered and driven from the keyboard with real input; the action buttons were pressed through UI Automation.

| # | Result | Notes |
| --- | --- | --- |
| Build | Pass | 0 errors, 0 warnings, with `--no-incremental`. Both Windows targets of `Benday.Presentation` and `Benday.Presentation.Controls` built, and the demo's `net11.0-windows10.0.19041.0`. |
| Tests | Pass | 56 passed on net10.0 and 56 on net11.0. |
| 1 | Pass, after a fix | A clicked row is highlighted once: no accent bar, no border, no second background. The first row selected in each list was about 4% darker than any row selected after it. Fixed; see below. |
| 2 | Pass | No hover color and no pressed color in either theme. |
| 3 | Pass | The highlight moves to the next item. |
| 4 | Pass | Rows, text, dividers and the highlight all change. After the selection moves, the row that was selected has the new theme's normal row color. |
| 5 | Pass | Both lists are dimmed and a click does not change the selection; clicking works again after toggling back. In the dark theme the disabled row text is almost unreadable, which is the known "disabled text in dark is very faint" item, not new. |
| 6 | Pass | Both lists hide, and come back at full height. Both show the validation message. |
| 7 | Pass | Each list is seven rows tall, with no scrollbar inside it and no empty area under it. The page scrolls. |
| 8 | Pass | Rows are 44 high (88 pixels at 200%) with a one-unit line between them. |
| 9 | Pass, after a fix | The arrow keys move the selection. Tab forward went straight to a row, but Shift+Tab from a row stopped on the list as a whole (a focus rectangle around all seven rows, where the arrow keys do nothing) before leaving it. Fixed; see below. Tab landed on the first row of a list, not its selected row. Fixed as well; see below. |
| 10 | Pass, truncation not seen | At 400 wide and at full width the rows fill the card. The demo's item text is shorter than a row at every width the page lays out, so the ellipsis never came up; below about 300 wide the page itself is clipped at the right edge instead of shrinking. |

The darker first row: the row that is selected when a list first appears (and, in a list that starts with nothing selected, the first row the user selects) measured about 206, 205, 200 in the light theme. Any row selected after that measured about 214, 214, 206, which is `BendayDividerColor` (`#D8D5D0`). Those are read from JPEG screenshots, so they are a few units off. On Windows each row is a WinUI `ItemContainer` (the CollectionView's platform view is `MauiItemsView`, a WinUI `ItemsView`, not a `ListView`). Its template has a rectangle named `PART_CommonVisual` on top of the row's content, and WinUI fills it with `ItemContainerSelectedBackground` (`#09000000`) when the row is selected.

Changes made, with commit ids:

The extra tab stop (Ben asked for this one). On Windows the CollectionView's platform view is `MauiItemsView`, a WinUI `ItemsView`, which is a tab stop itself and hands focus on to a row when Tab reaches it going forward, but keeps it going backward. `ListboxField.xaml.cs` now has Windows-only code (`#if WINDOWS`) that listens to the platform list's `GettingFocus`: when focus arrives on the list, going backward, from one of its own rows, it moves focus on to the previous control. Checked in the demo with real keys: Tab, Tab, Tab from the Notes field reaches the combobox, the first list and the second list; Shift+Tab goes back through the first list to the combobox, one stop each; the arrow keys work at every stop. Setting `IsTabStop = false` on the platform list does not work: the list turns it back on after it loads, and holding it at false with a property-changed callback crashes the app on the first Tab.

The darker first row (Ben asked for this one too). `ListboxField.xaml.cs` now sets `ItemContainerSelectedBackground`, `ItemContainerSelectedPointerOverBackground` and `ItemContainerSelectedPressedBackground` to transparent brushes in the platform list's `Resources`, in the same Windows-only code. The row selected at startup now measures 214, 214, 206, the same as one selected later. Checked with real input afterwards: click, press and hold, arrow keys, the theme switch, and the enabled and visibility toggles all still work, with no hover or pressed tint. Two things that do not work: the `ListViewItemBackground...` keys from step 2 under "If WinUI draws its own selection" do nothing, because the rows are not `ListViewItem`s; and one brush object shared by several keys, with `ItemContainerPointerOverBackground` and `ItemContainerPressedBackground` set as well, crashed the app at startup, so each key gets its own brush and those two keys are left alone.

Tab lands on the selected row (Ben asked for this one too). The platform list sends keyboard focus that comes in from outside to its "current" row, which is the first row until the user has been in the list, and does not follow the selection. The same `GettingFocus` handler now notices keyboard focus arriving on a row from outside the list and, once that focus change is done, moves focus to the selected row. Checked in the demo with real keys: Tab from the combobox lands on the selected row and the first Down or Up arrow moves from there; Shift+Tab from the second list lands on the first list's selected row; it follows a selection made by the Change Listbox Selection button; a list with nothing selected still gets focus on its first row; a mouse click still selects the clicked row. One thing that does not work: redirecting the focus change itself to the selected row (`TrySetNewFocusedElement`) puts focus there, but the list's current row stays the first one, so the next arrow key starts from the first row.

Questions for Ben:

None open.
