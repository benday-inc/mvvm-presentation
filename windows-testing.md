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

Fill this in.

| # | Result | Notes |
| --- | --- | --- |
| Build | | |
| Tests | | |
| 1 | | |
| 2 | | |
| 3 | | |
| 4 | | |
| 5 | | |
| 6 | | |
| 7 | | |
| 8 | | |
| 9 | | |
| 10 | | |

Changes made, with commit ids:

Questions for Ben:
