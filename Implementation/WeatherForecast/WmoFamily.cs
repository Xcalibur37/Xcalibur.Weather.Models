namespace Xcalibur.Weather.Models.Implementation.WeatherForecast;

/// <summary>
/// Broad condition families that <see cref="WmoCode"/> values are grouped into, so that weather sources
/// can be compared without being sensitive to severity differences.
/// </summary>
/// <remarks>
/// The sky-cover families (<see cref="Clear"/>, <see cref="PartlyCloudy"/>, <see cref="Overcast"/>) are ordered by
/// cloudiness and their values double as a cloud rank. Keep that ordering when adding members.
/// </remarks>
public enum WmoFamily
{
    /// <summary>
    /// The code does not belong to any family.
    /// </summary>
    Unknown = -1,

    /// <summary>
    /// Clear sky.
    /// </summary>
    Clear = 0,

    /// <summary>
    /// Mainly clear or partly cloudy.
    /// </summary>
    PartlyCloudy = 1,

    /// <summary>
    /// Overcast.
    /// </summary>
    Overcast = 2,

    /// <summary>
    /// Fog.
    /// </summary>
    Fog = 3,

    /// <summary>
    /// Drizzle, including freezing drizzle.
    /// </summary>
    Drizzle = 4,

    /// <summary>
    /// Rain, including freezing rain and rain showers.
    /// </summary>
    Rain = 5,

    /// <summary>
    /// Snow, including snow showers.
    /// </summary>
    Snow = 6,

    /// <summary>
    /// Thunderstorm.
    /// </summary>
    Thunderstorm = 7,

    /// <summary>
    /// Duststorm or sandstorm (codes 30 - 35). Not a precipitation family.
    /// </summary>
    Dust = 8
}
