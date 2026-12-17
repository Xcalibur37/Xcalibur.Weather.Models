using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.Observations.Metar;

/// <summary>
/// Flat METAR observation object as returned by the NOAA Aviation Weather Center API v2.
/// The API returns a JSON array of these objects.
/// Several fields may arrive as a string (e.g. wdir="VRB") or JSON null;
/// <see cref="NullableDoubleFromJsonConverter"/> handles all such numeric fields.
/// </summary>
public class MetarProperties
{
    /// <summary>
    /// Gets or sets the raw ob.
    /// </summary>
    /// <value>
    /// The raw ob.
    /// </value>
    [JsonPropertyName("rawOb")]
    public string? RawOb { get; set; }

    /// <summary>
    /// Gets or sets the obs time.
    /// </summary>
    /// <value>
    /// The obs time.
    /// </value>
    [JsonPropertyName("obsTime")]
    public long? ObsTime { get; set; }

    /// <summary>
    /// Gets or sets the temporary.
    /// </summary>
    /// <value>
    /// The temporary.
    /// </value>
    [JsonPropertyName("temp")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? Temp { get; set; }

    /// <summary>
    /// Gets or sets the dewp.
    /// </summary>
    /// <value>
    /// The dewp.
    /// </value>
    [JsonPropertyName("dewp")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? Dewp { get; set; }

    /// <summary>
    /// Gets or sets the wdir.
    /// </summary>
    /// <value>
    /// The wdir.
    /// </value>
    [JsonPropertyName("wdir")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? Wdir { get; set; }

    /// <summary>
    /// Gets or sets the WSPD.
    /// </summary>
    /// <value>
    /// The WSPD.
    /// </value>
    [JsonPropertyName("wspd")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? Wspd { get; set; }

    /// <summary>
    /// Gets or sets the WGST.
    /// </summary>
    /// <value>
    /// The WGST.
    /// </value>
    [JsonPropertyName("wgst")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? Wgst { get; set; }

    /// <summary>
    /// Gets or sets the visib.
    /// </summary>
    /// <value>
    /// The visib.
    /// </value>
    [JsonPropertyName("visib")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? Visib { get; set; }

    /// <summary>
    /// Gets or sets the altim.
    /// </summary>
    /// <value>
    /// The altim.
    /// </value>
    [JsonPropertyName("altim")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? Altim { get; set; }

    /// <summary>
    /// Gets or sets the SLP.
    /// </summary>
    /// <value>
    /// The SLP.
    /// </value>
    [JsonPropertyName("slp")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? Slp { get; set; }

    /// <summary>
    /// Gets or sets the wx.
    /// </summary>
    /// <value>
    /// The wx.
    /// </value>
    [JsonPropertyName("wx")]
    public string? Wx { get; set; }

    /// <summary>
    /// Gets or sets the METAR present-weather groups (for example <c>-RA BR</c>).
    /// This is the field returned by the <c>format=json</c> endpoint; <see cref="Wx"/> is used by other formats.
    /// </summary>
    [JsonPropertyName("wxString")]
    public string? WxString { get; set; }

    /// <summary>
    /// Gets or sets the cloud.
    /// </summary>
    /// <value>
    /// The cloud.
    /// </value>
    [JsonPropertyName("cloud")]
    public string? Cloud { get; set; }

    /// <summary>
    /// Gets or sets the cover.
    /// </summary>
    /// <value>
    /// The cover.
    /// </value>
    [JsonPropertyName("cover")]
    public string? Cover { get; set; }

    /// <summary>
    /// Gets or sets the icao identifier.
    /// </summary>
    /// <value>
    /// The icao identifier.
    /// </value>
    [JsonPropertyName("icaoId")]
    public string? IcaoId { get; set; }

    /// <summary>
    /// Gets or sets the name.
    /// </summary>
    /// <value>
    /// The name.
    /// </value>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// Gets or sets the elev.
    /// </summary>
    /// <value>
    /// The elev.
    /// </value>
    [JsonPropertyName("elev")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? Elev { get; set; }

    /// <summary>
    /// Gets or sets the lat.
    /// </summary>
    /// <value>
    /// The lat.
    /// </value>
    [JsonPropertyName("lat")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? Lat { get; set; }

    /// <summary>
    /// Gets or sets the lon.
    /// </summary>
    /// <value>
    /// The lon.
    /// </value>
    [JsonPropertyName("lon")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? Lon { get; set; }
}

