namespace Xcalibur.Weather.Models.Implementation.Observations;

/// <summary>
/// Represents geographic regions for weather observation services.
/// </summary>
public enum WeatherRegion
{
    /// <summary>
    /// Unknown or unspecified region
    /// </summary>
    Unknown = 0,

    /// <summary>
    /// United States (Continental US, Alaska, Hawaii, Puerto Rico)
    /// </summary>
    UnitedStates = 1,

    /// <summary>
    /// Canada
    /// </summary>
    Canada = 2,

    /// <summary>
    /// United Kingdom
    /// </summary>
    UnitedKingdom = 3,

    /// <summary>
    /// Germany
    /// </summary>
    Germany = 4,

    /// <summary>
    /// France
    /// </summary>
    France = 5,

    /// <summary>
    /// Japan
    /// </summary>
    Japan = 6,

    /// <summary>
    /// Australia
    /// </summary>
    Australia = 7,

    /// <summary>
    /// Global fallback (METAR aviation stations)
    /// </summary>
    GlobalFallback = 99
}
