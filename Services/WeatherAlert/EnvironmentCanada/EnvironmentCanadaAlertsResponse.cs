using System.Text.Json.Serialization;
using Xcalibur.Weather.Models.Services.WeatherAlert.Base;

namespace Xcalibur.Weather.Models.Services.WeatherAlert.EnvironmentCanada
{
    /// <summary>
    /// Represents the GeoJSON FeatureCollection response from the Environment Canada
    /// GeoMet Current-Alerts layer.
    /// Endpoint: https://geo.weather.gc.ca/geomet?service=WFS&amp;version=2.0.0&amp;request=GetFeature&amp;typeNames=Current-Alerts&amp;outputFormat=application/json
    /// </summary>
    public class EnvironmentCanadaAlertsResponse : BaseAlertsResponse
    {
        /// <summary>
        /// Gets or sets the GeoJSON collection type (typically "FeatureCollection").
        /// </summary>
        [JsonPropertyName("type")]
        public string? Type { get; set; }

        /// <summary>
        /// Gets or sets the total number of matched features.
        /// </summary>
        [JsonPropertyName("numberMatched")]
        public int? NumberMatched { get; set; }

        /// <summary>
        /// Gets or sets the number of features returned in this response.
        /// </summary>
        [JsonPropertyName("numberReturned")]
        public int? NumberReturned { get; set; }

        /// <summary>
        /// Gets or sets the list of alert features.
        /// </summary>
        [JsonPropertyName("features")]
        public List<EnvironmentCanadaFeatureResponse> Features { get; set; } = [];
    }
}
