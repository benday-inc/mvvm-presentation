using System;

namespace Benday.Presentation.UnitTests;

public class MessageBoxViewModelTester : NotifyPropertyChangedTester
{
    public MessageBoxViewModelTester(IViewModelBase viewModel) : base(viewModel)
    {
        ViewModelInstance = viewModel;

        ViewModelInstance.MessageBoxRequested +=
            new MessageBoxEventHandler(_ViewModelInstance_MessageBoxRequested);
    }

    public bool WasMessageBoxRequested { get; set; }

    public MessageBoxEventArgs? LastEventArgs { get; set; }

    private void _ViewModelInstance_MessageBoxRequested(object sender, MessageBoxEventArgs args)
    {
        WasMessageBoxRequested = true;

        LastEventArgs = args;
    }

    public IViewModelBase ViewModelInstance { get; }

    public void AssertException<T>() where T : Exception
    {
        AssertThat.IsNotNull(LastEventArgs, "LastEventArgs was null.");
        AssertThat.IsNotNull(LastEventArgs.Exception, "Did not receive an exception.");
        AssertThat.IsOfType<T>(LastEventArgs.Exception, "Exception was not the expected type.");
    }

    public void AssertMessage(string expectedMessage)
    {
        AssertThat.IsNotNull(LastEventArgs, "LastEventArgs was null.");
        AssertThat.AreEqual(expectedMessage, LastEventArgs.Message, "Message was not correct.");
    }

    public void AssertMessage(string expectedMessage, bool expectedIsUnexpectedException)
    {
        AssertMessage(expectedMessage);
        AssertThat.AreEqual(expectedIsUnexpectedException, LastEventArgs?.IsUnexpectedException,
            "IsUnexpectedException was wrong.");
    }
}
