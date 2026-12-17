namespace Xcalibur.Weather.Models.Implementation.Observations;

/// <summary>
/// Calculates the apparent ("feels like") temperature using the Australian Bureau of Meteorology
/// formulation of Steadman's apparent temperature for shade conditions:
/// <c>AT = Ta + 0.33e - 0.70ws - 4.00</c>, where <c>e</c> is the water vapour pressure (hPa)
/// and <c>ws</c> the wind speed (m/s). This is the same base formula Open-Meteo uses, without
/// the solar radiation term that only a forecast model can supply.
/// </summary>
public static class ApparentTemperatureCalculator
{
    private const double VapourPressureCoefficient = 6.105;
    private const double MagnusCoefficientA = 17.27;
    private const double MagnusCoefficientB = 237.7;
    private const double HumidityCoefficient = 0.33;
    private const double WindCoefficient = 0.70;
    private const double Offset = 4.00;
    private const double KmhPerMetrePerSecond = 3.6;

    /// <summary>
    /// Calculates the apparent temperature.
    /// </summary>
    /// <param name="temperatureCelsius">The air temperature in Celsius.</param>
    /// <param name="relativeHumidity">The relative humidity (0-100). Preferred over the dew point when both are present.</param>
    /// <param name="dewPointCelsius">The dew point in Celsius, used when the relative humidity is unknown.</param>
    /// <param name="windSpeedKmh">The wind speed in km/h.</param>
    /// <returns>The apparent temperature in Celsius, or <c>null</c> when temperature, wind or humidity is unknown.</returns>
    public static double? Calculate(double? temperatureCelsius, double? relativeHumidity, double? dewPointCelsius, double? windSpeedKmh)
    {
        if (temperatureCelsius is not { } temperature || !double.IsFinite(temperature)) return null;
        if (windSpeedKmh is not { } wind || !double.IsFinite(wind)) return null;

        double vapourPressure;
        if (relativeHumidity is { } humidity && double.IsFinite(humidity))
        {
            vapourPressure = Math.Clamp(humidity, 0.0, 100.0) / 100.0 * SaturationVapourPressure(temperature);
        }
        else if (dewPointCelsius is { } dewPoint && double.IsFinite(dewPoint))
        {
            // The vapour pressure at the dew point is the actual vapour pressure; it cannot exceed saturation
            vapourPressure = SaturationVapourPressure(Math.Min(dewPoint, temperature));
        }
        else
        {
            return null;
        }

        var windSpeedMetresPerSecond = Math.Max(0.0, wind) / KmhPerMetrePerSecond;
        return temperature + HumidityCoefficient * vapourPressure - WindCoefficient * windSpeedMetresPerSecond - Offset;
    }

    /// <summary>
    /// Calculates the saturation vapour pressure (hPa) at the given temperature.
    /// </summary>
    private static double SaturationVapourPressure(double temperatureCelsius) =>
        VapourPressureCoefficient * Math.Exp(MagnusCoefficientA * temperatureCelsius / (MagnusCoefficientB + temperatureCelsius));
}
