using System.Text.Json.Serialization;
using Xcalibur.Weather.Models.Implementation.Base;
using Xcalibur.Weather.Models.Services.OpenMeteo.DailyWeather;

namespace Xcalibur.Weather.Models.Implementation.WeatherForecast;

/// <summary>
/// Daily Forecast Point.
/// </summary>
/// <seealso cref="BaseForecastPoint" />
public class DailyForecastPoint : BaseForecastPoint
{
    #region Properties

    /// <summary>
    /// Gets or sets the date object.
    /// </summary>
    /// <value>
    /// The date object.
    /// </value>
    public DateOnly? DateObject { get; set; }

    /// <summary>
    /// Gets or sets the low temporary.
    /// </summary>
    /// <value>
    /// The low temporary.
    /// </value>
    public double? LowTemp { get; set; }

    /// <summary>
    /// Gets or sets the high temporary.
    /// </summary>
    /// <value>
    /// The high temporary.
    /// </value>
    public double? HighTemp { get; set; }

    /// <summary>
    /// Gets or sets the precipitation probability.
    /// </summary>
    /// <value>
    /// The precipitation probability.
    /// </value>
    public double? PrecipitationProbability { get; set; }

    /// <summary>
    /// Gets or sets the sunrise.
    /// </summary>
    /// <value>
    /// The sunrise.
    /// </value>
    public string? Sunrise { get; set; }

    /// <summary>
    /// Gets or sets the sunset.
    /// </summary>
    /// <value>
    /// The sunset.
    /// </value>
    public string? Sunset { get; set; }

    /// <summary>
    /// Gets or sets the duration of the daylight.
    /// </summary>
    /// <value>
    /// The duration of the daylight.
    /// </value>
    public double? DaylightDuration { get; set; }

    /// <summary>
    /// Gets or sets the duration of the sunshine.
    /// </summary>
    /// <value>
    /// The duration of the sunshine.
    /// </value>
    public double? SunshineDuration { get; set; }

    /// <summary>
    /// Gets or sets the rain sum.
    /// </summary>
    /// <value>
    /// The rain sum.
    /// </value>
    public double? RainSum { get; set; }

    /// <summary>
    /// Gets or sets the showers sum.
    /// </summary>
    /// <value>
    /// The showers sum.
    /// </value>
    public double? ShowersSum { get; set; }

    /// <summary>
    /// Gets or sets the snowfall sum.
    /// </summary>
    /// <value>
    /// The snowfall sum.
    /// </value>
    public double? SnowfallSum { get; set; }

    /// <summary>
    /// Gets or sets the precipitation sum.
    /// </summary>
    /// <value>
    /// The precipitation sum.
    /// </value>
    public double? PrecipitationSum { get; set; }

    /// <summary>
    /// Gets or sets the precipitation hours.
    /// </summary>
    /// <value>
    /// The precipitation hours.
    /// </value>
    public double? PrecipitationHours { get; set; }

    /// <summary>
    /// Gets or sets the relative humidity minimum.
    /// </summary>
    /// <value>
    /// The relative humidity minimum.
    /// </value>
    public double? RelativeHumidityMin { get; set; }

    /// <summary>
    /// Gets or sets the relative humidity maximum.
    /// </summary>
    /// <value>
    /// The relative humidity maximum.
    /// </value>
    public double? RelativeHumidityMax { get; set; }

    /// <summary>
    /// Gets or sets the wind speed10m maximum.
    /// </summary>
    /// <value>
    /// The wind speed10m maximum.
    /// </value>
    public double? WindSpeedMax { get; set; }

    /// <summary>
    /// Gets or sets the wind gusts10m maximum.
    /// </summary>
    /// <value>
    /// The wind gusts10m maximum.
    /// </value>
    public double? WindGustMax { get; set; }

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="DailyForecastPoint"/> class.
    /// </summary>
    [JsonConstructor]
    public DailyForecastPoint()
    {
        
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DailyForecastPoint" /> class.
    /// </summary>
    /// <param name="data">The data.</param>
    /// <param name="index">The index.</param>
    /// <param name="nowValue">The now value.</param>
    public DailyForecastPoint(DailyWeatherModel? data = null, int index = 0, string? nowValue = null)
    {
        if (data is null) return;
        Map(data, index, nowValue);
    }

    #endregion

    #region Methods

    /// <summary>
    /// Maps the specified data.
    /// </summary>
    /// <param name="data">The data.</param>
    /// <param name="index">The i.</param>
    /// <param name="nowValue">The now value.</param>
    public void Map(DailyWeatherModel? data, int index, string? nowValue = null)
    {
        if (data is null) return;
        
        // Date
        var dateValue = data.Time[index];
        DateValue = dateValue;
        DateObject = DateOnly.Parse(dateValue!);

        // Weather codes
        WeatherCode = data.WeatherCodes is not null && index < data.WeatherCodes.Length
            ? data.WeatherCodes[index]
            : WeatherCode;

        // Temp starts in Celsius by default.
        LowTemp = data.TemperatureMin is not null && index < data.TemperatureMin.Length
            ? data.TemperatureMin[index]
            : LowTemp;
        HighTemp = data.TemperatureMax is not null && index < data.TemperatureMax.Length
            ? data.TemperatureMax[index]
            : HighTemp;

        // Sunrise and Sunset
        Sunrise = data.Sunrise is not null && index < data.Sunrise.Length
            ? data.Sunrise[index]
            : Sunrise;
        Sunset = data.Sunset is not null && index < data.Sunset.Length
            ? data.Sunset[index]
            : Sunset;

        // Durations
        DaylightDuration = data.DaylightDuration is not null && index < data.DaylightDuration.Length
            ? data.DaylightDuration[index]
            : DaylightDuration;
        SunshineDuration = data.SunshineDuration is not null && index < data.SunshineDuration.Length
            ? data.SunshineDuration[index]
            : SunshineDuration;

        // Precipitation 
        RainSum = data.RainSum is not null && index < data.RainSum.Length
            ? data.RainSum[index]
            : RainSum;
        ShowersSum = data.ShowersSum is not null && index < data.ShowersSum.Length
            ? data.ShowersSum[index]
            : ShowersSum;
        SnowfallSum = data.SnowfallSum is not null && index < data.SnowfallSum.Length
            ? data.SnowfallSum[index]
            : SnowfallSum;
        PrecipitationSum = data.PrecipitationSum is not null && index < data.PrecipitationSum.Length
            ? data.PrecipitationSum[index]
            : PrecipitationSum;
        PrecipitationHours = data.PrecipitationHours is not null && index < data.PrecipitationHours.Length
            ? data.PrecipitationHours[index]
            : PrecipitationHours;
        PrecipitationProbability = data.PrecipitationProbabilityMax is not null && index < data.PrecipitationProbabilityMax.Length
            ? data.PrecipitationProbabilityMax[index]
            : PrecipitationProbability;

        // Relative Humidity
        RelativeHumidityMin = data.RelativeHumidityMin is not null && index < data.RelativeHumidityMin.Length
            ? data.RelativeHumidityMin[index]
            : RelativeHumidityMin;
        RelativeHumidityMax = data.RelativeHumidityMax is not null && index < data.RelativeHumidityMax.Length
            ? data.RelativeHumidityMax[index]
            : RelativeHumidityMax;

        // Wind
        WindSpeedMax = data.WindSpeedMax is not null && index < data.WindSpeedMax.Length
            ? data.WindSpeedMax[index]
            : WindSpeedMax;
        WindGustMax = data.WindGustsMax is not null && index < data.WindGustsMax.Length
            ? data.WindGustsMax[index]
            : WindGustMax;

        // Determine if this is the current day.
        IsCurrent = dateValue == nowValue;
    }

    #endregion
}

