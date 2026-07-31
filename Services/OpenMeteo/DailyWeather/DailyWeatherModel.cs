using System.Text.Json.Serialization;
using Xcalibur.Weather.Models.Services.OpenMeteo.Base;

namespace Xcalibur.Weather.Models.Services.OpenMeteo.DailyWeather
{
    /// <summary>
    /// Daily Weather Model
    /// </summary>
    /// <seealso cref="BaseModel" />
    public class DailyWeatherModel : BaseModel
    {
        /// <summary>
        /// Gets or sets the temperature minimum.
        /// </summary>
        /// <value>
        /// The temperature minimum.
        /// </value>
        [JsonPropertyName("temperature_2m_min")]
        public double?[]? TemperatureMin { get; set; }

        /// <summary>
        /// Gets or sets the temperature maximum.
        /// </summary>
        /// <value>
        /// The temperature maximum.
        /// </value>
        [JsonPropertyName("temperature_2m_max")]
        public double?[]? TemperatureMax { get; set; }

        /// <summary>
        /// Gets or sets the sunrise.
        /// </summary>
        /// <value>
        /// The sunrise.
        /// </value>
        [JsonPropertyName("sunrise")]
        public string?[]? Sunrise { get; set; }

        /// <summary>
        /// Gets or sets the sunset.
        /// </summary>
        /// <value>
        /// The sunset.
        /// </value>
        [JsonPropertyName("sunset")]
        public string?[]? Sunset { get; set; }

        /// <summary>
        /// Gets or sets the duration of the daylight.
        /// </summary>
        /// <value>
        /// The duration of the daylight.
        /// </value>
        [JsonPropertyName("daylight_duration")]
        public double?[]? DaylightDuration { get; set; }

        /// <summary>
        /// Gets or sets the duration of the sunshine.
        /// </summary>
        /// <value>
        /// The duration of the sunshine.
        /// </value>
        [JsonPropertyName("sunshine_duration")]
        public double?[]? SunshineDuration { get; set; }

        /// <summary>
        /// Gets or sets the rain sum.
        /// </summary>
        /// <value>
        /// The rain sum.
        /// </value>
        [JsonPropertyName("rain_sum")]
        public double?[]? RainSum { get; set; }

        /// <summary>
        /// Gets or sets the showers sum.
        /// </summary>
        /// <value>
        /// The showers sum.
        /// </value>
        [JsonPropertyName("showers_sum")]
        public double?[]? ShowersSum { get; set; }

        /// <summary>
        /// Gets or sets the snowfall sum.
        /// </summary>
        /// <value>
        /// The snowfall sum.
        /// </value>
        [JsonPropertyName("snowfall_sum")]
        public double?[]? SnowfallSum { get; set; }

        /// <summary>
        /// Gets or sets the precipitation sum.
        /// </summary>
        /// <value>
        /// The precipitation sum.
        /// </value>
        [JsonPropertyName("precipitation_sum")]
        public double?[]? PrecipitationSum { get; set; }

        /// <summary>
        /// Gets or sets the precipitation hours.
        /// </summary>
        /// <value>
        /// The precipitation hours.
        /// </value>
        [JsonPropertyName("precipitation_hours")]
        public double?[]? PrecipitationHours { get; set; }

        /// <summary>
        /// Gets or sets the precipitation probability maximum.
        /// </summary>
        /// <value>
        /// The precipitation probability maximum.
        /// </value>
        [JsonPropertyName("precipitation_probability_max")]
        public double?[]? PrecipitationProbabilityMax { get; set; }

        /// <summary>
        /// Gets or sets the relative humidity minimum.
        /// </summary>
        /// <value>
        /// The relative humidity minimum.
        /// </value>
        [JsonPropertyName("relative_humidity_2m_min")]
        public double?[]? RelativeHumidityMin { get; set; }

        /// <summary>
        /// Gets or sets the relative humidity maximum.
        /// </summary>
        /// <value>
        /// The relative humidity maximum.
        /// </value>
        [JsonPropertyName("relative_humidity_2m_max")]
        public double?[]? RelativeHumidityMax { get; set; }

        /// <summary>
        /// Gets or sets the wind speed maximum.
        /// </summary>
        /// <value>
        /// The wind speed maximum.
        /// </value>
        [JsonPropertyName("wind_speed_10m_max")]
        public double?[]? WindSpeedMax { get; set; }

        /// <summary>
        /// Gets or sets the wind gusts maximum.
        /// </summary>
        /// <value>
        /// The wind gusts maximum.
        /// </value>
        [JsonPropertyName("wind_gusts_10m_max")]
        public double?[]? WindGustsMax { get; set; }
    }
}
