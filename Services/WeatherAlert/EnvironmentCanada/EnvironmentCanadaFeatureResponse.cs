using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.WeatherAlert.EnvironmentCanada
{
    /// <summary>
    /// Represents a single GeoJSON feature from the Environment Canada Current-Alerts layer.
    /// </summary>
    public class EnvironmentCanadaFeatureResponse
    {
        /// <summary>
        /// Gets or sets the feature type (typically "Feature").
        /// </summary>
        [JsonPropertyName("type")]
        public string? Type { get; set; }

        /// <summary>
        /// Gets or sets the feature identifier.
        /// </summary>
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// Gets or sets the alert properties.
        /// </summary>
        [JsonPropertyName("properties")]
        public EnvironmentCanadaAlertPropertiesResponse? Properties { get; set; }
    }
}
