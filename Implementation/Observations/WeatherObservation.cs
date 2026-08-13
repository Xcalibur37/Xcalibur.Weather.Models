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
    /// Temperature in Celsius
    /// </summary>
    public double? TemperatureCelsius { get; set; }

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
        if (string.IsNullOrEmpty(Conditions))
        {
            HasThunderstorms = false;
            ThunderStormCondition = ThunderStormCondition.None;
            return;
        }

        var conditions = Conditions.ToUpperInvariant();
        HasThunderstorms = true;

        // Check for specific thunderstorm types (order matters - most specific first)
        if (conditions.Contains("TSGR") || conditions.Contains("TSGS"))
        {
            ThunderStormCondition = ThunderStormCondition.ThunderstormWithHail;
        }
        else if (conditions.Contains("TSRA"))
        {
            ThunderStormCondition = ThunderStormCondition.ThunderstormWithRain;
        }
        else if (conditions.Contains("TSSN"))
        {
            ThunderStormCondition = ThunderStormCondition.ThunderstormWithSnow;
        }
        else if (conditions.Contains("TSDZ"))
        {
            ThunderStormCondition = ThunderStormCondition.ThunderstormWithDrizzle;
        }
        else if (conditions.Contains("+TS"))
        {
            ThunderStormCondition = ThunderStormCondition.HeavyThunderstorm;
        }
        else if (conditions.Contains("-TS"))
        {
            ThunderStormCondition = ThunderStormCondition.LightThunderstorm;
        }
        else if (conditions.Contains("VCTS"))
        {
            ThunderStormCondition = ThunderStormCondition.ThunderstormInVicinity;
        }
        else if (conditions.Contains("TS"))
        {
            ThunderStormCondition = ThunderStormCondition.Thunderstorm;
        }
        else if (conditions.Contains("FRQ") && (conditions.Contains("LTG") || conditions.Contains("LTNG")))
        {
            ThunderStormCondition = ThunderStormCondition.LightningFrequent;
        }
        else if (conditions.Contains("OCNL") && (conditions.Contains("LTG") || conditions.Contains("LTNG")))
        {
            ThunderStormCondition = ThunderStormCondition.LightningOccasional;
        }
        else if (conditions.Contains("DSNT") && (conditions.Contains("LTG") || conditions.Contains("LTNG")))
        {
            ThunderStormCondition = ThunderStormCondition.LightningDistant;
        }
        else if (conditions.Contains("LTG") || conditions.Contains("LTNG"))
        {
            ThunderStormCondition = ThunderStormCondition.Lightning;
        }
        else
        {
            HasThunderstorms = false;
            ThunderStormCondition = ThunderStormCondition.None;
        }
    }
}
