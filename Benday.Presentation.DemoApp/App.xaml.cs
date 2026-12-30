namespace Benday.Presentation.DemoApp;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var shell = new AppShell();
        var window = new Window(shell);

#if WINDOWS
        // The default caption on Windows takes its text color from the system's
        // theme, so it is dark on dark once the app switches to its dark theme
        // on a light system. A TitleBar reads the color from the theme.
        var titleBar = new TitleBar { Title = shell.Title };
        titleBar.SetDynamicResource(TitleBar.ForegroundColorProperty, "BendayTextColor");
        window.TitleBar = titleBar;
#endif

        return window;
    }
}
