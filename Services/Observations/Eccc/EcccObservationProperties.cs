using System.Text.Json.Serialization;
using Xcalibur.Weather.Models.Services.Observations.Metar;

namespace Xcalibur.Weather.Models.Services.Observations.Eccc;

/// <summary>
/// Properties of a single SWOB (Surface Weather Observation) record from the ECCC OGC API
/// (<c>api.weather.gc.ca/collections/swob-realtime</c>).
/// </summary>
/// <remarks>
/// Each measured element has an optional companion <c>{name}-qa</c> field; a value of 100 means
/// the element passed quality control. Hourly NAV CANADA records carry sea-level pressure,
/// visibility and cloud amount; minutely MSC AUTO records generally do not.
/// </remarks>
public class EcccObservationProperties
{
    /// <summary>
    /// Gets or sets the MSC station identifier.
    /// </summary>
    [JsonPropertyName("msc_id-value")]
    public string? MscId { get; set; }

    /// <summary>
    /// Gets or sets the ICAO identifier (aviation stations only).
    /// </summary>
    [JsonPropertyName("icao_stn_id-value")]
    public string? IcaoId { get; set; }

    /// <summary>
    /// Gets or sets the Transport Canada identifier.
    /// </summary>
    [JsonPropertyName("tc_id-value")]
    public string? TcId { get; set; }

    /// <summary>
    /// Gets or sets the station name.
    /// </summary>
    [JsonPropertyName("stn_nam-value")]
    public string? StationName { get; set; }

    /// <summary>
    /// Gets or sets the observation time (UTC).
    /// </summary>
    [JsonPropertyName("obs_date_tm")]
    public DateTimeOffset? ObsDateTime { get; set; }

    /// <summary>
    /// Gets or sets the air temperature (°C).
    /// </summary>
    [JsonPropertyName("air_temp")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? AirTemp { get; set; }

    /// <summary>
    /// Gets or sets the air temperature QA flag.
    /// </summary>
    [JsonPropertyName("air_temp-qa")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? AirTempQa { get; set; }

    /// <summary>
    /// Gets or sets the dew point temperature (°C).
    /// </summary>
    [JsonPropertyName("dwpt_temp")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? DewPoint { get; set; }

    /// <summary>
    /// Gets or sets the dew point QA flag.
    /// </summary>
    [JsonPropertyName("dwpt_temp-qa")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? DewPointQa { get; set; }

    /// <summary>
    /// Gets or sets the relative humidity (%).
    /// </summary>
    [JsonPropertyName("rel_hum")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? RelHum { get; set; }

    /// <summary>
    /// Gets or sets the relative humidity QA flag.
    /// </summary>
    [JsonPropertyName("rel_hum-qa")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? RelHumQa { get; set; }

    /// <summary>
    /// Gets or sets the mean sea-level pressure (hPa).
    /// </summary>
    [JsonPropertyName("mslp")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? Mslp { get; set; }

    /// <summary>
    /// Gets or sets the mean sea-level pressure QA flag.
    /// </summary>
    [JsonPropertyName("mslp-qa")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? MslpQa { get; set; }

    /// <summary>
    /// Gets or sets the horizontal visibility (km).
    /// </summary>
    [JsonPropertyName("vis")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? Visibility { get; set; }

    /// <summary>
    /// Gets or sets the visibility QA flag.
    /// </summary>
    [JsonPropertyName("vis-qa")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? VisibilityQa { get; set; }

    /// <summary>
    /// Gets or sets the total cloud amount (%).
    /// </summary>
    [JsonPropertyName("tot_cld_amt")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? TotalCloudAmount { get; set; }

    /// <summary>
    /// Gets or sets the first cloud layer amount (MSC standard <c>total_cloud_amount</c> code table).
    /// </summary>
    [JsonPropertyName("cld_amt_code_1")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? CloudAmountCode1 { get; set; }

    /// <summary>
    /// Gets or sets the second cloud layer amount (MSC standard <c>total_cloud_amount</c> code table).
    /// </summary>
    [JsonPropertyName("cld_amt_code_2")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? CloudAmountCode2 { get; set; }

    /// <summary>
    /// Gets or sets the third cloud layer amount (MSC standard <c>total_cloud_amount</c> code table).
    /// </summary>
    [JsonPropertyName("cld_amt_code_3")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? CloudAmountCode3 { get; set; }

    /// <summary>
    /// Gets or sets the fourth cloud layer amount (MSC standard <c>total_cloud_amount</c> code table).
    /// </summary>
    [JsonPropertyName("cld_amt_code_4")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? CloudAmountCode4 { get; set; }

    /// <summary>
    /// Gets or sets the fifth cloud layer amount (MSC standard <c>total_cloud_amount</c> code table).
    /// </summary>
    [JsonPropertyName("cld_amt_code_5")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? CloudAmountCode5 { get; set; }

    /// <summary>
    /// Gets or sets the first present weather code (MSC standard <c>present_weather</c> code table).
    /// </summary>
    [JsonPropertyName("prsnt_wx_1")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? PresentWeather1 { get; set; }

    /// <summary>
    /// Gets or sets the second present weather code (MSC standard <c>present_weather</c> code table).
    /// </summary>
    [JsonPropertyName("prsnt_wx_2")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? PresentWeather2 { get; set; }

    /// <summary>
    /// Gets or sets the 10-minute average wind speed at 10 m (km/h).
    /// </summary>
    [JsonPropertyName("avg_wnd_spd_10m_pst10mts")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? WindSpeed10Min { get; set; }

    /// <summary>
    /// Gets or sets the 10-minute average wind direction at 10 m (degrees).
    /// </summary>
    [JsonPropertyName("avg_wnd_dir_10m_pst10mts")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? WindDirection10Min { get; set; }

    /// <summary>
    /// Gets or sets the 2-minute average wind speed at 10 m (km/h).
    /// </summary>
    [JsonPropertyName("avg_wnd_spd_10m_pst2mts")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? WindSpeed2Min { get; set; }

    /// <summary>
    /// Gets or sets the 2-minute average wind direction at 10 m (degrees).
    /// </summary>
    [JsonPropertyName("avg_wnd_dir_10m_pst2mts")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? WindDirection2Min { get; set; }

    /// <summary>
    /// Gets or sets the 1-minute average wind speed at 10 m (km/h).
    /// </summary>
    [JsonPropertyName("avg_wnd_spd_10m_pst1mt")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? WindSpeed1Min { get; set; }

    /// <summary>
    /// Gets or sets the QA flag for <see cref="WindSpeed1Min"/>.
    /// </summary>
    [JsonPropertyName("avg_wnd_spd_10m_pst1mt-qa")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? WindSpeed1MinQa { get; set; }

    /// <summary>
    /// Gets or sets the 1-minute average wind direction at 10 m (degrees).
    /// </summary>
    [JsonPropertyName("avg_wnd_dir_10m_pst1mt")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? WindDirection1Min { get; set; }

    /// <summary>
    /// Gets or sets the QA flag for <see cref="WindDirection1Min"/>.
    /// </summary>
    [JsonPropertyName("avg_wnd_dir_10m_pst1mt-qa")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? WindDirection1MinQa { get; set; }

    /// <summary>
    /// Gets or sets the maximum gust speed over the past 10 minutes (km/h).
    /// </summary>
    [JsonPropertyName("max_wnd_gst_spd_10m_pst10mts")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? WindGust10Min { get; set; }

    /// <summary>
    /// Gets or sets the maximum wind speed over the past 10 minutes (km/h).
    /// </summary>
    [JsonPropertyName("max_wnd_spd_10m_pst10mts")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? MaxWindSpeed10Min { get; set; }

    /// <summary>
    /// Gets or sets the precipitation amount over the past hour (mm).
    /// </summary>
    [JsonPropertyName("pcpn_amt_pst1hr")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? PrecipitationPastHour { get; set; }

    /// <summary>
    /// Gets or sets the rainfall amount over the past hour (mm).
    /// </summary>
    [JsonPropertyName("rnfl_amt_pst1hr")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? RainfallPastHour { get; set; }

    /// <summary>
    /// Gets or sets the precipitation amount over the past 3 hours (mm).
    /// </summary>
    [JsonPropertyName("pcpn_amt_pst3hrs")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? PrecipitationPast3Hours { get; set; }

    /// <summary>
    /// Gets or sets the precipitation amount over the past 6 hours (mm).
    /// </summary>
    [JsonPropertyName("pcpn_amt_pst6hrs")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? PrecipitationPast6Hours { get; set; }
}
