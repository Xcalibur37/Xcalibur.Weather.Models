using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.Observations.Eccc;

/// <summary>
/// Response from ECCC observation endpoint
/// </summary>
public class EcccObservationResponse
{
    /// <summary>
    /// Gets or sets the features.
    /// </summary>
    /// <value>
    /// The features.
    /// </value>
    [JsonPropertyName("features")]
    public List<EcccObservationFeature>? Features { get; set; }
}
