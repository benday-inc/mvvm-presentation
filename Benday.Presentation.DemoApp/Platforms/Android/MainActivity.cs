using Android.App;
using Android.Content.PM;
using Android.Content.Res;
using Android.OS;
using AndroidX.Core.View;

namespace Benday.Presentation.DemoApp;
[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        UseLightStatusBarIcons();
    }

    public override void OnConfigurationChanged(Configuration newConfig)
    {
        base.OnConfigurationChanged(newConfig);

        UseLightStatusBarIcons();
    }

    // MAUI picks the status bar's icon color from the light or dark theme. The bar
    // behind the icons is navy in both, so in the light theme they were black on navy.
    private void UseLightStatusBarIcons()
    {
        if (Window != null)
        {
            var controller = WindowCompat.GetInsetsController(Window, Window.DecorView);

            if (controller != null)
            {
                controller.AppearanceLightStatusBars = false;
            }
        }
    }
}
