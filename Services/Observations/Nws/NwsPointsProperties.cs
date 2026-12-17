using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.Observations.Nws;

/// <summary>
/// Properties from NWS points response
/// </summary>
public class NwsPointsProperties
{
    /// <summary>
    /// Gets or sets the observation stations.
    /// </summary>
    /// <value>
    /// The observation stations.
    /// </value>
    [JsonPropertyName("observationStations")]
    public string? ObservationStations { get; set; }

    /// <summary>
    /// Gets or sets the grid identifier.
    /// </summary>
    /// <value>
    /// The grid identifier.
    /// </value>
    [JsonPropertyName("gridId")]
    public string? GridId { get; set; }

    /// <summary>
    /// Gets or sets the grid x.
    /// </summary>
    /// <value>
    /// The grid x.
    /// </value>
    [JsonPropertyName("gridX")]
    public int? GridX { get; set; }

    /// <summary>
    /// Gets or sets the grid y.
    /// </summary>
    /// <value>
    /// The grid y.
    /// </value>
    [JsonPropertyName("gridY")]
    public int? GridY { get; set; }
}
