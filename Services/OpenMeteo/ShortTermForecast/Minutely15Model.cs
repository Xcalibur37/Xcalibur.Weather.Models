using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.OpenMeteo.ShortTermForecast
{
    /// <summary>
    /// 15-minute interval forecast data from Open-Meteo.
    /// </summary>
    public class Minutely15Model
    {
        /// <summary>
        /// Gets or sets the array of timestamps for each 15-minute interval.
        /// </summary>
        [JsonPropertyName("time")]
        public string?[]? Time { get; set; }

        /// <summary>
        /// Gets or sets the temperature at 2 meters above ground (°C).
        /// </summary>
        [JsonPropertyName("temperature_2m")]
        public double?[]? Temperature2m { get; set; }

        /// <summary>
        /// Gets or sets the apparent temperature at 2 meters above ground (°C).
        /// </summary>
        [JsonPropertyName("apparent_temperature")]
        public double?[]? ApparentTemperature { get; set; }

        /// <summary>
        /// Gets or sets the dew point2m.
        /// </summary>
        [JsonPropertyName("dew_point_2m")]
        public double?[]? DewPoint2m { get; set; }

        /// <summary>
        /// Gets or sets the relative humidity at 2 meters above ground (%).
        /// </summary>
        [JsonPropertyName("relative_humidity_2m")]
        public double?[]? RelativeHumidity2m { get; set; }

        /// <summary>
        /// Gets or sets the total precipitation (mm).
        /// </summary>
        [JsonPropertyName("precipitation")]
        public double?[]? Precipitation { get; set; }

        /// <summary>
        /// Gets or sets the rain amount (mm).
        /// </summary>
        [JsonPropertyName("rain")]
        public double?[]? Rain { get; set; }

        /// <summary>
        /// Gets or sets the showers amount (mm).
        /// </summary>
        [JsonPropertyName("showers")]
        public double?[]? Showers { get; set; }

        /// <summary>
        /// Gets or sets the snowfall amount (cm).
        /// </summary>
        [JsonPropertyName("snowfall")]
        public double?[]? Snowfall { get; set; }

        /// <summary>
        /// Gets or sets the snow depth on the ground (m).
        /// </summary>
        [JsonPropertyName("snowfall_height")]
        public double?[]? SnowfallHeight { get; set; }

        /// <summary>
        /// Gets or sets the weather code.
        /// </summary>
        [JsonPropertyName("weather_code")]
        public int?[]? WeatherCode { get; set; }

        /// <summary>
        /// Gets or sets the cloud cover percentage (%).
        /// </summary>
        [JsonPropertyName("cloud_cover")]
        public double?[]? CloudCover { get; set; }

        /// <summary>
        /// Gets or sets the visibility (m).
        /// </summary>
        [JsonPropertyName("visibility")]
        public double?[]? Visibility { get; set; }

        /// <summary>
        /// Gets or sets the wind speed at 10 meters above ground (km/h).
        /// </summary>
        [JsonPropertyName("wind_speed_10m")]
        public double?[]? WindSpeed10m { get; set; }

        /// <summary>
        /// Gets or sets the wind direction at 10 meters above ground (degrees).
        /// </summary>
        [JsonPropertyName("wind_direction_10m")]
        public double?[]? WindDirection10m { get; set; }

        /// <summary>
        /// Gets or sets the wind gusts at 10 meters above ground (km/h).
        /// </summary>
        [JsonPropertyName("wind_gusts_10m")]
        public double?[]? WindGusts10m { get; set; }

        /// <summary>
        /// Gets or sets the is day.
        /// </summary>
        [JsonPropertyName("is_day")]
        public int?[]? IsDay { get; set; }
    }
}
