using System.Text.Json.Serialization;
using Xcalibur.Weather.Models.Services.OpenMeteo.Base;

namespace Xcalibur.Weather.Models.Services.OpenMeteo.HourlyAirQuality
{
    /// <summary>
    /// Hourly air quality arrays (times and parallel value arrays).
    /// </summary>
    /// <seealso cref="Xcalibur.Weather.Models.Services.OpenMeteo.Base.BaseModel" />
    /// <seealso cref="BaseModel" />
    public class HourlyAirQualityModel : BaseModel
    {
        #region US Air Quality Index (AQI) Properties

        /// <summary>
        /// Gets or sets the US AQI.
        /// </summary>
        /// <value>
        /// The US AQI.
        /// </value>
        [JsonPropertyName("us_aqi")]
        public int?[]? US_Aqi { get; set; }

        /// <summary>
        /// Gets or sets the US AQI PM2.5.
        /// </summary>
        /// <value>
        /// The US AQI PM2.5.
        /// </value>
        [JsonPropertyName("us_aqi_pm2_5")]
        public double?[]? US_Pm2_5 { get; set; }

        /// <summary>
        /// Gets or sets the US AQI PM10.
        /// </summary>
        /// <value>
        /// The US AQI PM10.
        /// </value>
        [JsonPropertyName("us_aqi_pm10")]
        public double?[]? US_Pm10 { get; set; }

        /// <summary>
        /// Gets or sets the US AQI nitrogen dioxide.
        /// </summary>
        /// <value>
        /// The US AQI nitrogen dioxide.
        /// </value>
        [JsonPropertyName("us_aqi_nitrogen_dioxide")]
        public double?[]? US_NitrogenDioxide { get; set; }

        /// <summary>
        /// Gets or sets the US AQI carbon monoxide.
        /// </summary>
        /// <value>
        /// The US AQI carbon monoxide.
        /// </value>
        [JsonPropertyName("us_aqi_carbon_monoxide")]
        public double?[]? US_CarbonMonoxide { get; set; }

        /// <summary>
        /// Gets or sets the US AQI ozone.
        /// </summary>
        /// <value>
        /// The US AQI ozone.
        /// </value>
        [JsonPropertyName("us_aqi_ozone")]
        public double?[]? US_Ozone { get; set; }

        /// <summary>
        /// Gets or sets the US AQI sulphur dioxide.
        /// </summary>
        /// <value>
        /// The US AQI sulphur dioxide.
        /// </value>
        [JsonPropertyName("us_aqi_sulphur_dioxide")]
        public double?[]? US_SulphurDioxide { get; set; }

        #endregion

        #region European Air Quality Index (AQI) Properties

        /// <summary>
        /// Gets or sets the European AQI.
        /// </summary>
        /// <value>
        /// The European AQI.
        /// </value>
        [JsonPropertyName("european_aqi")]
        public int?[]? EU_Aqi { get; set; }

        /// <summary>
        /// Gets or sets the European AQI PM2.5.
        /// </summary>
        /// <value>
        /// The European AQI PM2.5.
        /// </value>
        [JsonPropertyName("european_aqi_pm2_5")]
        public double?[]? EU_Pm2_5 { get; set; }

        /// <summary>
        /// Gets or sets the European AQI PM10.
        /// </summary>
        /// <value>
        /// The European AQI PM10.
        /// </value>
        [JsonPropertyName("european_aqi_pm10")]
        public double?[]? EU_Pm10 { get; set; }

        /// <summary>
        /// Gets or sets the European AQI nitrogen dioxide.
        /// </summary>
        /// <value>
        /// The European AQI nitrogen dioxide.
        /// </value>
        [JsonPropertyName("european_aqi_nitrogen_dioxide")]
        public double?[]? EU_NitrogenDioxide { get; set; }

        /// <summary>
        /// Gets or sets the European AQI ozone.
        /// </summary>
        /// <value>
        /// The European AQI ozone.
        /// </value>
        [JsonPropertyName("european_aqi_ozone")]
        public double?[]? EU_Ozone { get; set; }

        /// <summary>
        /// Gets or sets the European AQI sulphur dioxide.
        /// </summary>
        /// <value>
        /// The European AQI sulphur dioxide.
        /// </value>
        [JsonPropertyName("european_aqi_sulphur_dioxide")]
        public double?[]? EU_SulphurDioxide { get; set; }

        #endregion

        #region General Air Quality Properties

        /// <summary>
        /// Gets or sets the PM10.
        /// </summary>
        /// <value>
        /// The PM10.
        /// </value>
        [JsonPropertyName("pm10")]
        public double?[]? Pm10 { get; set; }

        /// <summary>
        /// Gets or sets the PM2.5.
        /// </summary>
        /// <value>
        /// The PM2.5.
        /// </value>
        [JsonPropertyName("pm2_5")]
        public double?[]? Pm2_5 { get; set; }

        /// <summary>
        /// Gets or sets the carbon monoxide.
        /// </summary>
        /// <value>
        /// The carbon monoxide.
        /// </value>
        [JsonPropertyName("carbon_monoxide")]
        public double?[]? CarbonMonoxide { get; set; }

        /// <summary>
        /// Gets or sets the nitrogen dioxide.
        /// </summary>
        /// <value>
        /// The nitrogen dioxide.
        /// </value>
        [JsonPropertyName("nitrogen_dioxide")]
        public double?[]? NitrogenDioxide { get; set; }

        /// <summary>
        /// Gets or sets the sulphur dioxide.
        /// </summary>
        /// <value>
        /// The sulphur dioxide.
        /// </value>
        [JsonPropertyName("sulphur_dioxide")]
        public double?[]? SulphurDioxide { get; set; }

        /// <summary>
        /// Gets or sets the ozone.
        /// </summary>
        /// <value>
        /// The ozone.
        /// </value>
        [JsonPropertyName("ozone")]
        public double?[]? Ozone { get; set; }

        #endregion
    }
}
