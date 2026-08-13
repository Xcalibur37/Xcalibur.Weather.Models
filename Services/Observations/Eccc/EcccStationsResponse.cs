using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.Observations.Eccc;

/// <summary>
/// Response from ECCC weather stations endpoint
/// </summary>
public class EcccStationsResponse
{
    [JsonPropertyName("features")]
    public List<EcccStationFeature>? Features { get; set; }
}
