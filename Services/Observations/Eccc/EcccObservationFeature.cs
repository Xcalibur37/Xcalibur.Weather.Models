using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.Observations.Eccc;

/// <summary>
/// Individual observation feature
/// </summary>
public class EcccObservationFeature
{
    /// <summary>
    /// Gets or sets the geometry.
    /// </summary>
    /// <value>
    /// The geometry.
    /// </value>
    [JsonPropertyName("geometry")]
    public EcccStationGeometry? Geometry { get; set; }

    /// <summary>
    /// Gets or sets the properties.
    /// </summary>
    /// <value>
    /// The properties.
    /// </value>
    [JsonPropertyName("properties")]
    public EcccObservationProperties? Properties { get; set; }
}
