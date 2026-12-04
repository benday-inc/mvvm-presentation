using System.Windows;

namespace Benday.Presentation.Wpf.UnitTests;

public class MessageBoxMessageManagerFixture
{
    /// <summary>
    /// Records what would have been shown, so no real message box blocks the test run.
    /// </summary>
    private class RecordingMessageManager : MessageBoxMessageManager
    {
        public List<(string Message, string Title, MessageBoxImage Image)> Shown { get; } = new();

        protected override void ShowMessageBox(string message, string title, MessageBoxImage image)
        {
            Shown.Add((message, title, image));
        }
    }

    [Fact]
    public async Task ShowMessage_String_ShowsAnInformationBox()
    {
        var sut = new RecordingMessageManager();

        await sut.ShowMessage("Saved.", "Done");

        var shown = sut.Shown.ShouldHaveSingleElement("One message box should be shown.");
        AssertThat.AreEqual("Saved.", shown.Message, "Message");
        AssertThat.AreEqual("Done", shown.Title, "Title");
        AssertThat.AreEqual(MessageBoxImage.Information, shown.Image, "Image");
    }

    [Fact]
    public async Task ShowMessage_Exception_ShowsItsMessageAsAnError()
    {
        var sut = new RecordingMessageManager();

        await sut.ShowMessage(new InvalidOperationException("It broke."));

        var shown = sut.Shown.ShouldHaveSingleElement("One message box should be shown.");
        AssertThat.AreEqual("It broke.", shown.Message, "Message");
        AssertThat.AreEqual("Error", shown.Title, "Title");
        AssertThat.AreEqual(MessageBoxImage.Error, shown.Image, "Image");
    }

    [Fact]
    public async Task ShowMessage_NullException_ShowsNothing()
    {
        var sut = new RecordingMessageManager();

        await sut.ShowMessage((Exception)null!);

        sut.Shown.ShouldBeEmpty("A null exception should not show a message box.");
    }

    [Fact]
    public void IsAnIMessageManager()
    {
        IMessageManager sut = new RecordingMessageManager();

        AssertThat.IsNotNull(sut, "MessageBoxMessageManager should implement IMessageManager.");
    }
}
