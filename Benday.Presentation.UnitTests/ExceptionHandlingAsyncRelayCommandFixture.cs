namespace Benday.Presentation.UnitTests;

public class ExceptionHandlingAsyncRelayCommandFixture
{
    private readonly FakeMessageManager _Messages = new();

    [Fact]
    public async Task ExecuteAsync_AwaitsTheAction()
    {
        var finished = false;
        var sut = new ExceptionHandlingAsyncRelayCommand(_Messages, async () =>
        {
            await Task.Yield();
            finished = true;
        });

        await sut.ExecuteAsync(null);

        AssertThat.IsTrue(finished, "The action should have finished by the time ExecuteAsync completes.");
        _Messages.Exceptions.ShouldBeEmpty("No exception should be shown.");
    }

    [Fact]
    public async Task ExecuteAsync_WhenTheActionThrowsAfterAnAwait_ShowsTheExceptionAndDoesNotFault()
    {
        var expected = new InvalidOperationException("boom");
        var sut = new ExceptionHandlingAsyncRelayCommand(_Messages, async () =>
        {
            await Task.Yield();
            throw expected;
        });

        await sut.ExecuteAsync(null);

        var actual = _Messages.Exceptions.ShouldHaveSingleElement("One exception should be shown.");
        AssertThat.AreSame(expected, actual, "The exception shown should be the one thrown.");
    }

    [Fact]
    public async Task ExecuteAsync_WhenTheActionThrowsBeforeAnyAwait_ShowsTheException()
    {
        var sut = new ExceptionHandlingAsyncRelayCommand(
            _Messages, () => throw new InvalidOperationException("boom"));

        await sut.ExecuteAsync(null);

        _Messages.Exceptions.ShouldHaveSingleElement("One exception should be shown.");
    }

    [Fact]
    public async Task Execute_StartsTheActionAndShowsItsException()
    {
        var sut = new ExceptionHandlingAsyncRelayCommand(_Messages, async () =>
        {
            await Task.Yield();
            throw new InvalidOperationException("boom");
        });

        sut.Execute(null);

        AssertThat.IsNotNull(sut.ExecutionTask, "Execute should start a task.");
        await sut.ExecutionTask;

        _Messages.Exceptions.ShouldHaveSingleElement("One exception should be shown.");
    }

    [Fact]
    public async Task WhileRunning_IsRunningIsTrueAndCanExecuteIsFalse()
    {
        var gate = new TaskCompletionSource();
        var sut = new ExceptionHandlingAsyncRelayCommand(_Messages, () => gate.Task);
        var canExecuteChangedCount = 0;
        sut.CanExecuteChanged += (sender, e) => canExecuteChangedCount++;

        AssertThat.IsTrue(sut.CanExecute(null), "CanExecute before running");
        AssertThat.IsFalse(sut.IsRunning, "IsRunning before running");

        var running = sut.ExecuteAsync(null);

        AssertThat.IsTrue(sut.IsRunning, "IsRunning while the action is in flight");
        AssertThat.IsFalse(sut.CanExecute(null), "CanExecute while the action is in flight");

        gate.SetResult();
        await running;

        AssertThat.IsFalse(sut.IsRunning, "IsRunning after finishing");
        AssertThat.IsTrue(sut.CanExecute(null), "CanExecute after finishing");
        AssertThat.IsTrue(canExecuteChangedCount >= 2,
            "CanExecuteChanged should be raised when the action starts and when it finishes.");
    }

    [Fact]
    public void CanExecute_AsksTheCanExecuteFunction()
    {
        var allowed = false;
        var sut = new ExceptionHandlingAsyncRelayCommand(_Messages, () => Task.CompletedTask, () => allowed);

        AssertThat.IsFalse(sut.CanExecute(null), "CanExecute while not allowed");

        allowed = true;

        AssertThat.IsTrue(sut.CanExecute(null), "CanExecute once allowed");
    }

    [Fact]
    public void Constructor_NullArguments_Throw()
    {
        AssertThat.Throws<ArgumentNullException>(
            () => new ExceptionHandlingAsyncRelayCommand(null!, () => Task.CompletedTask), "null message manager");
        AssertThat.Throws<ArgumentNullException>(
            () => new ExceptionHandlingAsyncRelayCommand(_Messages, null!), "null action");
    }
}
