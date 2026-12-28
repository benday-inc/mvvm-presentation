namespace Benday.Presentation;

/// <summary>
/// Options for <c>UseBendayPresentation()</c>.
/// </summary>
public class BendayPresentationOptions
{
    /// <summary>
    /// The theme to start with. The default, <see cref="BendayTheme.System"/>, follows the
    /// device's light or dark setting.
    /// </summary>
    public BendayTheme Theme { get; set; } = BendayTheme.System;
}
