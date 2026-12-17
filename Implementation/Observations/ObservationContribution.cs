namespace Xcalibur.Weather.Models.Implementation.Observations;

/// <summary>
/// Describes a station that supplied fields missing from the primary station of a <see cref="WeatherObservation"/>.
/// </summary>
public sealed class ObservationContribution
{
    /// <summary>
    /// Gets the source service of the contributing station (e.g., "ECCC", "METAR").
    /// </summary>
    public string? Source { get; init; }

    /// <summary>
    /// Gets the contributing station identifier.
    /// </summary>
    public string? StationId { get; init; }

    /// <summary>
    /// Gets the contributing station name.
    /// </summary>
    public string? StationName { get; init; }

    /// <summary>
    /// Gets the distance (km) from the requested location to the contributing station.
    /// </summary>
    public double? DistanceKm { get; init; }

    /// <summary>
    /// Gets the timestamp of the contributing observation.
    /// </summary>
    public DateTimeOffset? Timestamp { get; init; }

    /// <summary>
    /// Gets the names of the <see cref="WeatherObservation"/> properties supplied by this station.
    /// </summary>
    public IReadOnlyList<string> Fields { get; init; } = [];
}
