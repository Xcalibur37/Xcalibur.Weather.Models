namespace Xcalibur.Weather.Models.Implementation.Condition;

/// <summary>
/// Indicates the trend of the weather condition based on short-term forecasts and observations.
/// </summary>
public enum WeatherTrend
{
    /// <summary>
    /// No data available 
    /// </summary>
    NoData,

    /// <summary>
    /// The weather is stable
    /// </summary>
    Stable,

    /// <summary>
    /// The weather is becoming clearer
    /// </summary>
    Clearing,

    /// <summary>
    /// The weather is becoming cloudier
    /// </summary>
    BecomingCloudier,

    /// <summary>
    /// The weather is becoming stormier
    /// </summary>
    IncreasingPrecipitation
}