using CommunityToolkit.Mvvm.Input;
using System.ComponentModel;

namespace Benday.Presentation;

/// <summary>
/// An async relay command that handles exceptions by showing them to the user. It wraps an
/// async action and awaits it when the command is invoked. If the action throws, the exception
/// is caught and shown via IMessageManager.ShowMessage(). While the action is running,
/// <see cref="IsRunning"/> is true and (by default) the command cannot be executed again.
/// </summary>
public class ExceptionHandlingAsyncRelayCommand : IAsyncRelayCommand
{
    private readonly IMessageManager _MsgManager;
    private readonly Func<Task> _Action;
    private readonly AsyncRelayCommand _Command;

    /// <summary>
    /// Creates a new instance of the <see cref="ExceptionHandlingAsyncRelayCommand"/> class.
    /// </summary>
    /// <param name="msgManager">Instance of IMessageManager to use</param>
    /// <param name="execute">The async action to perform</param>
    /// <exception cref="ArgumentNullException"></exception>
    public ExceptionHandlingAsyncRelayCommand(IMessageManager msgManager, Func<Task> execute)
        : this(msgManager, execute, null)
    {
    }

    /// <summary>
    /// Creates a new instance of the <see cref="ExceptionHandlingAsyncRelayCommand"/> class
    /// that can be enabled and disabled.
    /// </summary>
    /// <param name="msgManager">Instance of IMessageManager to use</param>
    /// <param name="execute">The async action to perform</param>
    /// <param name="canExecute">Returns true when the command can run. Call
    /// <see cref="NotifyCanExecuteChanged"/> when the answer changes. Null means
    /// whenever the action is not already running.</param>
    /// <exception cref="ArgumentNullException"></exception>
    public ExceptionHandlingAsyncRelayCommand(
        IMessageManager msgManager, Func<Task> execute, Func<bool>? canExecute)
    {
        _MsgManager = msgManager ?? throw new ArgumentNullException(nameof(msgManager), $"{nameof(msgManager)} is null.");
        _Action = execute ?? throw new ArgumentNullException(nameof(execute), $"{nameof(execute)} is null.");

        _Command = canExecute == null ?
            new AsyncRelayCommand(ExecuteAndHandleExceptionsAsync) :
            new AsyncRelayCommand(ExecuteAndHandleExceptionsAsync, canExecute);
    }

    private async Task ExecuteAndHandleExceptionsAsync()
    {
        try
        {
            await _Action();
        }
        catch (Exception ex)
        {
            await _MsgManager.ShowMessage(ex);
        }
    }

    /// <summary>
    /// Raised when the answer from <see cref="CanExecute"/> may have changed,
    /// including when the action starts and finishes.
    /// </summary>
    public event EventHandler? CanExecuteChanged
    {
        add { _Command.CanExecuteChanged += value; }
        remove { _Command.CanExecuteChanged -= value; }
    }

    /// <summary>
    /// Raised when <see cref="IsRunning"/> or <see cref="ExecutionTask"/> change.
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged
    {
        add { _Command.PropertyChanged += value; }
        remove { _Command.PropertyChanged -= value; }
    }

    /// <summary>
    /// The task for the most recent execution, if any.
    /// </summary>
    public Task? ExecutionTask => _Command.ExecutionTask;

    /// <summary>
    /// Always false: the wrapped action does not take a cancellation token.
    /// </summary>
    public bool CanBeCanceled => _Command.CanBeCanceled;

    /// <summary>
    /// Always false: the wrapped action does not take a cancellation token.
    /// </summary>
    public bool IsCancellationRequested => _Command.IsCancellationRequested;

    /// <summary>
    /// True while the action is running.
    /// </summary>
    public bool IsRunning => _Command.IsRunning;

    /// <summary>
    /// Does nothing: the wrapped action does not take a cancellation token.
    /// </summary>
    public void Cancel()
    {
        _Command.Cancel();
    }

    /// <summary>
    /// Returns true if the command can be executed. False while the action is running.
    /// </summary>
    public bool CanExecute(object? parameter)
    {
        return _Command.CanExecute(parameter);
    }

    /// <summary>
    /// Starts the action without waiting for it. Exceptions are shown to the user, never thrown.
    /// </summary>
    public void Execute(object? parameter)
    {
        _Command.Execute(parameter);
    }

    /// <summary>
    /// Runs the action and returns a task that completes when it has finished, after any
    /// exception has been shown to the user. The returned task does not fault.
    /// </summary>
    public Task ExecuteAsync(object? parameter)
    {
        return _Command.ExecuteAsync(parameter);
    }

    /// <summary>
    /// Raises <see cref="CanExecuteChanged"/>.
    /// </summary>
    public void NotifyCanExecuteChanged()
    {
        _Command.NotifyCanExecuteChanged();
    }
}
