using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.WeatherAlert.EnvironmentCanada
{
    /// <summary>
    /// Represents the properties of an Environment Canada GeoMet Current-Alerts feature.
    /// </summary>
    public class EnvironmentCanadaAlertPropertiesResponse
    {
        /// <summary>
        /// Gets or sets the internal alert code.
        /// </summary>
        [JsonPropertyName("alert_code")]
        public string? AlertCode { get; set; }

        /// <summary>
        /// Gets or sets the English alert name (e.g., "RAINFALL WARNING").
        /// </summary>
        [JsonPropertyName("alert_name_en")]
        public string? AlertNameEn { get; set; }

        /// <summary>
        /// Gets or sets the French alert name.
        /// </summary>
        [JsonPropertyName("alert_name_fr")]
        public string? AlertNameFr { get; set; }

        /// <summary>
        /// Gets or sets the English alert text / description.
        /// </summary>
        [JsonPropertyName("alert_text_en")]
        public string? AlertTextEn { get; set; }

        /// <summary>
        /// Gets or sets the French alert text.
        /// </summary>
        [JsonPropertyName("alert_text_fr")]
        public string? AlertTextFr { get; set; }

        /// <summary>
        /// Gets or sets the issuing office name.
        /// </summary>
        [JsonPropertyName("issuing_office")]
        public string? IssuingOffice { get; set; }

        /// <summary>
        /// Gets or sets the issue time (ISO 8601).
        /// </summary>
        [JsonPropertyName("issue_time")]
        public string? IssueTime { get; set; }

        /// <summary>
        /// Gets or sets the expiry time (ISO 8601).
        /// </summary>
        [JsonPropertyName("expiry_time")]
        public string? ExpiryTime { get; set; }

        /// <summary>
        /// Gets or sets the geographic zone identifier.
        /// </summary>
        [JsonPropertyName("zone_code")]
        public string? ZoneCode { get; set; }

        /// <summary>
        /// Gets or sets the province or territory code (e.g., "ON", "BC").
        /// </summary>
        [JsonPropertyName("province_code")]
        public string? ProvinceCode { get; set; }

        /// <summary>
        /// Gets or sets the English zone name.
        /// </summary>
        [JsonPropertyName("zone_name_en")]
        public string? ZoneNameEn { get; set; }

        /// <summary>
        /// Gets or sets the French zone name.
        /// </summary>
        [JsonPropertyName("zone_name_fr")]
        public string? ZoneNameFr { get; set; }
    }
}
