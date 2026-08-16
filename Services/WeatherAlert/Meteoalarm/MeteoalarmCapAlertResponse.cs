using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.WeatherAlert.Meteoalarm
{
    /// <summary>
    /// Represents the CAP (Common Alerting Protocol) alert object from the Meteoalarm feeds API.
    /// </summary>
    public class MeteoalarmCapAlertResponse
    {
        /// <summary>
        /// Gets or sets the unique CAP alert identifier.
        /// </summary>
        [JsonPropertyName("identifier")]
        public string? Identifier { get; set; }

        /// <summary>
        /// Gets or sets the incident type (e.g., "Alert").
        /// </summary>
        [JsonPropertyName("incidents")]
        public string? Incidents { get; set; }

        /// <summary>
        /// Gets or sets the list of CAP info sections (one per language/audience).
        /// </summary>
        [JsonPropertyName("info")]
        public List<MeteoalarmCapInfoResponse>? Info { get; set; }
    }
}
