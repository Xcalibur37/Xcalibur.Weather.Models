using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.Observations.Nws;

/// <summary>
/// Response from NWS station observation endpoint
/// </summary>
public class NwsObservationResponse
{
    [JsonPropertyName("properties")]
    public NwsObservationProperties? Properties { get; set; }
}
