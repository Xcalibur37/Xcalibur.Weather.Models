using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.Observations.Nws;

/// <summary>
/// Cloud layer information
/// </summary>
public class NwsCloudLayer
{
    /// <summary>
    /// Gets or sets the base.
    /// </summary>
    /// <value>
    /// The base.
    /// </value>
    [JsonPropertyName("base")]
    public NwsQuantitativeValue? Base { get; set; }

    /// <summary>
    /// Gets or sets the amount.
    /// </summary>
    /// <value>
    /// The amount.
    /// </value>
    [JsonPropertyName("amount")]
    public string? Amount { get; set; }
}
