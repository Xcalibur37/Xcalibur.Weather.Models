using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.Observations.Eccc;

/// <summary>
/// Station properties
/// </summary>
public class EcccStationProperties
{
    [JsonPropertyName("identifier")]
    public string? Identifier { get; set; }

    [JsonPropertyName("station_name")]
    public string? StationName { get; set; }

    [JsonPropertyName("elevation_m")]
    public double? ElevationM { get; set; }

    [JsonPropertyName("latitude")]
    public double? Latitude { get; set; }

    [JsonPropertyName("longitude")]
    public double? Longitude { get; set; }

    [JsonPropertyName("province")]
    public string? Province { get; set; }

    [JsonPropertyName("climate_identifier")]
    public string? ClimateIdentifier { get; set; }
}
