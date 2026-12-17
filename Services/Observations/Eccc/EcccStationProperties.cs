using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.Observations.Eccc;

/// <summary>
/// Station properties
/// </summary>
public class EcccStationProperties
{
    /// <summary>
    /// Gets or sets the identifier.
    /// </summary>
    /// <value>
    /// The identifier.
    /// </value>
    [JsonPropertyName("identifier")]
    public string? Identifier { get; set; }

    /// <summary>
    /// Gets or sets the name of the station.
    /// </summary>
    /// <value>
    /// The name of the station.
    /// </value>
    [JsonPropertyName("station_name")]
    public string? StationName { get; set; }

    /// <summary>
    /// Gets or sets the elevation m.
    /// </summary>
    /// <value>
    /// The elevation m.
    /// </value>
    [JsonPropertyName("elevation_m")]
    public double? ElevationM { get; set; }

    /// <summary>
    /// Gets or sets the latitude.
    /// </summary>
    /// <value>
    /// The latitude.
    /// </value>
    [JsonPropertyName("latitude")]
    public double? Latitude { get; set; }

    /// <summary>
    /// Gets or sets the longitude.
    /// </summary>
    /// <value>
    /// The longitude.
    /// </value>
    [JsonPropertyName("longitude")]
    public double? Longitude { get; set; }

    /// <summary>
    /// Gets or sets the province.
    /// </summary>
    /// <value>
    /// The province.
    /// </value>
    [JsonPropertyName("province")]
    public string? Province { get; set; }

    /// <summary>
    /// Gets or sets the climate identifier.
    /// </summary>
    /// <value>
    /// The climate identifier.
    /// </value>
    [JsonPropertyName("climate_identifier")]
    public string? ClimateIdentifier { get; set; }
}
