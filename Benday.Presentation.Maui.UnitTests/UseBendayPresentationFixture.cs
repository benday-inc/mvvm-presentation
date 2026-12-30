using Microsoft.Maui.Hosting;
using Microsoft.Extensions.DependencyInjection;

namespace Benday.Presentation.Maui.UnitTests;

public class UseBendayPresentationFixture
{
    private sealed class TestApp : Application
    {
        public TestApp()
        {
            // what an App.xaml would hold
            Resources["FieldLabelStyle"] = OwnLabelStyle;
        }

        public static Style OwnLabelStyle { get; } = new Style(typeof(Label));
    }

    private static Application Build(Action<BendayPresentationOptions>? configure = null)
    {
        MauiTestApplication.Create();

        var builder = MauiApp.CreateBuilder();

        builder.UseMauiApp<TestApp>().UseBendayPresentation(configure);

        var app = builder.Build();

        return (Application)app.Services.GetRequiredService<IApplication>();
    }

    [Fact]
    public void LoadsTheThemeWhenTheApplicationIsCreated()
    {
        var application = Build();

        application.ShouldBeOfType<TestApp>("The application should still be the app's own class.");
        AssertThat.IsTrue(application.Resources.TryGetValue("BendayTextColor", out _),
            "Expected the theme's colors in the application's resources.");
        AssertThat.IsTrue(application.Resources.TryGetValue("FieldTextboxStyle", out _),
            "Expected the field styles in the application's resources.");
        AssertThat.AreSame(BendayTheme.System, BendayTheme.Selected, "The default theme should be System.");
    }

    [Fact]
    public void StartsWithTheThemeFromTheOptions()
    {
        var application = Build(options => options.Theme = BendayTheme.Dark);

        application.Resources.TryGetValue("BendayTextColor", out var actual);

        AssertThat.AreSame(BendayTheme.Dark, BendayTheme.Current, "The theme from the options should be current.");
        AssertThat.AreEqual(Color.FromArgb("#FFFFFF"), (Color)actual, "Wrong text color for the dark theme.");
    }

    [Fact]
    public void KeepsAStyleTheApplicationDefines()
    {
        var application = Build();

        application.Resources.TryGetValue("FieldLabelStyle", out var actual);

        AssertThat.AreSame(TestApp.OwnLabelStyle, actual, "The application's own style should win.");
    }

    [Fact]
    public void BeforeUseMauiApp_Throws()
    {
        var builder = MauiApp.CreateBuilder();

        var actual = Assert.Throws<InvalidOperationException>(() => builder.UseBendayPresentation());

        AssertThat.IsTrue(actual.Message.Contains("after UseMauiApp"),
            "The message should say to call it after UseMauiApp.");
    }
}
