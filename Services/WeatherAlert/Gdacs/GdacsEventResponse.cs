using System.Text.Json;
using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.WeatherAlert.Gdacs
{
    /// <summary>
    /// Represents a single GDACS disaster/weather event.
    /// </summary>
    public class GdacsEventResponse
    {
        /// <summary>
        /// Gets or sets the event identifier (can be number, string, or object in API response).
        /// </summary>
        [JsonPropertyName("eventid")]
        public JsonElement? EventId { get; set; }

        /// <summary>
        /// Gets the event ID as a string, regardless of the source type.
        /// </summary>
        [JsonIgnore]
        public string? EventIdString => EventId?.ValueKind switch
        {
            JsonValueKind.String => EventId?.GetString(),
            JsonValueKind.Number => EventId?.GetInt64().ToString(),
            _ => null
        };

        /// <summary>
        /// Gets or sets the event name/title.
        /// </summary>
        [JsonPropertyName("eventname")]
        public string? EventName { get; set; }

        /// <summary>
        /// Gets or sets the event type (TC=Tropical Cyclone, EQ=Earthquake, FL=Flood, etc.).
        /// </summary>
        [JsonPropertyName("eventtype")]
        public string? EventType { get; set; }

        /// <summary>
        /// Gets or sets the alert level (Green, Orange, Red).
        /// </summary>
        [JsonPropertyName("alertlevel")]
        public string? AlertLevel { get; set; }

        /// <summary>
        /// Gets or sets the alert score.
        /// </summary>
        [JsonPropertyName("alertscore")]
        public double? AlertScore { get; set; }

        /// <summary>
        /// Gets or sets the severity description.
        /// </summary>
        [JsonPropertyName("severity")]
        public string? Severity { get; set; }

        /// <summary>
        /// Gets or sets the country/countries affected.
        /// </summary>
        [JsonPropertyName("country")]
        public string? Country { get; set; }

        /// <summary>
        /// Gets or sets the ISO3 country codes.
        /// </summary>
        [JsonPropertyName("iso3")]
        public string? Iso3 { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        [JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Gets or sets the event date/time (ISO 8601).
        /// </summary>
        [JsonPropertyName("fromdate")]
        public string? FromDate { get; set; }

        /// <summary>
        /// Gets or sets the to date/time (ISO 8601).
        /// </summary>
        [JsonPropertyName("todate")]
        public string? ToDate { get; set; }

        /// <summary>
        /// Gets or sets the latitude of the event epicenter.
        /// </summary>
        [JsonPropertyName("latitude")]
        public double? Latitude { get; set; }

        /// <summary>
        /// Gets or sets the longitude of the event epicenter.
        /// </summary>
        [JsonPropertyName("longitude")]
        public double? Longitude { get; set; }

        /// <summary>
        /// Gets or sets the affected population estimate.
        /// </summary>
        [JsonPropertyName("population")]
        public long? Population { get; set; }

        /// <summary>
        /// Gets or sets the vulnerability score.
        /// </summary>
        [JsonPropertyName("vulnerability")]
        public double? Vulnerability { get; set; }

        /// <summary>
        /// Gets or sets the episode ID (can be number, string, or object in API response).
        /// </summary>
        [JsonPropertyName("episodeid")]
        public JsonElement? EpisodeId { get; set; }

        /// <summary>
        /// Gets the episode ID as a string, regardless of the source type.
        /// </summary>
        [JsonIgnore]
        public string? EpisodeIdString => EpisodeId?.ValueKind switch
        {
            JsonValueKind.String => EpisodeId?.GetString(),
            JsonValueKind.Number => EpisodeId?.GetInt64().ToString(),
            _ => null
        };

        /// <summary>
        /// Gets or sets the event icon URL.
        /// </summary>
        [JsonPropertyName("icon")]
        public string? Icon { get; set; }

        /// <summary>
        /// Gets or sets the event URLs (geometry, report, details).
        /// </summary>
        [JsonPropertyName("url")]
        public GdacsEventUrls? Url { get; set; }
    }

    /// <summary>
    /// Represents the URL collection for a GDACS event.
    /// </summary>
    public class GdacsEventUrls
    {
        /// <summary>
        /// Gets or sets the geometry URL.
        /// </summary>
        [JsonPropertyName("geometry")]
        public string? Geometry { get; set; }

        /// <summary>
        /// Gets or sets the report URL.
        /// </summary>
        [JsonPropertyName("report")]
        public string? Report { get; set; }

        /// <summary>
        /// Gets or sets the details URL.
        /// </summary>
        [JsonPropertyName("details")]
        public string? Details { get; set; }
    }
}
