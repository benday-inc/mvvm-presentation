using System.Runtime.ExceptionServices;
using System.Windows.Threading;

namespace Benday.Presentation.Wpf.UnitTests;

/// <summary>
/// WPF controls can only be created on a single-threaded-apartment thread, and xunit
/// runs tests on thread pool threads. This runs a test body on a fresh STA thread and
/// rethrows whatever it throws, so assertion failures surface as normal.
/// </summary>
public static class StaThread
{
    public static void Run(Action action)
    {
        ExceptionDispatchInfo? failure = null;

        var thread = new Thread(() =>
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                failure = ExceptionDispatchInfo.Capture(ex);
            }
            finally
            {
                Dispatcher.CurrentDispatcher.InvokeShutdown();
            }
        });

        thread.SetApartmentState(ApartmentState.STA);
        thread.IsBackground = true;
        thread.Start();
        thread.Join();

        failure?.Throw();
    }

    /// <summary>
    /// Lets queued binding and layout work run, the way it would between two user actions.
    /// </summary>
    public static void DoEvents()
    {
        Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
    }
}
