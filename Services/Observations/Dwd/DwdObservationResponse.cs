using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.Observations.Dwd;

/// <summary>
/// Response from DWD (Deutscher Wetterdienst) observation endpoint
/// Contains observations from all German weather stations
/// </summary>
public class DwdObservationResponse
{
    /// <summary>
    /// Dictionary of station observations, keyed by station ID
    /// </summary>
    [JsonExtensionData]
    public Dictionary<string, DwdStationObservation>? Stations { get; set; }
}
