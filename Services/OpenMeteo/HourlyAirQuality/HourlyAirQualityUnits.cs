using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.OpenMeteo.HourlyAirQuality
{
    /// <summary>
    /// Units for each hourly air quality series.
    /// </summary>
    public class HourlyAirQualityUnits
    {
        /// <summary>
        /// Gets or sets the time unit.
        /// </summary>
        /// <value>
        /// The time unit.
        /// </value>
        [JsonPropertyName("time")]
        public string? Time { get; set; }

        #region US Air Quality Index (AQI) Unit Properties

        /// <summary>
        /// Gets or sets the US AQI unit.
        /// </summary>
        /// <value>
        /// The US AQI unit.
        /// </value>
        [JsonPropertyName("us_aqi")]
        public string? US_Aqi { get; set; }

        /// <summary>
        /// Gets or sets the US AQI PM2.5 unit.
        /// </summary>
        /// <value>
        /// The US AQI PM2.5 unit.
        /// </value>
        [JsonPropertyName("us_aqi_pm2_5")]
        public string? US_Pm2_5 { get; set; }

        /// <summary>
        /// Gets or sets the US AQI PM10 unit.
        /// </summary>
        /// <value>
        /// The US AQI PM10 unit.
        /// </value>
        [JsonPropertyName("us_aqi_pm10")]
        public string? US_Pm10 { get; set; }

        /// <summary>
        /// Gets or sets the US AQI nitrogen dioxide unit.
        /// </summary>
        /// <value>
        /// The US AQI nitrogen dioxide unit.
        /// </value>
        [JsonPropertyName("us_aqi_nitrogen_dioxide")]
        public string? US_NitrogenDioxide { get; set; }

        /// <summary>
        /// Gets or sets the US AQI carbon monoxide unit.
        /// </summary>
        /// <value>
        /// The US AQI carbon monoxide unit.
        /// </value>
        [JsonPropertyName("us_aqi_carbon_monoxide")]
        public string? US_CarbonMonoxide { get; set; }

        /// <summary>
        /// Gets or sets the US AQI ozone unit.
        /// </summary>
        /// <value>
        /// The US AQI ozone unit.
        /// </value>
        [JsonPropertyName("us_aqi_ozone")]
        public string? US_Ozone { get; set; }

        /// <summary>
        /// Gets or sets the US AQI sulphur dioxide unit.
        /// </summary>
        /// <value>
        /// The US AQI sulphur dioxide unit.
        /// </value>
        [JsonPropertyName("us_aqi_sulphur_dioxide")]
        public string? US_SulphurDioxide { get; set; }

        #endregion

        #region European Air Quality Index (AQI) Unit Properties

        /// <summary>
        /// Gets or sets the European AQI unit.
        /// </summary>
        /// <value>
        /// The European AQI unit.
        /// </value>
        [JsonPropertyName("european_aqi")]
        public string? EU_Aqi { get; set; }

        /// <summary>
        /// Gets or sets the European AQI PM2.5 unit.
        /// </summary>
        /// <value>
        /// The European AQI PM2.5 unit.
        /// </value>
        [JsonPropertyName("european_aqi_pm2_5")]
        public string? EU_Pm2_5 { get; set; }

        /// <summary>
        /// Gets or sets the European AQI PM10 unit.
        /// </summary>
        /// <value>
        /// The European AQI PM10 unit.
        /// </value>
        [JsonPropertyName("european_aqi_pm10")]
        public string? EU_Pm10 { get; set; }

        /// <summary>
        /// Gets or sets the European AQI nitrogen dioxide unit.
        /// </summary>
        /// <value>
        /// The European AQI nitrogen dioxide unit.
        /// </value>
        [JsonPropertyName("european_aqi_nitrogen_dioxide")]
        public string? EU_NitrogenDioxide { get; set; }

        /// <summary>
        /// Gets or sets the European AQI ozone unit.
        /// </summary>
        /// <value>
        /// The European AQI ozone unit.
        /// </value>
        [JsonPropertyName("european_aqi_ozone")]
        public string? EU_Ozone { get; set; }

        /// <summary>
        /// Gets or sets the European AQI sulphur dioxide unit.
        /// </summary>
        /// <value>
        /// The European AQI sulphur dioxide unit.
        /// </value>
        [JsonPropertyName("european_aqi_sulphur_dioxide")]
        public string? EU_SulphurDioxide { get; set; }

        #endregion

        #region General Air Quality Unit Properties

        /// <summary>
        /// Gets or sets the PM10 unit.
        /// </summary>
        /// <value>
        /// The PM10 unit.
        /// </value>
        [JsonPropertyName("pm10")]
        public string? Pm10 { get; set; }

        /// <summary>
        /// Gets or sets the PM2.5 unit.
        /// </summary>
        /// <value>
        /// The PM2.5 unit.
        /// </value>
        [JsonPropertyName("pm2_5")]
        public string? Pm2_5 { get; set; }

        /// <summary>
        /// Gets or sets the carbon monoxide unit.
        /// </summary>
        /// <value>
        /// The carbon monoxide unit.
        /// </value>
        [JsonPropertyName("carbon_monoxide")]
        public string? CarbonMonoxide { get; set; }

        /// <summary>
        /// Gets or sets the nitrogen dioxide unit.
        /// </summary>
        /// <value>
        /// The nitrogen dioxide unit.
        /// </value>
        [JsonPropertyName("nitrogen_dioxide")]
        public string? NitrogenDioxide { get; set; }

        /// <summary>
        /// Gets or sets the sulphur dioxide unit.
        /// </summary>
        /// <value>
        /// The sulphur dioxide unit.
        /// </value>
        [JsonPropertyName("sulphur_dioxide")]
        public string? SulphurDioxide { get; set; }

        /// <summary>
        /// Gets or sets the ozone unit.
        /// </summary>
        /// <value>
        /// The ozone unit.
        /// </value>
        [JsonPropertyName("ozone")]
        public string? Ozone { get; set; }

        #endregion
    }
}
