namespace Benday.Presentation.Maui.UnitTests;

/// <summary>
/// Checks the contrast of the built-in themes, so a change to a color that makes text or a
/// field border hard to see fails here. 4.5 is the WCAG minimum for text, 3 for the
/// boundary of an input.
/// </summary>
public class ThemeContrastFixture
{
    private const double MinimumForText = 4.5;
    private const double MinimumForBorders = 3.0;

    public static TheoryData<string, string, double> Pairs
    {
        get
        {
            return new TheoryData<string, string, double>
            {
                { "BendayTextColor", "BendayPageBackgroundColor", MinimumForText },
                { "BendayTextColor", "BendayFieldBackgroundColor", MinimumForText },
                { "BendayMutedTextColor", "BendayPageBackgroundColor", MinimumForText },
                { "BendayMutedTextColor", "BendayFieldBackgroundColor", MinimumForText },
                { "BendayMutedTextColor", "BendayFieldDisabledBackgroundColor", MinimumForText },
                { "BendayErrorTextColor", "BendayPageBackgroundColor", MinimumForText },
                { "BendayErrorTextColor", "BendayFieldBackgroundColor", MinimumForText },
                { "BendayPrimaryButtonTextColor", "BendayPrimaryButtonBackgroundColor", MinimumForText },
                { "BendayFieldBorderColor", "BendayFieldBackgroundColor", MinimumForBorders },
                { "BendayFieldBorderColor", "BendayPageBackgroundColor", MinimumForBorders },
                { "BendayFieldBorderFocusedColor", "BendayFieldBackgroundColor", MinimumForBorders },
                { "BendayFieldBorderFocusedColor", "BendayPageBackgroundColor", MinimumForBorders },
                { "BendayFieldBorderInvalidColor", "BendayFieldBackgroundColor", MinimumForBorders },
                { "BendayFieldBorderInvalidColor", "BendayPageBackgroundColor", MinimumForBorders },
            };
        }
    }

    [Theory]
    [MemberData(nameof(Pairs))]
    public void LightTheme_HasEnoughContrast(string foreground, string background, double minimum)
    {
        AssertContrast(new Themes.BendayLight(), "light", foreground, background, minimum);
    }

    [Theory]
    [MemberData(nameof(Pairs))]
    public void DarkTheme_HasEnoughContrast(string foreground, string background, double minimum)
    {
        AssertContrast(new Themes.BendayDark(), "dark", foreground, background, minimum);
    }

    [Fact]
    public void ContrastRatio_BlackOnWhite_Is21()
    {
        AssertThat.AreEqual(21.0, Math.Round(ContrastRatio(Colors.Black, Colors.White), 1),
            "Black on white is the highest ratio there is.");
    }

    private static void AssertContrast(
        ResourceDictionary theme, string themeName, string foreground, string background, double minimum)
    {
        var actual = ContrastRatio((Color)theme[foreground], (Color)theme[background]);

        AssertThat.IsTrue(actual >= minimum,
            $"In the {themeName} theme, {foreground} on {background} has a contrast of {actual:0.00}; expected at least {minimum:0.0}.");
    }

    private static double ContrastRatio(Color first, Color second)
    {
        var lighter = Math.Max(Luminance(first), Luminance(second));
        var darker = Math.Min(Luminance(first), Luminance(second));

        return (lighter + 0.05) / (darker + 0.05);
    }

    private static double Luminance(Color color)
    {
        return 0.2126 * Linear(color.Red) + 0.7152 * Linear(color.Green) + 0.0722 * Linear(color.Blue);
    }

    private static double Linear(float channel)
    {
        return channel <= 0.03928 ? channel / 12.92 : Math.Pow((channel + 0.055) / 1.055, 2.4);
    }
}
