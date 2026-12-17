using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.Observations.Nws;

/// <summary>
/// Quantitative value with unit
/// </summary>
public class NwsQuantitativeValue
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

    /// <summary>
    /// Gets or sets the quality control.
    /// </summary>
    /// <value>
    /// The quality control.
    /// </value>
    [JsonPropertyName("qualityControl")]
    public string? QualityControl { get; set; }
}
