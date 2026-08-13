using System.Text.Json.Serialization;
using Xcalibur.Weather.Models.Services.OpenMeteo.HourlyWeather;

namespace Xcalibur.Weather.Models.Implementation.WeatherForecast
{
    /// <summary>
    /// Hourly Forecast Point.
    /// </summary>
    /// <seealso cref="BaseForecastPoint" />
    public class HourlyForecastPoint : BaseForecastPoint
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
        /// Gets or sets the temperature.
        /// </summary>
        /// <value>
        /// The temperature.
        /// </value>
        public double? Temperature { get; set; }

        /// <summary>
        /// Gets or sets the relative humidity.
        /// </summary>
        /// <value>
        /// The relative humidity.
        /// </value>
        public double? RelativeHumidity { get; set; }

        /// <summary>
        /// Gets or sets the dew point.
        /// </summary>
        /// <value>
        /// The dew point.
        /// </value>
        public double? DewPoint { get; set; }

        /// <summary>
        /// Gets or sets the apparent temperature.
        /// </summary>
        /// <value>
        /// The apparent temperature.
        /// </value>
        public double? ApparentTemperature { get; set; }

        /// <summary>
        /// Gets or sets the precipitation probability.
        /// </summary>
        /// <value>
        /// The precipitation probability.
        /// </value>
        public double? PrecipitationProbability { get; set; }

        /// <summary>
        /// Gets or sets the precipitation.
        /// </summary>
        /// <value>
        /// The precipitation.
        /// </value>
        public double? Precipitation { get; set; }

        /// <summary>
        /// Gets or sets the rain.
        /// </summary>
        /// <value>
        /// The rain.
        /// </value>
        public double? Rain { get; set; }

        /// <summary>
        /// Gets or sets the showers.
        /// </summary>
        /// <value>
        /// The showers.
        /// </value>
        public double? Showers { get; set; }

        /// <summary>
        /// Gets or sets the snowfall.
        /// </summary>
        /// <value>
        /// The snowfall.
        /// </value>
        public double? Snowfall { get; set; }

        /// <summary>
        /// Gets or sets the snow depth.
        /// </summary>
        /// <value>
        /// The snow depth.
        /// </value>
        public double? SnowDepth { get; set; }

        /// <summary>
        /// Gets or sets the pressure MSL.
        /// </summary>
        /// <value>
        /// The pressure MSL.
        /// </value>
        public double? PressureMsl { get; set; }

        /// <summary>
        /// Gets or sets the surface pressure.
        /// </summary>
        /// <value>
        /// The surface pressure.
        /// </value>
        public double? SurfacePressure { get; set; }

        /// <summary>
        /// Gets or sets the cloud cover.
        /// </summary>
        /// <value>
        /// The cloud cover.
        /// </value>
        public double? CloudCover { get; set; }

        /// <summary>
        /// Gets or sets the visibility.
        /// </summary>
        /// <value>
        /// The visibility.
        /// </value>
        public double? Visibility { get; set; }

        /// <summary>
        /// Gets or sets the wind speed at 10m.
        /// </summary>
        /// <value>
        /// The wind speed10m.
        /// </value>
        public double? WindSpeed { get; set; }

        /// <summary>
        /// Gets or sets the wind direction at 10m.
        /// </summary>
        /// <value>
        /// The wind direction10m.
        /// </value>
        public double? WindDirection { get; set; }

        /// <summary>
        /// Gets or sets the wind gusts at 10m.
        /// </summary>
        /// <value>
        /// The wind gusts10m.
        /// </value>
        public double? WindGust { get; set; }


        /// <summary>
        /// Gets or sets the soil moisture9to27cm.
        /// </summary>
        /// <value>
        /// The soil moisture9to27cm.
        /// </value>
        public double? SoilMoisture9to27cm { get; set; }


        /// <summary>
        /// Gets or sets the soil moisture27to81cm.
        /// </summary>
        /// <value>
        /// The soil moisture27to81cm.
        /// </value>
        public double? SoilMoisture27to81cm { get; set; }

        /// <summary>
        /// Gets or sets the uv index maximum.
        /// </summary>
        /// <value>
        /// The uv index maximum.
        /// </value>
        // ReSharper disable once InconsistentNaming
        public double? UVIndex { get; set; }

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="HourlyForecastPoint"/> class.
        /// </summary>
        [JsonConstructor]
        public HourlyForecastPoint()
        {
            
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DetailedForecastPoint" /> class.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="index">The index.</param>
        /// <param name="timeZone">The time zone.</param>
        /// <param name="isCurrent">if set to <c>true</c> [is current].</param>
        public HourlyForecastPoint(HourlyWeatherModel? data = null, int index = 0, string? timeZone = null, bool isCurrent = false)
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
        /// <param name="index">The index.</param>
        /// <param name="timeZone">The time zone.</param>
        /// <param name="isCurrent">if set to <c>true</c> [is current].</param>
        public void Map(HourlyWeatherModel? data, int index, string? timeZone = null, bool isCurrent = false)
        {
            // Validate index bounds for primary time array
            if (data?.Time is null || index < 0 || index >= data.Time.Length) return;

            // Map data to forecast point
            var dateValue = data.Time[index];
            DateValue = dateValue;
            DateObject = DateTime.Parse(dateValue!);
            TimeZone = timeZone ?? null;

            // Weather codes
            WeatherCode = GetValueAtIndex(data.WeatherCodes, index, WeatherCode);

            // Temperature - starts in Celsius by default
            Temperature = GetValueAtIndex(data.Temperature2m, index, Temperature);
            ApparentTemperature = GetValueAtIndex(data.ApparentTemperature, index, ApparentTemperature);

            // Humidity
            RelativeHumidity = GetValueAtIndex(data.RelativeHumidity2m, index, RelativeHumidity);

            // Dew Point
            DewPoint = GetValueAtIndex(data.DewPoint2m, index, DewPoint);

            // Precipitation
            PrecipitationProbability = GetValueAtIndex(data.PrecipitationProbability, index, PrecipitationProbability);
            Precipitation = GetValueAtIndex(data.Precipitation, index, Precipitation);
            Rain = GetValueAtIndex(data.Rain, index, Rain);
            Showers = GetValueAtIndex(data.Showers, index, Showers);
            Snowfall = GetValueAtIndex(data.Snowfall, index, Snowfall);
            SnowDepth = GetValueAtIndex(data.SnowDepth, index, SnowDepth);

            // Pressure
            PressureMsl = GetValueAtIndex(data.PressureMsl, index, PressureMsl);
            SurfacePressure = GetValueAtIndex(data.SurfacePressure, index, SurfacePressure);

            // Cloud Cover
            CloudCover = GetValueAtIndex(data.CloudCover, index, CloudCover);

            // Visibility
            Visibility = GetValueAtIndex(data.Visibility, index, Visibility);

            // Wind
            WindSpeed = GetValueAtIndex(data.WindSpeed10m, index, WindSpeed);
            WindDirection = GetValueAtIndex(data.WindDirection10m, index, WindDirection);
            WindGust = GetValueAtIndex(data.WindGusts10m, index, WindGust);

            // Soil Moisture
            SoilMoisture9to27cm = GetValueAtIndex(data.SoilMoisture9to27cm, index, SoilMoisture9to27cm);
            SoilMoisture27to81cm = GetValueAtIndex(data.SoilMoisture27to81cm, index, SoilMoisture27to81cm);

            // UV Index
            UVIndex = GetValueAtIndex(data.UVIndex, index, UVIndex);

            // Is Day Time
            IsDayTime = data.IsDay is not null && index < data.IsDay.Length && data.IsDay[index] == 1;

            // Is Current
            IsCurrent = isCurrent;
        }

        #endregion
    }
}
