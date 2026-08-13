using System.Text.Json;
using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.WeatherAlert.Gdacs;

/// <summary>
/// Represents the geometry of a GDACS event.
/// </summary>
public class GdacsGeometryResponse
{
    /// <summary>
    /// Gets or sets the geometry type (Point, LineString, Polygon, etc.).
    /// </summary>
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    /// <summary>
    /// Gets or sets the raw GeoJSON coordinates.
    /// Structure varies by geometry type:
    /// - Point: [lon, lat]
    /// - LineString: [[lon, lat], [lon, lat], ...]
    /// - Polygon: [[[lon, lat], [lon, lat], ...]]
    /// </summary>
    [JsonPropertyName("coordinates")]
    public JsonElement? Coordinates { get; set; }

    /// <summary>
    /// Gets the first coordinate pair as [longitude, latitude] regardless of geometry type.
    /// </summary>
    [JsonIgnore]
    public (double? Longitude, double? Latitude) FirstCoordinate
    {
        get
        {
            if (Coordinates == null || Coordinates.Value.ValueKind != JsonValueKind.Array)
                return (null, null);

            try
            {
                var array = Coordinates.Value;

                // Point: [lon, lat]
                if (array.GetArrayLength() >= 2 && array[0].ValueKind == JsonValueKind.Number)
                {
                    return (array[0].GetDouble(), array[1].GetDouble());
                }

                // LineString/MultiPoint: [[lon, lat], ...]
                if (array.GetArrayLength() > 0 && array[0].ValueKind == JsonValueKind.Array)
                {
                    var firstPoint = array[0];
                    if (firstPoint.GetArrayLength() >= 2 && firstPoint[0].ValueKind == JsonValueKind.Number)
                    {
                        return (firstPoint[0].GetDouble(), firstPoint[1].GetDouble());
                    }

                    // Polygon: [[[lon, lat], ...]]
                    if (firstPoint.GetArrayLength() > 0 && firstPoint[0].ValueKind == JsonValueKind.Array)
                    {
                        var ring = firstPoint[0];
                        if (ring.GetArrayLength() >= 2 && ring[0].ValueKind == JsonValueKind.Number)
                        {
                            return (ring[0].GetDouble(), ring[1].GetDouble());
                        }
                    }
                }
            }
            catch
            {
                // If parsing fails, return null coordinates
            }

            return (null, null);
        }
    }
}
