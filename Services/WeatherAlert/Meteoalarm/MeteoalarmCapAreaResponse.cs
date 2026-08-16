using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.WeatherAlert.Meteoalarm
{
    /// <summary>
    /// Represents a CAP area block within a Meteoalarm alert info section.
    /// </summary>
    public class MeteoalarmCapAreaResponse
    {
        /// <summary>
        /// Gets or sets the area description.
        /// </summary>
        [JsonPropertyName("areaDesc")]
        public string? AreaDesc { get; set; }
    }
}
