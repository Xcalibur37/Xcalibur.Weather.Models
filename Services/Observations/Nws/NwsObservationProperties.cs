using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.Observations.Nws;

/// <summary>
/// Observation properties
/// </summary>
public class NwsObservationProperties
{
    [JsonPropertyName("timestamp")]
    public DateTimeOffset? Timestamp { get; set; }

    [JsonPropertyName("textDescription")]
    public string? TextDescription { get; set; }

    [JsonPropertyName("temperature")]
    public NwsQuantitativeValue? Temperature { get; set; }

    [JsonPropertyName("dewpoint")]
    public NwsQuantitativeValue? Dewpoint { get; set; }

    [JsonPropertyName("windDirection")]
    public NwsQuantitativeValue? WindDirection { get; set; }

    [JsonPropertyName("windSpeed")]
    public NwsQuantitativeValue? WindSpeed { get; set; }

    [JsonPropertyName("windGust")]
    public NwsQuantitativeValue? WindGust { get; set; }

    [JsonPropertyName("barometricPressure")]
    public NwsQuantitativeValue? BarometricPressure { get; set; }

    [JsonPropertyName("seaLevelPressure")]
    public NwsQuantitativeValue? SeaLevelPressure { get; set; }

    [JsonPropertyName("visibility")]
    public NwsQuantitativeValue? Visibility { get; set; }

    [JsonPropertyName("relativeHumidity")]
    public NwsQuantitativeValue? RelativeHumidity { get; set; }

    [JsonPropertyName("precipitationLastHour")]
    public NwsQuantitativeValue? PrecipitationLastHour { get; set; }

    [JsonPropertyName("precipitationLast3Hours")]
    public NwsQuantitativeValue? PrecipitationLast3Hours { get; set; }

    [JsonPropertyName("precipitationLast6Hours")]
    public NwsQuantitativeValue? PrecipitationLast6Hours { get; set; }

    [JsonPropertyName("cloudLayers")]
    public List<NwsCloudLayer>? CloudLayers { get; set; }
}
