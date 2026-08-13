using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.Observations.Nws;

/// <summary>
/// Station properties
/// </summary>
public class NwsStationProperties
{
    [JsonPropertyName("stationIdentifier")]
    public string? StationIdentifier { get; set; }

    [JsonPropertyName("provider")]
    public string? Provider { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }
    
    [JsonPropertyName("elevation")]
    public NwsWeatherObservation? Elevation { get; set; }

    [JsonPropertyName("distance")]
    public NwsWeatherObservation? Distance { get; set; }

    [JsonPropertyName("bearing")]
    public NwsWeatherObservation? Bearing { get; set; }


}
