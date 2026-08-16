using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.WeatherAlert.Meteoalarm
{
    /// <summary>
    /// Represents a single CAP info block within a Meteoalarm alert.
    /// Contains the human-readable details for one language/audience segment.
    /// </summary>
    public class MeteoalarmCapInfoResponse
    {
        /// <summary>
        /// Gets or sets the language code (e.g., "en-GB").
        /// </summary>
        [JsonPropertyName("language")]
        public string? Language { get; set; }

        /// <summary>
        /// Gets or sets the category (e.g., "Met").
        /// </summary>
        [JsonPropertyName("category")]
        public string? Category { get; set; }

        /// <summary>
        /// Gets or sets the event type (e.g., "Wind").
        /// </summary>
        [JsonPropertyName("event")]
        public string? Event { get; set; }

        /// <summary>
        /// Gets or sets the urgency (e.g., "Immediate").
        /// </summary>
        [JsonPropertyName("urgency")]
        public string? Urgency { get; set; }

        /// <summary>
        /// Gets or sets the severity (e.g., "Moderate").
        /// </summary>
        [JsonPropertyName("severity")]
        public string? Severity { get; set; }

        /// <summary>
        /// Gets or sets the certainty (e.g., "Likely").
        /// </summary>
        [JsonPropertyName("certainty")]
        public string? Certainty { get; set; }

        /// <summary>
        /// Gets or sets the effective start time (ISO 8601).
        /// </summary>
        [JsonPropertyName("effective")]
        public string? Effective { get; set; }

        /// <summary>
        /// Gets or sets the onset time (ISO 8601).
        /// </summary>
        [JsonPropertyName("onset")]
        public string? Onset { get; set; }

        /// <summary>
        /// Gets or sets the expiration time (ISO 8601).
        /// </summary>
        [JsonPropertyName("expires")]
        public string? Expires { get; set; }

        /// <summary>
        /// Gets or sets the sender name / issuing agency.
        /// </summary>
        [JsonPropertyName("senderName")]
        public string? SenderName { get; set; }

        /// <summary>
        /// Gets or sets the short headline.
        /// </summary>
        [JsonPropertyName("headline")]
        public string? Headline { get; set; }

        /// <summary>
        /// Gets or sets the full description.
        /// </summary>
        [JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Gets or sets the recommended instruction text.
        /// </summary>
        [JsonPropertyName("instruction")]
        public string? Instruction { get; set; }

        /// <summary>
        /// Gets or sets the affected areas.
        /// </summary>
        [JsonPropertyName("area")]
        public List<MeteoalarmCapAreaResponse>? Area { get; set; }
    }
}
