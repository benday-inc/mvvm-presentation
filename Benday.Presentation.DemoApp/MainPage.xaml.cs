
using Benday.Presentation.DemoApp.Api.ViewModels;

namespace Benday.Presentation.DemoApp;

public partial class MainPage : ContentPage
{
    /// <summary>
    /// The page width from which the two groups of cards sit side by side.
    /// </summary>
    private const double TwoColumnWidth = 700;

    private MessageBoxMessageManager _MessageManager = new();
    private bool? _IsTwoColumns;

    public MainPage()
    {
        InitializeComponent();

        this.BindingContext = new MainPageViewModel(_MessageManager);

        ArrangeCards(false);

        // the theme follows the device until the button is used
        _ThemeStatus.Text = Application.Current?.RequestedTheme == AppTheme.Dark ? "Dark" : "Light";
    }

    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);

        if (width > 0)
        {
            ArrangeCards(width >= TwoColumnWidth);
        }
    }

    private void ArrangeCards(bool twoColumns)
    {
        if (_IsTwoColumns == twoColumns)
        {
            return;
        }

        _IsTwoColumns = twoColumns;

        _Cards.ColumnDefinitions.Clear();
        _Cards.RowDefinitions.Clear();

        _Cards.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
        _Cards.RowDefinitions.Add(new RowDefinition(GridLength.Auto));

        if (twoColumns)
        {
            _Cards.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
        }
        else
        {
            _Cards.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        }

        Grid.SetColumn(_SecondCards, twoColumns ? 1 : 0);
        Grid.SetRow(_SecondCards, twoColumns ? 0 : 1);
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

        _ThemeStatus.Text = goDark ? "Dark" : "Light";
    }
}
