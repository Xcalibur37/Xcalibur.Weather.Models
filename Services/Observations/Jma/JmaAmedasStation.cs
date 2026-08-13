using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.Observations.Jma;

/// <summary>
/// JMA AMeDAS station metadata from amedastable.json.
/// Latitude and longitude are encoded as [degrees, decimal_minutes] arrays.
/// </summary>
public class JmaAmedasStation
{
    /// <summary>
    /// Station type ("A" = full AWS, "C" = rain-only, etc.)
    /// </summary>
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    /// <summary>
    /// Element availability flags string.
    /// </summary>
    [JsonPropertyName("elems")]
    public string? Elems { get; set; }

    /// <summary>
    /// Latitude as [degrees, decimal_minutes].
    /// </summary>
    [JsonPropertyName("lat")]
    public List<double>? Lat { get; set; }

    /// <summary>
    /// Longitude as [degrees, decimal_minutes].
    /// </summary>
    [JsonPropertyName("lon")]
    public List<double>? Lon { get; set; }

    /// <summary>
    /// Elevation in metres.
    /// </summary>
    [JsonPropertyName("alt")]
    public double? Alt { get; set; }

    /// <summary>
    /// Station name in English.
    /// </summary>
    [JsonPropertyName("enName")]
    public string? EnName { get; set; }
}
