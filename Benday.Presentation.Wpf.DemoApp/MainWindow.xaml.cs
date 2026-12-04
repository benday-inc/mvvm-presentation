using System.Windows;
using Benday.Presentation.DemoApp.Api.ViewModels;

namespace Benday.Presentation.Wpf.DemoApp;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        // The view model knows nothing about WPF. It asks for an IMessageManager
        // and this one answers with a MessageBox.
        DataContext = new MainPageViewModel(new MessageBoxMessageManager());
    }
}
