using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.OpenMeteo.ShortTermForecast
{
    /// <summary>
    /// Root response object from the Open-Meteo 15-minute (short-term) forecast API.
    /// </summary>
    public class ShortTermForecastResponse
    {
        /// <summary>
        /// Gets or sets the latitude of the forecast location.
        /// </summary>
        [JsonPropertyName("latitude")]
        public double Latitude { get; set; }

        /// <summary>
        /// Gets or sets the longitude of the forecast location.
        /// </summary>
        [JsonPropertyName("longitude")]
        public double Longitude { get; set; }

        /// <summary>
        /// Gets or sets the timezone identifier.
        /// </summary>
        [JsonPropertyName("timezone")]
        public string? Timezone { get; set; }

        /// <summary>
        /// Gets or sets the timezone abbreviation.
        /// </summary>
        [JsonPropertyName("timezone_abbreviation")]
        public string? TimezoneAbbreviation { get; set; }

        /// <summary>
        /// Gets or sets the elevation in meters.
        /// </summary>
        [JsonPropertyName("elevation")]
        public double Elevation { get; set; }

        /// <summary>
        /// Gets or sets the 15-minute forecast data.
        /// </summary>
        [JsonPropertyName("minutely_15")]
        public Minutely15Model? Minutely15 { get; set; }
    }
}
