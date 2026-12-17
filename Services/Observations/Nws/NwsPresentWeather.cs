using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.Observations.Nws;

/// <summary>
/// A present-weather phenomenon reported in an NWS observation.
/// </summary>
public class NwsPresentWeather
{
    /// <summary>
    /// Gets or sets the intensity ("light", "heavy" or <c>null</c> for moderate).
    /// </summary>
    [JsonPropertyName("intensity")]
    public string? Intensity { get; set; }

    /// <summary>
    /// Gets or sets the weather phenomenon (for example "rain" or "fog_mist").
    /// </summary>
    [JsonPropertyName("weather")]
    public string? Weather { get; set; }

    /// <summary>
    /// Gets or sets the METAR present-weather group (for example <c>-RA</c> or <c>BR</c>).
    /// </summary>
    [JsonPropertyName("rawString")]
    public string? RawString { get; set; }
}
