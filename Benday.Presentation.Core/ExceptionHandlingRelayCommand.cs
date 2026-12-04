using CommunityToolkit.Mvvm.Input;
using System;
using System.Linq;

namespace Benday.Presentation;

/// <summary>
/// A relay command that handles exceptions by showing them to the user. This class wraps an existing action and
/// executes it when the command is invoked. If the action throws an exception, the exception is caught and is shown via IMessageManager.ShowMessage().
/// </summary>
public class ExceptionHandlingRelayCommand : IRelayCommand
{
    /// <summary>
    /// The message manager instance to use for showing exceptions.
    /// </summary>
    private IMessageManager _MsgManager;

    /// <summary>
    /// The action to execute when the command is invoked.
    /// </summary>
    private readonly Action _Action;

    /// <summary>
    /// Optional function that decides whether the command can run.
    /// </summary>
    private readonly Func<bool>? _CanExecute;

    /// <summary>
    /// Creates a new instance of the <see cref="ExceptionHandlingRelayCommand"/> class.
    /// </summary>
    /// <param name="msgManager">Instance of IMessageManager to use</param>
    /// <param name="execute">The action to perform</param>
    /// <exception cref="ArgumentNullException"></exception>
    public ExceptionHandlingRelayCommand(IMessageManager msgManager, Action execute)
        : this(msgManager, execute, null)
    {
    }

    /// <summary>
    /// Creates a new instance of the <see cref="ExceptionHandlingRelayCommand"/> class
    /// that can be enabled and disabled.
    /// </summary>
    /// <param name="msgManager">Instance of IMessageManager to use</param>
    /// <param name="execute">The action to perform</param>
    /// <param name="canExecute">Returns true when the command can run. Call
    /// <see cref="NotifyCanExecuteChanged"/> when the answer changes. Null means always.</param>
    /// <exception cref="ArgumentNullException"></exception>
    public ExceptionHandlingRelayCommand(IMessageManager msgManager, Action execute, Func<bool>? canExecute)
    {
        _Action = execute ?? throw new ArgumentNullException(nameof(execute), $"{nameof(execute)} is null.");
        _MsgManager = msgManager ?? throw new ArgumentNullException(nameof(msgManager), $"{nameof(msgManager)} is null.");
        _CanExecute = canExecute;
    }

    /// <summary>
    /// Raised by <see cref="NotifyCanExecuteChanged"/> to tell the view to ask CanExecute again.
    /// </summary>
    public event EventHandler? CanExecuteChanged;

    /// <summary>
    /// Returns true if the command can be executed.
    /// </summary>
    /// <param name="parameter"></param>
    /// <returns>The result of the canExecute function, or true when none was supplied.</returns>
    public bool CanExecute(object? parameter)
    {
        return _CanExecute == null || _CanExecute();
    }

    /// <summary>
    /// Executes the action and handles any exceptions by showing them to the user.
    /// </summary>
    /// <param name="parameter"></param>
    public void Execute(object? parameter)
    {
        try
        {
            _Action.Invoke();
        }
        catch (Exception ex)
        {
            HandleException(ex);
        }
    }

    /// <summary>
    /// Raises <see cref="CanExecuteChanged"/>.
    /// </summary>
    public void NotifyCanExecuteChanged()
    {
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }

    private void HandleException(Exception ex)
    {
        _MsgManager.ShowMessage(ex);
    }
}
