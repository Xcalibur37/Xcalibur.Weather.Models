using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.Observations.Nws;

/// <summary>
/// Station properties
/// </summary>
public class NwsStationProperties
{
    /// <summary>
    /// Gets or sets the station identifier.
    /// </summary>
    /// <value>
    /// The station identifier.
    /// </value>
    [JsonPropertyName("stationIdentifier")]
    public string? StationIdentifier { get; set; }

    /// <summary>
    /// Gets or sets the provider.
    /// </summary>
    /// <value>
    /// The provider.
    /// </value>
    [JsonPropertyName("provider")]
    public string? Provider { get; set; }

    /// <summary>
    /// Gets or sets the name.
    /// </summary>
    /// <value>
    /// The name.
    /// </value>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// Gets or sets the elevation.
    /// </summary>
    /// <value>
    /// The elevation.
    /// </value>
    [JsonPropertyName("elevation")]
    public NwsWeatherObservation? Elevation { get; set; }

    /// <summary>
    /// Gets or sets the distance.
    /// </summary>
    /// <value>
    /// The distance.
    /// </value>
    [JsonPropertyName("distance")]
    public NwsWeatherObservation? Distance { get; set; }

    /// <summary>
    /// Gets or sets the bearing.
    /// </summary>
    /// <value>
    /// The bearing.
    /// </value>
    [JsonPropertyName("bearing")]
    public NwsWeatherObservation? Bearing { get; set; }
}
