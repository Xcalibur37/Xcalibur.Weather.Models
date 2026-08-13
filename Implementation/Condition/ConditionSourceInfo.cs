namespace Xcalibur.Weather.Models.Implementation.Condition;

/// <summary>
/// Tracks which data sources contributed to the resolved current condition.
/// </summary>
public class ConditionSourceInfo
{
    /// <summary>
    /// Indicates if observation data was available and used
    /// </summary>
    public bool HasObservation { get; set; }

    /// <summary>
    /// Indicates if 15-minute forecast data was available and used
    /// </summary>
    public bool HasShortTermForecast { get; set; }

    /// <summary>
    /// Indicates if hourly forecast data was available and used
    /// </summary>
    public bool HasHourlyForecast { get; set; }

    /// <summary>
    /// Observation timestamp (if available)
    /// </summary>
    public DateTimeOffset? ObservationTimestamp { get; set; }

    /// <summary>
    /// Short-term forecast timestamp (if available)
    /// </summary>
    public DateTime? ShortTermForecastTimestamp { get; set; }

    /// <summary>
    /// Hourly forecast timestamp (if available)
    /// </summary>
    public DateTime? HourlyForecastTimestamp { get; set; }

    /// <summary>
    /// Age of observation data in minutes
    /// </summary>
    public double? ObservationAgeMinutes { get; set; }

    /// <summary>
    /// Distance from observation station in kilometers
    /// </summary>
    public double? ObservationDistanceKm { get; set; }

    /// <summary>
    /// Station identifier for observation
    /// </summary>
    public string? StationId { get; set; }

    /// <summary>
    /// Station name for observation
    /// </summary>
    public string? StationName { get; set; }
}
