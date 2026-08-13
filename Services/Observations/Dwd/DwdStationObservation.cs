using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.Observations.Dwd;

/// <summary>
/// Observation data for a DWD weather station
/// </summary>
public class DwdStationObservation
{
    /// <summary>
    /// Station ID (e.g., "10637")
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>
    /// Station name
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// Latitude in decimal degrees
    /// </summary>
    [JsonPropertyName("lat")]
    public double? Latitude { get; set; }

    /// <summary>
    /// Longitude in decimal degrees
    /// </summary>
    [JsonPropertyName("lon")]
    public double? Longitude { get; set; }

    /// <summary>
    /// Elevation in meters
    /// </summary>
    [JsonPropertyName("elev")]
    public double? Elevation { get; set; }

    /// <summary>
    /// Observation timestamp (Unix timestamp in seconds)
    /// </summary>
    [JsonPropertyName("time")]
    public long? Time { get; set; }

    /// <summary>
    /// Temperature in Celsius
    /// </summary>
    [JsonPropertyName("temperature")]
    public double? Temperature { get; set; }

    /// <summary>
    /// Dewpoint in Celsius
    /// </summary>
    [JsonPropertyName("dewpoint")]
    public double? Dewpoint { get; set; }

    /// <summary>
    /// Wind direction in degrees (0-360)
    /// </summary>
    [JsonPropertyName("wind_direction")]
    public double? WindDirection { get; set; }

    /// <summary>
    /// Wind speed in m/s
    /// </summary>
    [JsonPropertyName("wind_speed")]
    public double? WindSpeed { get; set; }

    /// <summary>
    /// Wind gust speed in m/s
    /// </summary>
    [JsonPropertyName("wind_gust")]
    public double? WindGust { get; set; }

    /// <summary>
    /// Pressure at station level in hPa
    /// </summary>
    [JsonPropertyName("pressure_station")]
    public double? PressureStation { get; set; }

    /// <summary>
    /// Pressure at sea level in hPa
    /// </summary>
    [JsonPropertyName("pressure_sea")]
    public double? PressureSea { get; set; }

    /// <summary>
    /// Relative humidity in percent (0-100)
    /// </summary>
    [JsonPropertyName("humidity")]
    public double? Humidity { get; set; }

    /// <summary>
    /// Precipitation amount in mm
    /// </summary>
    [JsonPropertyName("precipitation")]
    public double? Precipitation { get; set; }

    /// <summary>
    /// Cloud cover in percent (0-100) or oktas (0-8)
    /// </summary>
    [JsonPropertyName("cloud_cover")]
    public double? CloudCover { get; set; }

    /// <summary>
    /// Visibility in meters
    /// </summary>
    [JsonPropertyName("visibility")]
    public double? Visibility { get; set; }

    /// <summary>
    /// Weather condition code (WMO code)
    /// </summary>
    [JsonPropertyName("weather")]
    public string? Weather { get; set; }
}
