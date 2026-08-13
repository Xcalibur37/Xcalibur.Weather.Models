using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.Observations.Eccc;

/// <summary>
/// Observation properties
/// </summary>
public class EcccObservationProperties
{
    [JsonPropertyName("station_id")]
    public string? StationId { get; set; }

    [JsonPropertyName("station_name")]
    public string? StationName { get; set; }

    [JsonPropertyName("elev")]
    public double? Elev { get; set; }

    [JsonPropertyName("air_temp")]
    public double? AirTemp { get; set; }

    [JsonPropertyName("dewpoint")]
    public double? Dewpoint { get; set; }

    [JsonPropertyName("rel_hum")]
    public double? RelHum { get; set; }

    [JsonPropertyName("wind_dir")]
    public double? WindDir { get; set; }

    [JsonPropertyName("wind_spd")]
    public double? WindSpd { get; set; }

    [JsonPropertyName("wind_gust")]
    public double? WindGust { get; set; }

    [JsonPropertyName("visibility")]
    public double? Visibility { get; set; }

    [JsonPropertyName("stn_press")]
    public double? StnPress { get; set; }

    [JsonPropertyName("msl_press")]
    public double? MslPress { get; set; }

    [JsonPropertyName("precip_amt_1hr")]
    public double? PrecipAmt1Hr { get; set; }

    [JsonPropertyName("obs_time")]
    public DateTimeOffset? ObsTime { get; set; }

    [JsonPropertyName("conditions")]
    public string? Conditions { get; set; }
}
