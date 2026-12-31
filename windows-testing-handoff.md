# Windows testing handoff: 4.1.0

The `field-input-and-validation` branch was written and tested on a Mac (2026-12-31). The
Core, demo view model and .NET MAUI tests pass there, and the Mac Catalyst demo was tried by
hand. Everything that needs Windows is untested. This is the list of what to run and what
to look for. Delete this file before merging.

`field-input-and-validation-plan.md` is the design.

## What has not run anywhere

- `Benday.Presentation.Wpf.UnitTests`. It compiles on the Mac; no test in it has run since
  the change. Seven tests are new and the WPF controls behind every older test changed.
- The WPF demo app.
- The .NET MAUI demo on Windows.

## 1. Build and run the tests

```powershell
git fetch
git checkout field-input-and-validation
dotnet build Benday.Presentation-Wpf.slnx
dotnet test --solution Benday.Presentation-Wpf.slnx
```

Expected: every test passes. On the Mac the counts were 444 for `Benday.Presentation.UnitTests`
(222 on each of .NET 10 and 11) and 19 for `Benday.Presentation.DemoApp.UnitTests`.

The new WPF tests, all in `FieldControlFixture`:

| Test | What it proves |
| --- | --- |
| `TextboxField_IntFieldWithTextThatIsNotANumber_ShowsTheInputErrorAndKeepsTheValue` | the bug fix |
| `TextboxField_WhenTheValueIsSetFromCode_ReplacesTextThatDidNotParse` | setting `Value` rewrites the text |
| `TextboxField_WhenItLosesFocus_ShowsTheValueInTheFieldsFormat` | "007" becomes "7" on leaving the field |
| `FieldControl_ShowsAFailedRule` | a rule's message reaches the control |
| `LabelText_ComesFromTheViewModel` | all five controls show and follow the view model's label |
| `LabelText_OnTheControl_WinsOverTheViewModel` | the control's own label wins; empty falls back |
| `LabelText_ComesFromAListViewModel` | the list view models' label |

To run only that class:

```powershell
dotnet test --project Benday.Presentation.Wpf.UnitTests/Benday.Presentation.Wpf.UnitTests.csproj -- --filter-class "*FieldControlFixture"
```

The MAUI tests also run on Windows, with the MAUI workload:

```powershell
dotnet test --project Benday.Presentation.Maui.UnitTests/Benday.Presentation.Maui.UnitTests.csproj
```

Expected: 152 pass (76 on each of .NET 10 and 11).

## 2. The WPF demo, by hand

```powershell
dotnet run --project Benday.Presentation.Wpf.DemoApp
```

| Do this | Expect |
| --- | --- |
| Look at the "Numbers, dates and times" card | Five fields, each with a label: Amount Field ($0.01 to $500), Double Field, Date and Time Field, Date Field (in 2027), Time Field. These labels come from the view model |
| Look at the Amount field | `$19.99` |
| Type `abc` after `123` in Int Field | "Enter a whole number." above the field; the text stays `123abc` |
| Click **View Model Summary** | Int Field is still 123 |
| Type `5000` in Int Field | "Enter a value from 0 to 1000." |
| Type `007` in Int Field, then Tab out | The text becomes `7` |
| Type `25.5` in Amount, then Tab out | `$25.50` |
| Type `119.991` in Amount | "Enter an amount with no more than 2 decimal places." |
| Type `0` in Amount | "Enter an amount from $0.01 to $500." |
| Type `250` in Double Field | "Double Field must be from 0 to 200." |
| Type `1.` then `5` in Double Field | The text is never rewritten while typing; the value ends as 1.5 |
| Type `2/3/2028` in Date Field | "Enter a date in 2027." |
| Type `not a date` in Date Field | "Enter a date." |
| Type `4:05 PM` in Time Field | No message |
| Click **Toggle Validation Errors** twice | Every field shows the message, then loses it. A field with its own error keeps that error |
| Click **Toggle Visibility** and **Toggle Enabled** | The new fields follow, like the old ones |

Things to watch for that only show by hand:

- **The caret while typing.** Type slowly in the middle of a number. The caret should stay
  where it is. A caret that jumps to the start or end means the binding is rewriting the
  text box on each key.
- **Typing a decimal point.** WPF text boxes bound to numbers are known for eating the
  point. Here the text box is bound to a string, so `1.` should stay as `1.`.
- **Binding errors in the debug output.** Running under the debugger, a line about
  `LabelText` not found on a view model is expected for a view model that has no such
  property (the control falls back to no label). Any other new binding error is not.

## 3. The .NET MAUI demo on Windows, by hand

`-t:Run` does not recompile on Windows, so build first.

```powershell
dotnet build Benday.Presentation.DemoApp -f net11.0-windows10.0.19041.0
dotnet build Benday.Presentation.DemoApp -t:Run -f net11.0-windows10.0.19041.0
```

Run the same table as the WPF demo. The Mac Catalyst build passed these by hand: the input
error, the range messages, `25.5` becoming `$25.50` on leaving the field, the
decimal-places error and the labels from the view model.

Nothing in `ListboxField` changed, so its Windows-only checks (one highlight on the
selected row; Tab stops once per list) are not needed for this change.

## 4. Culture, if there is time

Parsing and formatting use the current culture. With Windows set to German (Germany):

- Double Field shows `98,6` and takes `101,25`.
- Amount shows `19,99 €` and takes `25,5`.

The unit tests cover this with `de-DE` and `ja-JP`; this is only to see it on screen.

## What to report back

- The test totals from step 1, and the name and output of any failure.
- Any row in the tables that did not behave as expected, with what happened.
- Caret jumps, eaten characters or new binding errors.

## After it passes

Open a pull request to `master`. Merging publishes 4.1.0 of all four packages, because
`<TheVersion>` changed. 4.0.0 is already unlisted on nuget.org.

## Results

Run 2026-12-31 on Ben's Windows machine (Windows 11 ARM64, 200% scaling, English (United
States)), at commit `9a8c68f`. The hand tests were typed with real keys.

### 1. Build and tests

Everything passes. The WPF solution and the MAUI demo's Windows target build with 0
warnings and 0 errors.

| Project | Result |
| --- | --- |
| `Benday.Presentation.UnitTests` | 444 pass (222 on each of .NET 10 and 11) |
| `Benday.Presentation.DemoApp.UnitTests` | 19 pass |
| `Benday.Presentation.Wpf.UnitTests` | 112 pass (56 on each of .NET 10 and 11), the seven new tests among them |
| `Benday.Presentation.Maui.UnitTests` | 152 pass (76 on each of .NET 10 and 11) |

### 2 and 3. The WPF demo and the .NET MAUI demo on Windows

Every row of the table behaved as written, in both demos:

- The five labels on the "Numbers, dates and times" card, and `$19.99` in Amount.
- Int Field: `123abc` shows "Enter a whole number." and the summary still says 123; `5000`
  shows "Enter a value from 0 to 1000."; `007` becomes `7` on Tab.
- Amount: `25.5` becomes `$25.50` on Tab; `119.991` and `0` show their messages.
- Double Field: `250` shows "Double Field must be from 0 to 200."; `1.` stays `1.` and the
  value ends as 1.5.
- Date Field: `2/3/2028` shows "Enter a date in 2027."; `not a date` shows "Enter a date."
- Time Field: `4:05 PM` shows no message.
- Toggle Validation Errors shows the message on every field and takes it away again; Int
  Field, holding `123x`, kept "Enter a whole number." through both.
- Toggle Visibility and Toggle Enabled: the new fields follow.

The things that only show by hand:

- **The caret:** typing in the middle of a number (`50`, Left, `1`, `2` gives `5120`) left
  the caret where it was, in both demos.
- **The decimal point:** not eaten in either demo.
- **Binding errors:** not checked. The demos were run without a debugger.

### 4. Culture

Not done. It needs Windows set to German, which is a system setting the session did not
change.

### Found along the way

- **The summary's "Visible:" line was wrong for the two lists.** It printed
  `Benday.Presentation.SingleSelectListViewModel`, because `MainPageViewModel` appended
  `viewModel.ToString()` where it meant `viewModel.IsVisible.ToString()`. Fixed in
  `f34557f`. No test covers that line.
- **`End` in a .NET MAUI text field on Windows also scrolls the page to the bottom.** It
  looks like the page jumping when an error appears, but the error does not move the page.
  Not checked against 4.0, so it may predate this branch. The WPF demo was not tried.

### Also pushed from Windows

- `4729ca2` adds three Windows screenshots to `assets/images` and a row for them under
  Demo Applications in `README.md`: the .NET MAUI demo in light and dark, and the WPF demo.
  The macOS, iOS and Android screenshots still show the 4.0 demo, without the "Numbers,
  dates and times" card; they need a Mac to retake.

### Back on the Mac

- The two macOS screenshots were retaken and show the new card. They are cropped above the
  Label card and the tab bar, because the page no longer fits on the screen in one piece.
- The iOS screenshots (light and dark, iPhone 17 Pro simulator) and the Android screenshot
  (the `demo-phone` emulator) were retaken too. Each is scrolled to the "Numbers, dates and
  times" card.
- `ShowSummaryCommand_ShowsWhetherEachFieldAndListIsVisible` now covers the summary's
  "Visible:" lines, so the fix in `f34557f` has a test.

No pull request has been opened.
