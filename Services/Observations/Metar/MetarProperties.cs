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
    [JsonPropertyName("rawOb")]
    public string? RawOb { get; set; }

    [JsonPropertyName("obsTime")]
    public long? ObsTime { get; set; }

    [JsonPropertyName("temp")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? Temp { get; set; }

    [JsonPropertyName("dewp")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? Dewp { get; set; }

    [JsonPropertyName("wdir")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? Wdir { get; set; }

    [JsonPropertyName("wspd")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? Wspd { get; set; }

    [JsonPropertyName("wgst")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? Wgst { get; set; }

    [JsonPropertyName("visib")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? Visib { get; set; }

    [JsonPropertyName("altim")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? Altim { get; set; }

    [JsonPropertyName("slp")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? Slp { get; set; }

    [JsonPropertyName("wx")]
    public string? Wx { get; set; }

    [JsonPropertyName("cloud")]
    public string? Cloud { get; set; }

    [JsonPropertyName("cover")]
    public string? Cover { get; set; }

    [JsonPropertyName("icaoId")]
    public string? IcaoId { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("elev")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? Elev { get; set; }

    [JsonPropertyName("lat")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? Lat { get; set; }

    [JsonPropertyName("lon")]
    [JsonConverter(typeof(NullableDoubleFromJsonConverter))]
    public double? Lon { get; set; }
}

