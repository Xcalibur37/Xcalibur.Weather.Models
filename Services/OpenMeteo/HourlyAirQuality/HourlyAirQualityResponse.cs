using System.Text.Json.Serialization;
using Xcalibur.Weather.Models.Services.OpenMeteo.Base;

namespace Xcalibur.Weather.Models.Services.OpenMeteo.HourlyAirQuality
{
    /// <summary>
    /// Root response for hourly air quality forecast.
    /// </summary>
    public class HourlyAirQualityResponse : BaseResponse
    {
        /// <summary>
        /// Gets or sets the hourly units.
        /// </summary>
        /// <value>
        /// The hourly units.
        /// </value>
        [JsonPropertyName("hourly_units")]
        public HourlyAirQualityUnits? HourlyUnits { get; set; }

        /// <summary>
        /// Gets or sets the hourly.
        /// </summary>
        /// <value>
        /// The hourly.
        /// </value>
        [JsonPropertyName("hourly")]
        public HourlyAirQualityModel? Hourly { get; set; }
    }
}
