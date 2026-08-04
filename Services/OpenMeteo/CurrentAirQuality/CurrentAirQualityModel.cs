using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.OpenMeteo.CurrentAirQuality
{
    /// <summary>
    /// Air Quality Model.
    /// </summary>
    public class CurrentAirQualityModel
    {
        /// <summary>
        /// Gets or sets the time.
        /// </summary>
        /// <value>
        /// The time.
        /// </value>
        [JsonPropertyName("time")]
        public string? Time { get; set; }

        /// <summary>
        /// Gets or sets the interval.
        /// </summary>
        /// <value>
        /// The interval.
        /// </value>
        [JsonPropertyName("interval")]
        public int Interval { get; set; }

        #region US Air Quality Index (AQI) Properties

        /// <summary>
        /// Gets or sets the us aqi.
        /// </summary>
        /// <value>
        /// The us aqi.
        /// </value>
        [JsonPropertyName("us_aqi")]
        public int? US_Aqi { get; set; }

        /// <summary>
        /// Gets or sets the PM2 5.
        /// </summary>
        /// <value>
        /// The PM2 5.
        /// </value>
        [JsonPropertyName("us_aqi_pm2_5")]
        public double? US_Pm2_5 { get; set; }

        /// <summary>
        /// Gets or sets the PM10.
        /// </summary>
        /// <value>
        /// The PM10.
        /// </value>
        [JsonPropertyName("us_aqi_pm10")]
        public double? US_Pm10 { get; set; }

        /// <summary>
        /// Gets or sets the nitrogen dioxide.
        /// </summary>
        /// <value>
        /// The nitrogen dioxide.
        /// </value>
        [JsonPropertyName("us_aqi_nitrogen_dioxide")]
        public double? US_NitrogenDioxide { get; set; }

        /// <summary>
        /// Gets or sets the ozone.
        /// </summary>
        /// <value>
        /// The ozone.
        /// </value>
        [JsonPropertyName("us_aqi_ozone")]
        public double? US_Ozone { get; set; }

        /// <summary>
        /// Gets or sets the sulphur dioxide.
        /// </summary>
        /// <value>
        /// The sulphur dioxide.
        /// </value>
        [JsonPropertyName("us_aqi_sulphur_dioxide")]
        public double? US_SulphurDioxide { get; set; }

        /// <summary>
        /// Gets or sets the carbon monoxide.
        /// </summary>
        /// <value>
        /// The carbon monoxide.
        /// </value>
        [JsonPropertyName("us_aqi_carbon_monoxide")]
        public double? US_CarbonMonoxide { get; set; }

        #endregion

        #region EU Air Quality Index (AQI) Properties

        /// <summary>
        /// Gets or sets the us aqi.
        /// </summary>
        /// <value>
        /// The us aqi.
        /// </value>
        [JsonPropertyName("european_aqi")]
        public int? EU_Aqi { get; set; }

        /// <summary>
        /// Gets or sets the PM2 5.
        /// </summary>
        /// <value>
        /// The PM2 5.
        /// </value>
        [JsonPropertyName("european_aqi_pm2_5")]
        public double? EU_Pm2_5 { get; set; }

        /// <summary>
        /// Gets or sets the PM10.
        /// </summary>
        /// <value>
        /// The PM10.
        /// </value>
        [JsonPropertyName("european_aqi_pm10")]
        public double? EU_Pm10 { get; set; }

        /// <summary>
        /// Gets or sets the nitrogen dioxide.
        /// </summary>
        /// <value>
        /// The nitrogen dioxide.
        /// </value>
        [JsonPropertyName("european_aqi_nitrogen_dioxide")]
        public double? EU_NitrogenDioxide { get; set; }

        /// <summary>
        /// Gets or sets the ozone.
        /// </summary>
        /// <value>
        /// The ozone.
        /// </value>
        [JsonPropertyName("european_aqi_ozone")]
        public double? EU_Ozone { get; set; }

        /// <summary>
        /// Gets or sets the sulphur dioxide.
        /// </summary>
        /// <value>
        /// The sulphur dioxide.
        /// </value>
        [JsonPropertyName("european_aqi_sulphur_dioxide")]
        public double? EU_SulphurDioxide { get; set; }
        
        #endregion

        #region General Air Quality Index (AQI) Properties

        /// <summary>
        /// Gets or sets the PM2 5.
        /// </summary>
        /// <value>
        /// The PM2 5.
        /// </value>
        [JsonPropertyName("pm2_5")]
        public double? Pm2_5 { get; set; }

        /// <summary>
        /// Gets or sets the PM10.
        /// </summary>
        /// <value>
        /// The PM10.
        /// </value>
        [JsonPropertyName("pm10")]
        public double? Pm10 { get; set; }

        /// <summary>
        /// Gets or sets the nitrogen dioxide.
        /// </summary>
        /// <value>
        /// The nitrogen dioxide.
        /// </value>
        [JsonPropertyName("nitrogen_dioxide")]
        public double? NitrogenDioxide { get; set; }

        /// <summary>
        /// Gets or sets the ozone.
        /// </summary>
        /// <value>
        /// The ozone.
        /// </value>
        [JsonPropertyName("ozone")]
        public double? Ozone { get; set; }

        /// <summary>
        /// Gets or sets the sulphur dioxide.
        /// </summary>
        /// <value>
        /// The sulphur dioxide.
        /// </value>
        [JsonPropertyName("sulphur_dioxide")]
        public double? SulphurDioxide { get; set; }

        /// <summary>
        /// Gets or sets the carbon monoxide.
        /// </summary>
        /// <value>
        /// The carbon monoxide.
        /// </value>
        [JsonPropertyName("carbon_monoxide")]
        public double? CarbonMonoxide { get; set; }

        #endregion
    }
}
