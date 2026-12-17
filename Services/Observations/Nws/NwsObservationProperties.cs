using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.Observations.Nws;

/// <summary>
/// Observation properties
/// </summary>
public class NwsObservationProperties
{
    /// <summary>
    /// Gets or sets the timestamp.
    /// </summary>
    /// <value>
    /// The timestamp.
    /// </value>
    [JsonPropertyName("timestamp")]
    public DateTimeOffset? Timestamp { get; set; }

    /// <summary>
    /// Gets or sets the text description.
    /// </summary>
    /// <value>
    /// The text description.
    /// </value>
    [JsonPropertyName("textDescription")]
    public string? TextDescription { get; set; }

    /// <summary>
    /// Gets or sets the temperature.
    /// </summary>
    /// <value>
    /// The temperature.
    /// </value>
    [JsonPropertyName("temperature")]
    public NwsQuantitativeValue? Temperature { get; set; }

    /// <summary>
    /// Gets or sets the dewpoint.
    /// </summary>
    /// <value>
    /// The dewpoint.
    /// </value>
    [JsonPropertyName("dewpoint")]
    public NwsQuantitativeValue? Dewpoint { get; set; }

    /// <summary>
    /// Gets or sets the wind direction.
    /// </summary>
    /// <value>
    /// The wind direction.
    /// </value>
    [JsonPropertyName("windDirection")]
    public NwsQuantitativeValue? WindDirection { get; set; }

    /// <summary>
    /// Gets or sets the wind speed.
    /// </summary>
    /// <value>
    /// The wind speed.
    /// </value>
    [JsonPropertyName("windSpeed")]
    public NwsQuantitativeValue? WindSpeed { get; set; }

    /// <summary>
    /// Gets or sets the wind gust.
    /// </summary>
    /// <value>
    /// The wind gust.
    /// </value>
    [JsonPropertyName("windGust")]
    public NwsQuantitativeValue? WindGust { get; set; }

    /// <summary>
    /// Gets or sets the barometric pressure.
    /// </summary>
    /// <value>
    /// The barometric pressure.
    /// </value>
    [JsonPropertyName("barometricPressure")]
    public NwsQuantitativeValue? BarometricPressure { get; set; }

    /// <summary>
    /// Gets or sets the sea level pressure.
    /// </summary>
    /// <value>
    /// The sea level pressure.
    /// </value>
    [JsonPropertyName("seaLevelPressure")]
    public NwsQuantitativeValue? SeaLevelPressure { get; set; }

    /// <summary>
    /// Gets or sets the visibility.
    /// </summary>
    /// <value>
    /// The visibility.
    /// </value>
    [JsonPropertyName("visibility")]
    public NwsQuantitativeValue? Visibility { get; set; }

    /// <summary>
    /// Gets or sets the relative humidity.
    /// </summary>
    /// <value>
    /// The relative humidity.
    /// </value>
    [JsonPropertyName("relativeHumidity")]
    public NwsQuantitativeValue? RelativeHumidity { get; set; }

    /// <summary>
    /// Gets or sets the precipitation last hour.
    /// </summary>
    /// <value>
    /// The precipitation last hour.
    /// </value>
    [JsonPropertyName("precipitationLastHour")]
    public NwsQuantitativeValue? PrecipitationLastHour { get; set; }

    /// <summary>
    /// Gets or sets the precipitation last3 hours.
    /// </summary>
    /// <value>
    /// The precipitation last3 hours.
    /// </value>
    [JsonPropertyName("precipitationLast3Hours")]
    public NwsQuantitativeValue? PrecipitationLast3Hours { get; set; }

    /// <summary>
    /// Gets or sets the precipitation last6 hours.
    /// </summary>
    /// <value>
    /// The precipitation last6 hours.
    /// </value>
    [JsonPropertyName("precipitationLast6Hours")]
    public NwsQuantitativeValue? PrecipitationLast6Hours { get; set; }

    /// <summary>
    /// Gets or sets the cloud layers.
    /// </summary>
    /// <value>
    /// The cloud layers.
    /// </value>
    [JsonPropertyName("cloudLayers")]
    public List<NwsCloudLayer>? CloudLayers { get; set; }

    /// <summary>
    /// Gets or sets the present-weather phenomena. An empty list means no significant weather was observed;
    /// <c>null</c> means the station did not report present weather.
    /// </summary>
    [JsonPropertyName("presentWeather")]
    public List<NwsPresentWeather>? PresentWeather { get; set; }
}
