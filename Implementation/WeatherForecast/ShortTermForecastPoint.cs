using System.Text.Json.Serialization;
using Xcalibur.Weather.Models.Services.OpenMeteo.ShortTermForecast;

namespace Xcalibur.Weather.Models.Implementation.WeatherForecast
{
    /// <summary>
    /// Represents a single 15-minute forecast point.
    /// </summary>
    /// <seealso cref="BaseForecastPoint" />
    public class ShortTermForecastPoint : BaseForecastPoint
    {
        #region Properties

        /// <summary>
        /// Gets or sets the date object.
        /// </summary>
        /// <value>
        /// The date object.
        /// </value>
        public DateTime? DateObject { get; set; }

        /// <summary>
        /// Gets or sets the temperature in Celsius.
        /// </summary>
        public double? TemperatureCelsius { get; set; }

        /// <summary>
        /// Gets or sets the apparent temperature.
        /// </summary>
        public double? ApparentTemperatureCelsius { get; set; }

        /// <summary>
        /// Gets or sets the dew point.
        /// </summary>
        public double? DewPointCelsius { get; set; }

        /// <summary>
        /// Gets or sets the relative humidity percentage.
        /// </summary>
        public double? RelativeHumidity { get; set; }

        /// <summary>
        /// Gets or sets the precipitation in millimeters.
        /// </summary>
        public double? PrecipitationMm { get; set; }

        /// <summary>
        /// Gets or sets the rain amount in millimeters.
        /// </summary>
        public double? RainMm { get; set; }

        /// <summary>
        /// Gets or sets the showers amount in millimeters.
        /// </summary>
        public double? ShowersMm { get; set; }

        /// <summary>
        /// Gets or sets the snowfall in centimeters.
        /// </summary>
        public double? SnowfallCm { get; set; }

        /// <summary>
        /// Gets or sets the snow depth on the ground in meters.
        /// </summary>
        public double? SnowfallHeightMeters { get; set; }

        /// <summary>
        /// Gets or sets the cloud cover percentage.
        /// </summary>
        public double? CloudCoverPercent { get; set; }

        /// <summary>
        /// Gets or sets the visibility in meters.
        /// </summary>
        public double? VisibilityMeters { get; set; }

        /// <summary>
        /// Gets or sets the wind speed in km/h.
        /// </summary>
        public double? WindSpeedKmh { get; set; }

        /// <summary>
        /// Gets or sets the wind direction in degrees.
        /// </summary>
        public double? WindDirectionDegrees { get; set; }

        /// <summary>
        /// Gets or sets the wind gusts in km/h.
        /// </summary>
        public double? WindGustsKmh { get; set; }

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ShortTermForecastPoint"/> class.
        /// </summary>
        [JsonConstructor]
        public ShortTermForecastPoint()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ShortTermForecastPoint" /> class from Open-Meteo data.
        /// </summary>
        /// <param name="data">The 15-minute forecast data.</param>
        /// <param name="index">The index in the time series arrays.</param>
        /// <param name="timeZone">The time zone.</param>
        public ShortTermForecastPoint(Minutely15Model? data, int index, string? timeZone = null)
        {
            if (data is null) return;
            Map(data, index, timeZone);
        }

        /// <summary>
        /// Maps the specified data.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="index">The index.</param>
        /// <param name="timeZone">The time zone.</param>
        public void Map(Minutely15Model? data, int index, string? timeZone = null)
        {
            if (data?.Time is null || index < 0 || index >= data.Time.Length) return;

            // Map data to forecast point
            var dateValue = data.Time[index];
            DateValue = dateValue;
            DateObject = DateTime.Parse(dateValue!);
            TimeZone = timeZone ?? null;

            // Map the rest of the properties from the data arrays
            TemperatureCelsius = GetValueAtIndex(data.Temperature2m, index);
            ApparentTemperatureCelsius = GetValueAtIndex(data.ApparentTemperature, index);
            DewPointCelsius = GetValueAtIndex(data.DewPoint2m, index);
            RelativeHumidity = GetValueAtIndex(data.RelativeHumidity2m, index);
            PrecipitationMm = GetValueAtIndex(data.Precipitation, index);
            RainMm = GetValueAtIndex(data.Rain, index);
            ShowersMm = GetValueAtIndex(data.Showers, index);
            SnowfallCm = GetValueAtIndex(data.Snowfall, index);
            SnowfallHeightMeters = GetValueAtIndex(data.SnowfallHeight, index);
            CloudCoverPercent = GetValueAtIndex(data.CloudCover, index);
            VisibilityMeters = GetValueAtIndex(data.Visibility, index);
            WindSpeedKmh = GetValueAtIndex(data.WindSpeed10m, index);
            WindDirectionDegrees = GetValueAtIndex(data.WindDirection10m, index);
            WindGustsKmh = GetValueAtIndex(data.WindGusts10m, index);
            WeatherCode = GetValueAtIndex(data.WeatherCode, index);
            IsDayTime = GetValueAtIndex(data.IsDay, index) == 1;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Creates a shallow copy of this point, so values can be adjusted without changing the original.
        /// </summary>
        /// <returns>A copy of this point.</returns>
        public ShortTermForecastPoint Clone() => (ShortTermForecastPoint)MemberwiseClone();

        #endregion
    }
}
