namespace Xcalibur.Weather.Models.Implementation.Observations;

/// <summary>
/// Represents the type of thunderstorm conditions observed.
/// Based on METAR present weather codes and international weather standards.
/// </summary>
public enum ThunderStormCondition
{
    /// <summary>
    /// No thunderstorm activity detected
    /// </summary>
    None = 0,

    /// <summary>
    /// Thunderstorm without precipitation (TS)
    /// </summary>
    Thunderstorm = 1,

    /// <summary>
    /// Thunderstorm with rain (TSRA)
    /// </summary>
    ThunderstormWithRain = 2,

    /// <summary>
    /// Thunderstorm with snow (TSSN)
    /// </summary>
    ThunderstormWithSnow = 3,

    /// <summary>
    /// Thunderstorm with hail (TSGR or TSGS)
    /// </summary>
    ThunderstormWithHail = 4,

    /// <summary>
    /// Thunderstorm with drizzle (TSDZ)
    /// </summary>
    ThunderstormWithDrizzle = 5,

    /// <summary>
    /// Heavy thunderstorm (+TS)
    /// </summary>
    HeavyThunderstorm = 6,

    /// <summary>
    /// Light thunderstorm (-TS)
    /// </summary>
    LightThunderstorm = 7,

    /// <summary>
    /// Thunderstorm in vicinity (VCTS)
    /// </summary>
    ThunderstormInVicinity = 8,

    /// <summary>
    /// Lightning observed without thunder (LTG, LTNG)
    /// </summary>
    Lightning = 9,

    /// <summary>
    /// Distant lightning (LTG DSNT)
    /// </summary>
    LightningDistant = 10,

    /// <summary>
    /// Frequent lightning (FRQ LTG)
    /// </summary>
    LightningFrequent = 11,

    /// <summary>
    /// Occasional lightning (OCNL LTG)
    /// </summary>
    LightningOccasional = 12
}
