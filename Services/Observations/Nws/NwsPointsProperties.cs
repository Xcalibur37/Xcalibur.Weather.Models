using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.Observations.Nws;

/// <summary>
/// Properties from NWS points response
/// </summary>
public class NwsPointsProperties
{
    [JsonPropertyName("observationStations")]
    public string? ObservationStations { get; set; }

    [JsonPropertyName("gridId")]
    public string? GridId { get; set; }

    [JsonPropertyName("gridX")]
    public int? GridX { get; set; }

    [JsonPropertyName("gridY")]
    public int? GridY { get; set; }
}
