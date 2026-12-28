using Microsoft.Maui.Dispatching;

namespace Benday.Presentation.Maui.UnitTests;

/// <summary>
/// Gives a test a .NET MAUI Application without a device: a dispatcher that runs
/// everything at once, and a new Application as Application.Current.
/// </summary>
public static class MauiTestApplication
{
    /// <summary>
    /// Creates a new application and makes it the current one. The theme goes back to
    /// following the system, which is light unless the test says otherwise.
    /// </summary>
    public static Application Create()
    {
        DispatcherProvider.SetCurrent(new ImmediateDispatcherProvider());

        var application = new Application();

        Application.Current = application;

        application.UserAppTheme = AppTheme.Light;

        BendayTheme.Apply(BendayTheme.System);

        return application;
    }

    public sealed class ImmediateDispatcherProvider : IDispatcherProvider
    {
        private static readonly ImmediateDispatcher _instance = new();

        public IDispatcher? GetForCurrentThread()
        {
            return _instance;
        }

        private sealed class ImmediateDispatcher : IDispatcher
        {
            public bool IsDispatchRequired => false;

            public bool Dispatch(Action action)
            {
                action();
                return true;
            }

            public bool DispatchDelayed(TimeSpan delay, Action action)
            {
                action();
                return true;
            }

            public IDispatcherTimer CreateTimer()
            {
                throw new NotSupportedException();
            }
        }
    }
}
