using System.Text.Json.Serialization;
using Xcalibur.Weather.Models.Services.OpenMeteo.Base;

namespace Xcalibur.Weather.Models.Services.OpenMeteo.CurrentAirQuality
{
    /// <summary>
    /// Air Quality Response.
    /// </summary>
    public class CurrentAirQualityResponse : BaseResponse
    {
        /// <summary>
        /// Gets or sets the current.
        /// </summary>
        /// <value>
        /// The current.
        /// </value>
        [JsonPropertyName("current")]
        public CurrentAirQualityModel? Current { get; set; }
    }
}
