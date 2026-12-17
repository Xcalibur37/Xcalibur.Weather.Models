using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.Observations.Jma;

/// <summary>
/// JMA AMeDAS observation for a single station from the map snapshot endpoint.
/// Each numeric field is a two-element array: [value, qualityFlag].
/// A null first element means the value is not available for this station.
/// </summary>
public class JmaAmedasObservation
{
    /// <summary>Station pressure (hPa).</summary>
    [JsonPropertyName("pressure")]
    public List<double?>? Pressure { get; set; }

    /// <summary>Sea-level pressure (hPa).</summary>
    [JsonPropertyName("normalPressure")]
    public List<double?>? NormalPressure { get; set; }

    /// <summary>Air temperature (°C).</summary>
    [JsonPropertyName("temp")]
    public List<double?>? Temp { get; set; }

    /// <summary>Relative humidity (%).</summary>
    [JsonPropertyName("humidity")]
    public List<double?>? Humidity { get; set; }

    /// <summary>10-minute precipitation (mm).</summary>
    [JsonPropertyName("precipitation10m")]
    public List<double?>? Precipitation10m { get; set; }

    /// <summary>1-hour precipitation (mm).</summary>
    [JsonPropertyName("precipitation1h")]
    public List<double?>? Precipitation1h { get; set; }

    /// <summary>3-hour precipitation (mm).</summary>
    [JsonPropertyName("precipitation3h")]
    public List<double?>? Precipitation3h { get; set; }

    /// <summary>24-hour precipitation (mm).</summary>
    [JsonPropertyName("precipitation24h")]
    public List<double?>? Precipitation24h { get; set; }

    /// <summary>
    /// Wind direction as WMO compass sector (1=N, 2=NNE … 16=NNW; 0=calm).
    /// </summary>
    [JsonPropertyName("windDirection")]
    public List<double?>? WindDirection { get; set; }

    /// <summary>Wind speed (m/s).</summary>
    [JsonPropertyName("wind")]
    public List<double?>? Wind { get; set; }

    /// <summary>Maximum instantaneous wind direction (sector).</summary>
    [JsonPropertyName("maxWindDirection")]
    public List<double?>? MaxWindDirection { get; set; }

    /// <summary>Maximum instantaneous wind speed (m/s) — used as gust.</summary>
    [JsonPropertyName("maxWind")]
    public List<double?>? MaxWind { get; set; }

    /// <summary>Sunshine duration last 10 minutes (min).</summary>
    [JsonPropertyName("sun10m")]
    public List<double?>? Sun10m { get; set; }

    /// <summary>Sunshine duration last hour (h).</summary>
    [JsonPropertyName("sun1h")]
    public List<double?>? Sun1h { get; set; }

    /// <summary>Visibility (m). Only reported by staffed and automated weather offices.</summary>
    [JsonPropertyName("visibility")]
    public List<double?>? Visibility { get; set; }

    /// <summary>
    /// Present weather code (JMA AMeDAS weather table: 0 fine, 1 cloudy ... 16 thunder; 30 unknown, 31 missing).
    /// Only reported by staffed and automated weather offices, and only in the on-the-hour snapshots.
    /// </summary>
    [JsonPropertyName("weather")]
    public List<double?>? Weather { get; set; }
}
