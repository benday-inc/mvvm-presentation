using System.Diagnostics;
using System.Windows;

namespace Benday.Presentation.Wpf;

/// <summary>
/// Implementation of IMessageManager that shows messages to the user with a WPF MessageBox.
/// It can be called from any thread: the message box is shown on the application's UI thread
/// and is owned by the active window, so it appears in front of it.
/// </summary>
public class MessageBoxMessageManager : IMessageManager
{
    /// <summary>
    /// Shows an exception's message in a message box titled "Error" and writes the
    /// full exception to the trace output.
    /// </summary>
    public async Task ShowMessage(Exception ex)
    {
        if (ex is null)
        {
            Trace.TraceError("MessageBoxMessageManager got a call to ShowMessage(ex) with a null exception.");
        }
        else
        {
            Trace.TraceError(ex.ToString());

            await ShowMessage(ex.Message, "Error", MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Shows a message in a message box. The returned task completes when the user closes it.
    /// </summary>
    public Task ShowMessage(string message, string title = "Info")
    {
        return ShowMessage(message, title, MessageBoxImage.Information);
    }

    private Task ShowMessage(string message, string title, MessageBoxImage image)
    {
        var dispatcher = Application.Current?.Dispatcher;

        if (dispatcher == null || dispatcher.CheckAccess() == true)
        {
            ShowMessageBox(message, title, image);

            return Task.CompletedTask;
        }
        else
        {
            return dispatcher.InvokeAsync(() => ShowMessageBox(message, title, image)).Task;
        }
    }

    /// <summary>
    /// Shows the message box. Always called on the UI thread when there is an application.
    /// Override this to show messages some other way (a custom dialog, a toast).
    /// </summary>
    protected virtual void ShowMessageBox(string message, string title, MessageBoxImage image)
    {
        var owner = GetOwnerWindow();

        if (owner == null)
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, image);
        }
        else
        {
            MessageBox.Show(owner, message, title, MessageBoxButton.OK, image);
        }
    }

    private static Window? GetOwnerWindow()
    {
        var app = Application.Current;

        if (app == null)
        {
            return null;
        }

        var active = app.Windows.OfType<Window>().FirstOrDefault(x => x.IsActive);

        if (active != null)
        {
            return active;
        }

        var main = app.MainWindow;

        // a window that has never been shown cannot own a dialog
        return main != null && main.IsLoaded ? main : null;
    }
}
