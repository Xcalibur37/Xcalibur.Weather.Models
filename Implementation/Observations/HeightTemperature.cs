namespace Xcalibur.Weather.Models.Implementation.Observations;

/// <summary>
/// A temperature measured at a height other than the standard 2 m screen level
/// (for example, the 5 cm grass-level temperature reported by DWD stations).
/// </summary>
public sealed class HeightTemperature
{
    /// <summary>
    /// Gets the measurement height above the ground, in meters.
    /// </summary>
    public required double HeightAboveGroundMeters { get; init; }

    /// <summary>
    /// Gets the temperature at that height, in Celsius.
    /// </summary>
    public required double TemperatureCelsius { get; init; }
}
