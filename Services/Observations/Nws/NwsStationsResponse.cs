using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.Observations.Nws;

/// <summary>
/// Response from NWS observation stations endpoint
/// </summary>
public class NwsStationsResponse
{
    /// <summary>
    /// Gets or sets the features.
    /// </summary>
    /// <value>
    /// The features.
    /// </value>
    [JsonPropertyName("features")]
    public List<NwsStationFeature>? Features { get; set; }
}
