namespace Benday.Presentation.UnitTests;

public class SelectableItemFixture
{
    [Fact]
    public void Constructor_TextOnly_UsesTheTextForValueAndTooltip()
    {
        var sut = new SelectableItem(true, "Canada");

        AssertThat.IsTrue(sut.IsSelected, "IsSelected");
        AssertThat.AreEqual("Canada", sut.Text, "Text");
        AssertThat.AreEqual("Canada", sut.Value, "Value");
        AssertThat.AreEqual("Canada", sut.TooltipText, "TooltipText");
    }

    [Fact]
    public void Constructor_WithIntValue_SetsIdAndValue()
    {
        var sut = new SelectableItem(false, "Canada", 7);

        AssertThat.AreEqual(7, sut.Id, "Id");
        AssertThat.AreEqual("7", sut.Value, "Value");
    }

    [Fact]
    public void ToString_ReturnsText()
    {
        AssertThat.AreEqual("Canada", new SelectableItem(false, "Canada").ToString(), "ToString");
    }

    [Fact]
    public void IsSelected_RaisesPropertyChangedOnlyWhenTheValueChanges()
    {
        var sut = new SelectableItem(false, "Canada");
        var tester = new NotifyPropertyChangedTester(sut);

        sut.IsSelected = false;
        sut.IsSelected = true;
        sut.IsSelected = true;

        tester.AssertChangeCount(nameof(sut.IsSelected), 1);
    }
}
