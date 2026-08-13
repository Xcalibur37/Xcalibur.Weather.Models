namespace Xcalibur.Weather.Models.Implementation.Condition;

/// <summary>
/// Indicates the trend of the weather condition based on short-term forecasts and observations.
/// </summary>
public enum WeatherTrend
{
    NoData,
    Stable,
    Clearing,
    BecomingCloudier,
    IncreasingPrecipitation
}