namespace Xcalibur.Weather.Models.Implementation.Condition;

/// <summary>
/// Defines weighting rules for combining data from multiple sources.
/// Higher weight = more influence on the final value.
/// Configuration values should be set by the application layer.
/// </summary>
public class ConditionWeightingConfig
{
    /// <summary>
    /// Weight for observation data (Level 1).
    /// </summary>
    public required double ObservationWeight { get; set; }

    /// <summary>
    /// Weight for short-term forecast data (Level 2).
    /// </summary>
    public required double ShortTermForecastWeight { get; set; }

    /// <summary>
    /// Weight for hourly forecast data (Level 3).
    /// </summary>
    public required double HourlyForecastWeight { get; set; }

    /// <summary>
    /// Decay factor applied to observation weight based on age.
    /// Weight multiplier = 1.0 - (age_minutes * decay_per_minute)
    /// </summary>
    public required double ObservationAgeDecayPerMinute { get; set; }

    /// <summary>
    /// Maximum age in minutes before observation data is completely discarded.
    /// </summary>
    public required double MaxObservationAgeMinutes { get; set; }

    /// <summary>
    /// Decay factor applied to observation weight based on distance.
    /// Weight multiplier = 1.0 - (distance_km * decay_per_km)
    /// </summary>
    public required double ObservationDistanceDecayPerKm { get; set; }

    /// <summary>
    /// Maximum distance in kilometers before observation data is completely discarded.
    /// </summary>
    public required double MaxObservationDistanceKm { get; set; }
}
