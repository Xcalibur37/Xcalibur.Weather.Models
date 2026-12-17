using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.Observations.Nws;

/// <summary>
/// Response from NWS /points/{lat},{lon} endpoint
/// </summary>
public class NwsPointsResponse
{
    /// <summary>
    /// Gets or sets the properties.
    /// </summary>
    /// <value>
    /// The properties.
    /// </value>
    [JsonPropertyName("properties")]
    public NwsPointsProperties? Properties { get; set; }
}
