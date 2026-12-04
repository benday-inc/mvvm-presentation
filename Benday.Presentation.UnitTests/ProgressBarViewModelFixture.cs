namespace Benday.Presentation.UnitTests;

public class ProgressBarViewModelFixture
{
    [Fact]
    public void ShowThenHide_IsReportedThroughPropertyChanged()
    {
        var sut = new ProgressBarViewModel();
        var tester = new ProgressBarViewModelTester(sut);

        sut.ProgressBarMessage = "Working...";
        sut.IsProgressBarVisible = true;
        sut.IsProgressBarVisible = false;

        tester.AssertProgressBarWasVisibleAndEndedInvisible();
        tester.AssertMessage("Working...");
    }

    [Fact]
    public void CancelOperationCommand_RaisesOnCancelRequested()
    {
        var sut = new ProgressBarViewModel();
        var raisedCount = 0;
        sut.OnCancelRequested += (sender, e) => raisedCount++;

        sut.CancelOperationCommand.Execute(null);

        AssertThat.AreEqual(1, raisedCount, "OnCancelRequested should be raised once.");
    }

    [Fact]
    public void CancelOperationCommand_WithNoSubscriber_DoesNotThrow()
    {
        var sut = new ProgressBarViewModel();

        AssertThat.DoesNotThrow(() => sut.CancelOperationCommand.Execute(null),
            "Cancelling with nobody listening should be harmless.");
    }
}
