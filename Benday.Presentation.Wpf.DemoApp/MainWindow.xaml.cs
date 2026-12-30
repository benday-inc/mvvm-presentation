using System.Windows;
using System.Windows.Controls;
using Benday.Presentation.DemoApp.Api.ViewModels;

namespace Benday.Presentation.Wpf.DemoApp;

public partial class MainWindow : Window
{
    /// <summary>
    /// The width from which the two groups of cards sit side by side.
    /// </summary>
    private const double TwoColumnWidth = 700;

    /// <summary>
    /// The space between the two groups of cards.
    /// </summary>
    private const double CardSpacing = 16;

    private bool? _IsTwoColumns;

    public MainWindow()
    {
        InitializeComponent();

        // The view model knows nothing about WPF. It asks for an IMessageManager
        // and this one answers with a MessageBox.
        DataContext = new MainPageViewModel(new MessageBoxMessageManager());

        ArrangeCards(false);
    }

    private void Scroller_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (e.NewSize.Width > 0)
        {
            ArrangeCards(e.NewSize.Width >= TwoColumnWidth);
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

        _Cards.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        _Cards.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        if (twoColumns)
        {
            _Cards.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        }
        else
        {
            _Cards.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        }

        Grid.SetColumn(_SecondCards, twoColumns ? 1 : 0);
        Grid.SetRow(_SecondCards, twoColumns ? 0 : 1);

        // a WPF Grid has no spacing of its own, so the gap is a margin
        _FirstCards.Margin = twoColumns ? new Thickness(0, 0, CardSpacing / 2, 0) : new Thickness(0);
        _SecondCards.Margin = twoColumns ? new Thickness(CardSpacing / 2, 0, 0, 0) : new Thickness(0, CardSpacing, 0, 0);
    }
}
