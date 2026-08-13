using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.Observations.Nws;

/// <summary>
/// Individual station feature
/// </summary>
public class NwsStationFeature
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("properties")]
    public NwsStationProperties? Properties { get; set; }

    [JsonPropertyName("geometry")]
    public NwsStationGeometry? Geometry { get; set; }
}
