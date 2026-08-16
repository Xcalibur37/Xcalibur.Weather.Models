using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.WeatherAlert.Meteoalarm
{
    /// <summary>
    /// Represents a single CAP warning entry from the Meteoalarm feeds API.
    /// Each entry wraps a standard CAP (Common Alerting Protocol) alert object.
    /// </summary>
    public class MeteoalarmAlertResponse
    {
        /// <summary>
        /// Gets or sets the CAP alert object.
        /// </summary>
        [JsonPropertyName("alert")]
        public MeteoalarmCapAlertResponse? Alert { get; set; }
    }
}
