using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.Observations.Nws;

/// <summary>
/// Represents a property of a weather observation, such as elevation, distance, or bearing, with its value and unit code.
/// </summary>
public class NwsWeatherObservation
{
    /// <summary>
    /// Gets or sets the value.
    /// </summary>
    /// <value>
    /// The value.
    /// </value>
    [JsonPropertyName("value")]
    public double? Value { get; set; }

    /// <summary>
    /// Gets or sets the unit code.
    /// </summary>
    /// <value>
    /// The unit code.
    /// </value>
    [JsonPropertyName("unitCode")]
    public string? UnitCode { get; set; }
}
