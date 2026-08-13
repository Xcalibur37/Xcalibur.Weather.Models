using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.Observations.Nws;

/// <summary>
/// Represents a property of a weather observation, such as elevation, distance, or bearing, with its value and unit code.
/// </summary>
public class NwsWeatherObservation
{
    [JsonPropertyName("value")]
    public double? Value { get; set; }

    [JsonPropertyName("unitCode")]
    public string? UnitCode { get; set; }
}
