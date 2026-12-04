namespace Benday.Presentation.UnitTests;

/// <summary>
/// An IMessageManager that remembers what it was asked to show.
/// </summary>
public class FakeMessageManager : IMessageManager
{
    public List<Exception> Exceptions { get; } = new();

    public List<(string Message, string Title)> Messages { get; } = new();

    public Task ShowMessage(Exception ex)
    {
        Exceptions.Add(ex);

        return Task.CompletedTask;
    }

    public Task ShowMessage(string message, string title)
    {
        Messages.Add((message, title));

        return Task.CompletedTask;
    }
}
