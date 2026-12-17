namespace Xcalibur.Weather.Models.Implementation.Observations;

/// <summary>
/// Represents a unified weather observation from any regional source.
/// </summary>
public class WeatherObservation
{
    /// <summary>
    /// Station identifier
    /// </summary>
    public string? StationId { get; set; }

    /// <summary>
    /// Station name
    /// </summary>
    public string? StationName { get; set; }

    /// <summary>
    /// Station latitude
    /// </summary>
    public double Latitude { get; set; }

    /// <summary>
    /// Station longitude
    /// </summary>
    public double Longitude { get; set; }

    /// <summary>
    /// Elevation in meters
    /// </summary>
    public double? ElevationMeters { get; set; }

    /// <summary>
    /// Observation timestamp (UTC)
    /// </summary>
    public DateTimeOffset? Timestamp { get; set; }

    /// <summary>
    /// Temperature in Celsius at the standard 2 m screen level
    /// </summary>
    public double? TemperatureCelsius { get; set; }

    /// <summary>
    /// Gets temperatures the station measured at heights other than the 2 m screen level
    /// (for example, 5 cm above the ground).
    /// </summary>
    public List<HeightTemperature> TemperaturesAtHeight { get; } = [];

    /// <summary>
    /// Gets the apparent ("feels like") temperature in Celsius derived from the observed temperature,
    /// humidity and wind, or <c>null</c> when any of them is unknown.
    /// </summary>
    public double? ApparentTemperatureCelsius =>
        ApparentTemperatureCalculator.Calculate(TemperatureCelsius, RelativeHumidity, DewPointCelsius, WindSpeedKmh);

    /// <summary>
    /// Dew point in Celsius
    /// </summary>
    public double? DewPointCelsius { get; set; }

    /// <summary>
    /// Relative humidity percentage (0-100)
    /// </summary>
    public double? RelativeHumidity { get; set; }

    /// <summary>
    /// Wind speed in km/h
    /// </summary>
    public double? WindSpeedKmh { get; set; }

    /// <summary>
    /// Wind direction in degrees (0-360)
    /// </summary>
    public double? WindDirectionDegrees { get; set; }

    /// <summary>
    /// Wind gust speed in km/h
    /// </summary>
    public double? WindGustKmh { get; set; }

    /// <summary>
    /// Atmospheric pressure in hPa (millibars)
    /// </summary>
    public double? PressureHpa { get; set; }

    /// <summary>
    /// Visibility in kilometers
    /// </summary>
    public double? VisibilityKm { get; set; }

    /// <summary>
    /// Cloud cover description
    /// </summary>
    public string? CloudCover { get; set; }

    /// <summary>
    /// Total cloud cover percentage (0-100)
    /// </summary>
    public double? CloudCoverPercent { get; set; }

    /// <summary>
    /// Observed present weather as a WMO 4677 code (the subset used by the forecast models), or <c>null</c>
    /// when the station does not report present weather. Codes 0-3 describe sky state and are only set by
    /// stations that would otherwise have reported precipitation, fog or thunderstorms.
    /// </summary>
    public int? WeatherCode { get; set; }

    /// <summary>
    /// Weather condition description
    /// </summary>
    public string? Conditions
    {
        get;
        set
        {
            field = value;
            ParseThunderstormConditions();
        }
    }

    /// <summary>
    /// Precipitation in the last hour (mm)
    /// </summary>
    public double? PrecipitationLastHourMm { get; set; }

    /// <summary>
    /// Precipitation in the last 3 hours (mm)
    /// </summary>
    public double? PrecipitationLast3HoursMm { get; set; }

    /// <summary>
    /// Precipitation in the last 6 hours (mm)
    /// </summary>
    public double? PrecipitationLast6HoursMm { get; set; }

    /// <summary>
    /// Source region for this observation
    /// </summary>
    public WeatherRegion Region { get; set; }

    /// <summary>
    /// Gets or sets the observation source service (e.g., "NWS", "ECCC", "DWD", "METAR").
    /// </summary>
    public string? Source { get; set; }

    /// <summary>
    /// Distance from requested location (km)
    /// </summary>
    public double? DistanceKm { get; set; }

    /// <summary>
    /// Gets the nearby stations that filled fields the primary station did not report, nearest first.
    /// Temperature, dew point and humidity always come from the primary station.
    /// </summary>
    public List<ObservationContribution> SupplementalSources { get; } = [];

    /// <summary>
    /// Gets or sets whether thunderstorm conditions are present.
    /// True if any thunderstorm or lightning activity is detected in the Conditions field.
    /// </summary>
    public bool HasThunderstorms { get; set; }

    /// <summary>
    /// Gets or sets the specific type of thunderstorm condition observed.
    /// Based on METAR present weather codes and international weather standards.
    /// </summary>
    public ThunderStormCondition ThunderStormCondition { get; set; }

    /// <summary>
    /// Parses the Conditions string and sets HasThunderstorms and ThunderStormCondition.
    /// Should be called after populating the Conditions property.
    /// </summary>
    private void ParseThunderstormConditions()
    {
        ThunderStormCondition = ThunderstormConditionParser.Parse(Conditions);
        HasThunderstorms = ThunderStormCondition != ThunderStormCondition.None;
    }
}
