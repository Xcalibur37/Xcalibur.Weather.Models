using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.Observations.Eccc;

/// <summary>
/// Response from ECCC weather stations endpoint
/// </summary>
public class EcccStationsResponse
{
    /// <summary>
    /// Gets or sets the features.
    /// </summary>
    /// <value>
    /// The features.
    /// </value>
    [JsonPropertyName("features")]
    public List<EcccStationFeature>? Features { get; set; }
}
