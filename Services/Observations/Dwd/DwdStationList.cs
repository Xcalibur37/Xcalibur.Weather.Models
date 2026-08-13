using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.Observations.Dwd;

/// <summary>
/// List of DWD weather stations
/// </summary>
public class DwdStationList
{
    /// <summary>
    /// List of stations
    /// </summary>
    [JsonPropertyName("stations")]
    public List<DwdStation>? Stations { get; set; }
}

/// <summary>
/// DWD weather station information
/// </summary>
public class DwdStation
{
    /// <summary>
    /// Station ID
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
}
