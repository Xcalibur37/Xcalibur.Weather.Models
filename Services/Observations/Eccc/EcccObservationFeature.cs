using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.Observations.Eccc;

/// <summary>
/// Individual observation feature
/// </summary>
public class EcccObservationFeature
{
    [JsonPropertyName("geometry")]
    public EcccStationGeometry? Geometry { get; set; }

    [JsonPropertyName("properties")]
    public EcccObservationProperties? Properties { get; set; }
}
