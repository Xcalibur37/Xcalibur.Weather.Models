using System.Text.Json.Serialization;
using Xcalibur.Weather.Models.Services.WeatherAlert.Base;

namespace Xcalibur.Weather.Models.Services.WeatherAlert.Meteoalarm
{
    /// <summary>
    /// Top-level response from the Meteoalarm feeds API.
    /// Endpoint: https://feeds.meteoalarm.org/api/v1/warnings/feeds-{countryName}
    /// </summary>
    public class MeteoalarmAlertsResponse : BaseAlertsResponse
    {
        /// <summary>
        /// Gets or sets the list of CAP warning entries.
        /// </summary>
        [JsonPropertyName("warnings")]
        public List<MeteoalarmAlertResponse>? Warnings { get; set; }
    }
}
