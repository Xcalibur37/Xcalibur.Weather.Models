using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.Observations.Nws;

/// <summary>
/// Cloud layer information
/// </summary>
public class NwsCloudLayer
{
    [JsonPropertyName("base")]
    public NwsQuantitativeValue? Base { get; set; }

    [JsonPropertyName("amount")]
    public string? Amount { get; set; }
}
