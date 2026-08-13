using System.Text.Json.Serialization;
using Xcalibur.Weather.Models.Helpers;
using Xcalibur.Weather.Models.Services.OpenMeteo.CurrentAirQuality;
using Xcalibur.Weather.Models.Services.OpenMeteo.HourlyAirQuality;

namespace Xcalibur.Weather.Models.Implementation.AirQuality
{
    /// <summary>
    /// Air Quality Point.
    /// </summary>
    public class AirQualityPoint
    {
        #region Properties 
        
        /// <summary>
        /// Gets or sets the time.
        /// </summary>
        /// <value>
        /// The time.
        /// </value>
        public string? Time { get; set; }

        /// <summary>
        /// Gets or sets the time zone.
        /// </summary>
        /// <value>
        /// The time zone.
        /// </value>
        public string? TimeZone { get; set; }

        /// <summary>
        /// Gets or sets the date object.
        /// </summary>
        /// <value>
        /// The date object.
        /// </value>
        public DateTime? DateObject { get; set; }

        /// <summary>
        /// Gets or sets the interval.
        /// </summary>
        /// <value>
        /// The interval.
        /// </value>
        public int Interval { get; set; }

        /// <summary>
        /// Gets or sets the is current date.
        /// </summary>
        /// <value>
        /// The is current date.
        /// </value>
        public bool IsCurrent { get; set; } = false;

        #region US Air Quality Index (AQI) Properties

        /// <summary>
        /// Gets or sets the us aqi.
        /// </summary>
        /// <value>
        /// The us aqi.
        /// </value>
        public int? UsAqi
        {
            get;
            set
            {
                field = value;
                UsAqiValue = value.GetUsAqiValueDescription();
                UsAqiDetails = value.GetUsAqiValueDetails();
            }
        }

        /// <summary>
        /// Gets or sets the US AQI value.
        /// </summary>
        /// <value>
        /// The US AQI value.
        /// </value>
        public string? UsAqiValue { get; private set; }

        /// <summary>
        /// Gets the US AQI details.
        /// </summary>
        /// <value>
        /// The US AQI details.
        /// </value>
        public string? UsAqiDetails { get; private set; }

        /// <summary>
        /// Gets or sets the PM2 5.
        /// </summary>
        /// <value>
        /// The PM2 5.
        /// </value>
        public double? UsPm25 { get; set; }

        /// <summary>
        /// Gets or sets the PM10.
        /// </summary>
        /// <value>
        /// The PM10.
        /// </value>
        public double? UsPm10 { get; set; }

        /// <summary>
        /// Gets or sets the nitrogen dioxide.
        /// </summary>
        /// <value>
        /// The nitrogen dioxide.
        /// </value>
        public double? UsNitrogenDioxide { get; set; }

        /// <summary>
        /// Gets or sets the ozone.
        /// </summary>
        /// <value>
        /// The ozone.
        /// </value>
        public double? UsOzone { get; set; }

        /// <summary>
        /// Gets or sets the sulphur dioxide.
        /// </summary>
        /// <value>
        /// The sulphur dioxide.
        /// </value>
        public double? UsSulphurDioxide { get; set; }

        /// <summary>
        /// Gets or sets the carbon monoxide.
        /// </summary>
        /// <value>
        /// The carbon monoxide.
        /// </value>
        public double? UsCarbonMonoxide { get; set; }

        #endregion

        #region EU Air Quality Index (AQI) Properties

        /// <summary>
        /// Gets or sets the us aqi.
        /// </summary>
        /// <value>
        /// The us aqi.
        /// </value>
        public int? EuAqi
        {
            get;
            set
            {
                field = value;
                EuAqiValue = value.GetEuAqiValueDescription();
                EuAqiDetails = value.GetEuAqiValueDetails();
            }
        }

        /// <summary>
        /// Gets or sets the EU AQI value.
        /// </summary>
        /// <value>
        /// The EU AQI value.
        /// </value>
        public string? EuAqiValue { get; private set; }

        /// <summary>
        /// Gets the EU AQI details.
        /// </summary>
        /// <value>
        /// The EU AQI details.
        /// </value>
        public string? EuAqiDetails { get; private set; }

        /// <summary>
        /// Gets or sets the PM2 5.
        /// </summary>
        /// <value>
        /// The PM2 5.
        /// </value>
        public double? EuPm25 { get; set; }

        /// <summary>
        /// Gets or sets the PM10.
        /// </summary>
        /// <value>
        /// The PM10.
        /// </value>
        public double? EuPm10 { get; set; }

        /// <summary>
        /// Gets or sets the nitrogen dioxide.
        /// </summary>
        /// <value>
        /// The nitrogen dioxide.
        /// </value>
        public double? EuNitrogenDioxide { get; set; }

        /// <summary>
        /// Gets or sets the ozone.
        /// </summary>
        /// <value>
        /// The ozone.
        /// </value>
        public double? EuOzone { get; set; }

        /// <summary>
        /// Gets or sets the sulphur dioxide.
        /// </summary>
        /// <value>
        /// The sulphur dioxide.
        /// </value>
        public double? EuSulphurDioxide { get; set; }
        
        #endregion

        #region General Air Quality Index (AQI) Properties

        /// <summary>
        /// Gets or sets the PM10.
        /// </summary>
        /// <value>
        /// The PM10.
        /// </value>
        public double? Pm10 { get; set; }

        /// <summary>
        /// Gets or sets the carbon monoxide.
        /// </summary>
        /// <value>
        /// The carbon monoxide.
        /// </value>
        public double? CarbonMonoxide { get; set; }

        /// <summary>
        /// Gets or sets the PM2 5.
        /// </summary>
        /// <value>
        /// The PM2 5.
        /// </value>
        public double? Pm25 { get; set; }

        /// <summary>
        /// Gets or sets the nitrogen dioxide.
        /// </summary>
        /// <value>
        /// The nitrogen dioxide.
        /// </value>
        public double? NitrogenDioxide { get; set; }

        /// <summary>
        /// Gets or sets the sulphur dioxide.
        /// </summary>
        /// <value>
        /// The sulphur dioxide.
        /// </value>
        public double? SulphurDioxide { get; set; }

        /// <summary>
        /// Gets or sets the ozone.
        /// </summary>
        /// <value>
        /// The ozone.
        /// </value>
        public double? Ozone { get; set; }

        #endregion

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="AirQualityPoint"/> class.
        /// </summary>
        [JsonConstructor]
        public AirQualityPoint()
        {
            
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AirQualityPoint" /> class.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="timeZone">The time zone.</param>
        public AirQualityPoint(CurrentAirQualityModel? data = null, string? timeZone = null)
        {
            if (data is null) return;
            Map(data, timeZone);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AirQualityPoint" /> class.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="index">The index.</param>
        /// <param name="timeZone">The time zone.</param>
        /// <param name="isCurrent">if set to <c>true</c> [is current].</param>
        public AirQualityPoint(HourlyAirQualityModel? data = null, int index = 0, string? timeZone = null, bool isCurrent = false)
        {
            if (data is null) return;
            Map(data, index, timeZone, isCurrent);
        }

        #endregion

        #region Methods

        /// <summary>
        /// Maps the specified data.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="timeZone">The time zone.</param>
        private void Map(CurrentAirQualityModel? data, string? timeZone = null)
        {
            if (data is null) return;
            Time = data.Time;
            TimeZone = timeZone ?? null;
            Interval = data.Interval;

            // US Air Quality Index (AQI)
            UsAqi = data.US_Aqi;
            UsPm25 = data.US_Pm2_5;
            UsPm10 = data.US_Pm10;
            UsNitrogenDioxide = data.US_NitrogenDioxide;
            UsOzone = data.US_Ozone;
            UsSulphurDioxide = data.US_SulphurDioxide;
            UsCarbonMonoxide = data.US_CarbonMonoxide;

            // EU Air Quality Index (AQI)
            EuAqi = data.EU_Aqi;
            EuPm25 = data.EU_Pm2_5;
            EuPm10 = data.EU_Pm10;
            EuNitrogenDioxide = data.EU_NitrogenDioxide;
            EuOzone = data.EU_Ozone;
            EuSulphurDioxide = data.EU_SulphurDioxide;

            // // General
            Pm10 = data.Pm10;
            CarbonMonoxide = data.CarbonMonoxide;
            Pm25 = data.Pm2_5;
            NitrogenDioxide = data.NitrogenDioxide;
            SulphurDioxide = data.SulphurDioxide;
            Ozone = data.Ozone;
        }

        /// <summary>
        /// Maps the specified data for hourly data models
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="index">The index.</param>
        /// <param name="">The .</param>
        /// <param name="timeZone">The time zone.</param>
        /// <param name="isCurrent">if set to <c>true</c> [is current].</param>
        private void Map(HourlyAirQualityModel? data, int index, string? timeZone = null, bool isCurrent = false)
        {
            if (data is null) return;
            Time = data.Time[index];
            TimeZone = timeZone ?? null;
            
            // Map data to forecast point
            var dateValue = data.Time[index];
            DateObject = DateTime.Parse(dateValue!);

            // US Air Quality Index (AQI)
            UsAqi = data.US_Aqi is not null && index < data.US_Aqi.Length
                ? data.US_Aqi[index]
                : UsAqi;

            UsPm25 = data.US_Pm2_5 is not null && index < data.US_Pm2_5.Length
                ? data.US_Pm2_5[index]
                : UsPm25;
            UsPm10 = data.US_Pm10 is not null && index < data.US_Pm10.Length
                ? data.US_Pm10[index]
                : UsPm10;
            UsNitrogenDioxide = data.US_NitrogenDioxide is not null && index < data.US_NitrogenDioxide.Length
                ? data.US_NitrogenDioxide[index]
                : UsNitrogenDioxide;
            UsOzone = data.US_Ozone is not null && index < data.US_Ozone.Length
                ? data.US_Ozone[index]
                : UsOzone;
            UsSulphurDioxide = data.US_SulphurDioxide is not null && index < data.US_SulphurDioxide.Length
                ? data.US_SulphurDioxide[index]
                : UsSulphurDioxide;
            UsCarbonMonoxide = data.US_CarbonMonoxide is not null && index < data.US_CarbonMonoxide.Length
                ? data.US_CarbonMonoxide[index]
                : UsCarbonMonoxide;

            // EU Air Quality Index (AQI)
            EuAqi = data.EU_Aqi is not null && index < data.EU_Aqi.Length
                ? data.EU_Aqi[index]
                : EuAqi;
            EuPm25 = data.EU_Pm2_5 is not null && index < data.EU_Pm2_5.Length
                ? data.EU_Pm2_5[index]
                : EuPm25;
            EuPm10 = data.EU_Pm10 is not null && index < data.EU_Pm10.Length
                ? data.EU_Pm10[index]
                : EuPm10;
            EuNitrogenDioxide = data.EU_NitrogenDioxide is not null && index < data.EU_NitrogenDioxide.Length
                ? data.EU_NitrogenDioxide[index]
                : EuNitrogenDioxide;
            EuOzone = data.EU_Ozone is not null && index < data.EU_Ozone.Length
                ? data.EU_Ozone[index]
                : EuOzone;
            EuSulphurDioxide = data.EU_SulphurDioxide is not null && index < data.EU_SulphurDioxide.Length
                ? data.EU_SulphurDioxide[index]
                : EuSulphurDioxide;

            // // General
            Pm10 = data.Pm10 is not null && index < data.Pm10.Length
                ? data.Pm10[index]
                : Pm10;
            CarbonMonoxide = data.CarbonMonoxide is not null && index < data.CarbonMonoxide.Length
                ? data.CarbonMonoxide[index]
                : CarbonMonoxide;
            Pm25 = data.Pm2_5 is not null && index < data.Pm2_5.Length
                ? data.Pm2_5[index]
                : Pm25;
            NitrogenDioxide = data.NitrogenDioxide is not null && index < data.NitrogenDioxide.Length
                ? data.NitrogenDioxide[index]
                : NitrogenDioxide;
            SulphurDioxide = data.SulphurDioxide is not null && index < data.SulphurDioxide.Length
                ? data.SulphurDioxide[index]
                : SulphurDioxide;
            Ozone = data.Ozone is not null && index < data.Ozone.Length
                ? data.Ozone[index]
                : Ozone;

            // Is Current
            IsCurrent = isCurrent;
        }

        #endregion
    }
}
