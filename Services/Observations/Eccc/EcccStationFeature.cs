using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.Observations.Eccc;

/// <summary>
/// Individual station feature
/// </summary>
public class EcccStationFeature
{
    [JsonPropertyName("properties")]
    public EcccStationProperties? Properties { get; set; }

    [JsonPropertyName("geometry")]
    public EcccStationGeometry? Geometry { get; set; }
}
