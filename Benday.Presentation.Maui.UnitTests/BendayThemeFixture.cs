namespace Benday.Presentation.Maui.UnitTests;

public class BendayThemeFixture
{
    private static readonly Color LightText = Color.FromArgb("#16233A");
    private static readonly Color DarkText = Color.FromArgb("#FFFFFF");

    private static Color ColorOf(Application application, string key)
    {
        AssertThat.IsTrue(application.Resources.TryGetValue(key, out var value),
            $"Expected the application's resources to have '{key}'.");

        return (Color)value;
    }

    [Fact]
    public void EnsureInitialized_LoadsTokensColorsStylesAndConverters()
    {
        var application = MauiTestApplication.Create();

        BendayTheme.EnsureInitialized();

        foreach (var key in new[]
        {
            "BendaySpace1", "BendayFieldHeight", "BendayTextColor", "FieldLabelStyle",
            "FieldErrorStyle", "FieldTextboxStyle", "FieldTextEditorStyle", "FieldPickerStyle",
            "FieldValueLabelStyle", "LabelFontSize", "DefaultFieldControlHeight",
            "DefaultFieldMargin", "NotVisibilityValueConverterInstance",
            "VisibilityValueConverterInstance", "BendayPrimaryButtonStyle", "BendayPageStyle"
        })
        {
            AssertThat.IsTrue(application.Resources.TryGetValue(key, out _),
                $"Expected '{key}' to be in the application's resources.");
        }
    }

    [Fact]
    public void EnsureInitialized_Twice_LoadsOnce()
    {
        var application = MauiTestApplication.Create();

        BendayTheme.EnsureInitialized();
        var expected = application.Resources.MergedDictionaries.Count;

        BendayTheme.EnsureInitialized();

        AssertThat.AreEqual(expected, application.Resources.MergedDictionaries.Count,
            "A second call should not merge the dictionaries again.");
    }

    [Fact]
    public void DefaultTheme_FollowsTheSystem()
    {
        var application = MauiTestApplication.Create();

        AssertThat.AreSame(BendayTheme.System, BendayTheme.Selected, "The default should be System.");
        AssertThat.AreSame(BendayTheme.Light, BendayTheme.Current, "A light system should give the light theme.");
        AssertThat.AreEqual(LightText, ColorOf(application, "BendayTextColor"), "Wrong text color for light.");

        application.UserAppTheme = AppTheme.Dark;

        AssertThat.AreSame(BendayTheme.Dark, BendayTheme.Current, "A dark system should give the dark theme.");
        AssertThat.AreEqual(DarkText, ColorOf(application, "BendayTextColor"), "Wrong text color for dark.");
    }

    [Fact]
    public void Apply_Dark_DoesNotFollowTheSystem()
    {
        var application = MauiTestApplication.Create();

        BendayTheme.Apply(BendayTheme.Dark);
        application.UserAppTheme = AppTheme.Light;

        AssertThat.AreSame(BendayTheme.Dark, BendayTheme.Current, "An explicit theme should stay.");
        AssertThat.AreEqual(DarkText, ColorOf(application, "BendayTextColor"), "Wrong text color.");
    }

    [Fact]
    public void Apply_ChangesAControlThatUsesADynamicResource()
    {
        MauiTestApplication.Create();
        BendayTheme.EnsureInitialized();

        var label = new Label();
        label.SetDynamicResource(Label.TextColorProperty, "BendayTextColor");

        var page = new ContentPage { Content = label };
        page.Parent = Application.Current;

        AssertThat.AreEqual(LightText, label.TextColor, "Wrong color before the change.");

        BendayTheme.Apply(BendayTheme.Dark);

        AssertThat.AreEqual(DarkText, label.TextColor, "The label should follow the theme.");

        BendayTheme.Apply(BendayTheme.Light);

        AssertThat.AreEqual(LightText, label.TextColor, "The label should follow the theme back.");
    }

    [Fact]
    public void Apply_RaisesThemeChanged_OnlyWhenTheColorsChange()
    {
        MauiTestApplication.Create();
        BendayTheme.EnsureInitialized();

        var count = 0;
        EventHandler handler = (sender, e) => count++;
        BendayTheme.ThemeChanged += handler;

        try
        {
            BendayTheme.Apply(BendayTheme.Dark);
            BendayTheme.Apply(BendayTheme.Dark);
            BendayTheme.Apply(BendayTheme.Light);
        }
        finally
        {
            BendayTheme.ThemeChanged -= handler;
        }

        AssertThat.AreEqual(2, count, "Expected one event per change of colors.");
    }

    [Fact]
    public void ApplicationResource_WinsOverTheTheme()
    {
        var application = MauiTestApplication.Create();
        application.Resources["BendayTextColor"] = Colors.Purple;

        BendayTheme.EnsureInitialized();
        BendayTheme.Apply(BendayTheme.Dark);

        AssertThat.AreEqual(Colors.Purple, ColorOf(application, "BendayTextColor"),
            "A key the application defines should win.");
    }

    [Fact]
    public void ApplicationMergedDictionary_WinsOverTheTheme()
    {
        var application = MauiTestApplication.Create();
        application.Resources.MergedDictionaries.Add(new ResourceDictionary { { "BendayTextColor", Colors.Purple } });

        BendayTheme.EnsureInitialized();
        BendayTheme.Apply(BendayTheme.Dark);

        AssertThat.AreEqual(Colors.Purple, ColorOf(application, "BendayTextColor"),
            "A dictionary the application merged should win.");
    }

    [Fact]
    public void CustomTheme_IsUsed()
    {
        var application = MauiTestApplication.Create();
        var custom = new BendayTheme("Custom", () => new ResourceDictionary { { "BendayTextColor", Colors.Green } });

        BendayTheme.Apply(custom);

        AssertThat.AreSame(custom, BendayTheme.Current, "The custom theme should be current.");
        AssertThat.AreEqual(Colors.Green, ColorOf(application, "BendayTextColor"), "Wrong color.");
    }

    [Fact]
    public void LightAndDark_DefineTheSameColorRoles()
    {
        var light = new Themes.BendayLight().Keys.OrderBy(x => x).ToList();
        var dark = new Themes.BendayDark().Keys.OrderBy(x => x).ToList();

        AssertThat.IsTrue(light.Count > 0, "The light theme should define colors.");
        AssertThat.AreEqual(string.Join(",", light), string.Join(",", dark),
            "Both themes should define the same keys.");
    }
}
