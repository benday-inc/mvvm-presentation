
using Benday.Presentation.DemoApp.Api.ViewModels;

namespace Benday.Presentation.DemoApp;

public partial class MainPage : ContentPage
{
    private MessageBoxMessageManager _MessageManager = new();

    public MainPage()
    {
        InitializeComponent();

        this.BindingContext = new MainPageViewModel(_MessageManager);
    }

    private void ToggleTheme_Clicked(object? sender, EventArgs e)
    {
        var goDark = BendayTheme.Current != BendayTheme.Dark;

        // The rest of this app is styled by the MAUI template's AppThemeBinding styles,
        // so the application's own theme moves with the Benday.Presentation theme.
        if (Application.Current != null)
        {
            Application.Current.UserAppTheme = goDark ? AppTheme.Dark : AppTheme.Light;
        }

        BendayTheme.Apply(goDark ? BendayTheme.Dark : BendayTheme.Light);
    }
}

