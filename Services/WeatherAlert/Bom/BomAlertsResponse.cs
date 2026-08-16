using System.Text.Json.Serialization;
using Xcalibur.Weather.Models.Services.WeatherAlert.Base;

namespace Xcalibur.Weather.Models.Services.WeatherAlert.Bom
{
    /// <summary>
    /// Represents the root response from the Australian Bureau of Meteorology warnings API.
    /// Endpoint: https://api.weather.bom.gov.au/v1/warnings
    /// </summary>
    public class BomAlertsResponse : BaseAlertsResponse
    {
        /// <summary>
        /// Gets or sets the list of warnings.
        /// </summary>
        [JsonPropertyName("data")]
        public List<BomWarningResponse> Data { get; set; } = [];
    }
}
