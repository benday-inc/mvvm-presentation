namespace Benday.Presentation.UnitTests;

public class ExceptionHandlingRelayCommandFixture
{
    private readonly FakeMessageManager _Messages = new();

    [Fact]
    public void Execute_RunsTheAction()
    {
        var callCount = 0;
        var sut = new ExceptionHandlingRelayCommand(_Messages, () => callCount++);

        sut.Execute(null);

        AssertThat.AreEqual(1, callCount, "The action should run once.");
        _Messages.Exceptions.ShouldBeEmpty("No exception should be shown.");
    }

    [Fact]
    public void Execute_WhenTheActionThrows_ShowsTheExceptionAndDoesNotThrow()
    {
        var expected = new InvalidOperationException("boom");
        var sut = new ExceptionHandlingRelayCommand(_Messages, () => throw expected);

        AssertThat.DoesNotThrow(() => sut.Execute(null), "Execute should swallow the exception.");

        var actual = _Messages.Exceptions.ShouldHaveSingleElement("One exception should be shown.");
        AssertThat.AreSame(expected, actual, "The exception shown should be the one thrown.");
    }

    [Fact]
    public void CanExecute_WithoutACanExecuteFunction_IsAlwaysTrue()
    {
        var sut = new ExceptionHandlingRelayCommand(_Messages, () => { });

        AssertThat.IsTrue(sut.CanExecute(null), "CanExecute");
    }

    [Fact]
    public void CanExecute_AsksTheCanExecuteFunctionEachTime()
    {
        var allowed = false;
        var sut = new ExceptionHandlingRelayCommand(_Messages, () => { }, () => allowed);

        AssertThat.IsFalse(sut.CanExecute(null), "CanExecute while not allowed");

        allowed = true;

        AssertThat.IsTrue(sut.CanExecute(null), "CanExecute once allowed");
    }

    [Fact]
    public void NotifyCanExecuteChanged_RaisesCanExecuteChanged()
    {
        var sut = new ExceptionHandlingRelayCommand(_Messages, () => { });
        var raisedCount = 0;
        sut.CanExecuteChanged += (sender, e) => raisedCount++;

        sut.NotifyCanExecuteChanged();

        AssertThat.AreEqual(1, raisedCount, "CanExecuteChanged should be raised once.");
    }

    [Fact]
    public void Constructor_NullArguments_Throw()
    {
        AssertThat.Throws<ArgumentNullException>(
            () => new ExceptionHandlingRelayCommand(null!, () => { }), "null message manager");
        AssertThat.Throws<ArgumentNullException>(
            () => new ExceptionHandlingRelayCommand(_Messages, null!), "null action");
    }
}
