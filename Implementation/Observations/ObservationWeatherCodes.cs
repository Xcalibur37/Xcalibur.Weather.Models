using Xcalibur.Weather.Models.Implementation.WeatherForecast;

namespace Xcalibur.Weather.Models.Implementation.Observations;

/// <summary>
/// Converts observed weather into WMO 4677 weather codes.
/// Only the subset of codes produced by the forecast models (Open-Meteo) is returned, so observed
/// and forecast codes can be compared, resolved and displayed consistently.
/// </summary>
public static partial class ObservationWeatherCodes
{
    #region Constants

    /// <summary>
    /// Cloud cover thresholds (percent) separating clear, mainly clear, partly cloudy and overcast.
    /// These match the thresholds Open-Meteo uses when deriving forecast weather codes.
    /// </summary>
    private const double MainlyClearThresholdPercent = 20.0;
    private const double PartlyCloudyThresholdPercent = 50.0;
    private const double OvercastThresholdPercent = 80.0;

    /// <summary>
    /// Cloud amount (percent) for METAR sky-cover abbreviations, using the midpoint of each okta range
    /// (FEW 1-2, SCT 3-4, BKN 5-7, OVC 8 oktas).
    /// </summary>
    private const double FewPercent = 18.75;
    private const double ScatteredPercent = 43.75;
    private const double BrokenPercent = 75.0;
    private const double OvercastPercent = 100.0;

    private static readonly char[] Separators = [' ', '\t', ',', ';'];

    #endregion

    #region Public Methods

    /// <summary>
    /// Determines whether the code describes sky state only (clear, mainly clear, partly cloudy or overcast).
    /// </summary>
    /// <param name="weatherCode">The weather code.</param>
    /// <returns><c>true</c> for codes 0-3; otherwise <c>false</c>.</returns>
    public static bool IsSkyCode(int? weatherCode) =>
        weatherCode is >= (int)WmoCode.ClearSky and <= (int)WmoCode.Overcast;

    /// <summary>
    /// Converts a total cloud cover percentage to a sky-state code (0-3).
    /// </summary>
    /// <param name="cloudCoverPercent">The total cloud cover percentage (0-100).</param>
    /// <returns>The sky-state code, or <c>null</c> when the cloud cover is unknown.</returns>
    public static int? FromCloudCoverPercent(double? cloudCoverPercent)
    {
        if (cloudCoverPercent is not { } percent || !double.IsFinite(percent)) return null;

        return percent switch
        {
            < MainlyClearThresholdPercent => (int)WmoCode.ClearSky,
            < PartlyCloudyThresholdPercent => (int)WmoCode.MainlyClear,
            < OvercastThresholdPercent => (int)WmoCode.PartlyCloudy,
            _ => (int)WmoCode.Overcast
        };
    }

    /// <summary>
    /// Converts a METAR sky-cover abbreviation (CLR, SKC, FEW, SCT, BKN, OVC, VV...) to a cloud cover percentage.
    /// </summary>
    /// <param name="amount">The sky-cover abbreviation.</param>
    /// <returns>The cloud cover percentage, or <c>null</c> when the abbreviation is not recognized.</returns>
    public static double? CloudCoverPercentFromAmount(string? amount)
    {
        if (string.IsNullOrWhiteSpace(amount)) return null;

        return amount.Trim().ToUpperInvariant() switch
        {
            "SKC" or "CLR" or "NCD" or "NSC" or "CAVOK" => 0.0,
            "FEW" => FewPercent,
            "SCT" => ScatteredPercent,
            "BKN" => BrokenPercent,
            "OVC" or "OVX" or "VV" => OvercastPercent,
            _ => null
        };
    }

    /// <summary>
    /// Decodes METAR present-weather groups (for example <c>-RA BR</c>, <c>+TSRAGR</c> or <c>FZFG</c>)
    /// into the most significant WMO code.
    /// </summary>
    /// <param name="presentWeather">The METAR present-weather groups.</param>
    /// <returns>
    /// The most significant code, or <c>null</c> when no significant weather is reported
    /// (mist, haze, smoke, blowing snow and similar phenomena have no matching code and are ignored).
    /// </returns>
    public static int? FromMetarWeather(string? presentWeather)
    {
        if (string.IsNullOrWhiteSpace(presentWeather)) return null;

        int? best = null;
        foreach (var group in presentWeather.ToUpperInvariant().Split(Separators, StringSplitOptions.RemoveEmptyEntries))
        {
            if (DecodeMetarGroup(group) is not { } code) continue;
            if (best is null || IsMoreSignificant(code, best.Value)) best = code;
        }

        return best;
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Decodes a single METAR present-weather group.
    /// </summary>
    private static int? DecodeMetarGroup(string group)
    {
        // Recent weather (RE..) describes the past hour, not current conditions
        if (group.StartsWith("RE", StringComparison.Ordinal)) return null;

        var intensity = 0;
        if (group.StartsWith('+')) { intensity = 1; group = group[1..]; }
        else if (group.StartsWith('-')) { intensity = -1; group = group[1..]; }

        var vicinity = group.StartsWith("VC", StringComparison.Ordinal);
        if (vicinity) group = group[2..];

        if (!TryParseMetarGroup(group, out var g)) return null;

        if (g.Thunderstorm)
        {
            if (g.Hail) return intensity > 0 ? (int)WmoCode.ThunderstormWithHeavyHail : (int)WmoCode.ThunderstormWithSlightHail;
            return g.SmallHail ? (int)WmoCode.ThunderstormWithSlightHail : (int)WmoCode.Thunderstorm;
        }

        // Only thunderstorms are significant in the vicinity; showers or fog nearby do not describe the station
        if (vicinity) return null;

        // Blowing or drifting snow, sand or dust is raised by the wind, not falling precipitation
        if (g.Blowing) return null;

        if (g.Freezing)
        {
            if (g.Rain) return intensity < 0 ? (int)WmoCode.SlightFreezingRain : (int)WmoCode.ModerateOrHeavyFreezingRain;
            if (g.Drizzle) return intensity < 0 ? (int)WmoCode.SlightFreezingDrizzle : (int)WmoCode.ModerateOrHeavyFreezingDrizzle;
            return g.Fog ? (int)WmoCode.DepositingRimeFogSkyVisible : null;
        }

        // Ice pellets are reported with the freezing precipitation they usually accompany
        if (g.IcePellets) return intensity < 0 ? (int)WmoCode.SlightFreezingRain : (int)WmoCode.ModerateOrHeavyFreezingRain;

        if (g.Showers)
        {
            if (g.Snow || g.SmallHail) return intensity < 0 ? (int)WmoCode.SlightSnowShowers : (int)WmoCode.ModerateOrHeavySnowShowers;
            if (g.Hail) return intensity > 0 ? (int)WmoCode.ViolentRainShowers : (int)WmoCode.ModerateOrHeavyRainShowers;
            return g.Rain ? ByIntensity(intensity, WmoCode.SlightRainShowers, WmoCode.ModerateOrHeavyRainShowers, WmoCode.ViolentRainShowers) : null;
        }

        if (g.Snow) return ByIntensity(intensity, WmoCode.ContinuousSlightSnow, WmoCode.ContinuousModerateSnow, WmoCode.ContinuousHeavySnow);
        if (g.SnowGrains || g.SmallHail) return (int)WmoCode.SnowGrains;
        if (g.Hail) return intensity > 0 ? (int)WmoCode.ViolentRainShowers : (int)WmoCode.ModerateOrHeavyRainShowers;
        if (g.Rain) return ByIntensity(intensity, WmoCode.ContinuousSlightRain, WmoCode.ContinuousModerateRain, WmoCode.ContinuousHeavyRain);
        if (g.Drizzle) return ByIntensity(intensity, WmoCode.ContinuousSlightDrizzle, WmoCode.ContinuousModerateDrizzle, WmoCode.ContinuousHeavyDrizzle);

        // Unknown precipitation from automated stations is most often light rain
        if (g.Unknown) return (int)WmoCode.ContinuousSlightRain;

        // Shallow, patchy or partial fog does not cover the station
        if (g.Fog) return g.Partial ? null : (int)WmoCode.FogSteadySkyInvisible;

        if (g.Duststorm) return intensity > 0 ? (int)WmoCode.SevereDuststormSteady : (int)WmoCode.SlightOrModerateDuststormSteady;

        return null;
    }

    /// <summary>
    /// Splits a group into two-letter METAR codes; fails if any code is not recognized.
    /// </summary>
    private static bool TryParseMetarGroup(string group, out MetarGroup result)
    {
        result = default;
        if (group.Length == 0 || group.Length % 2 != 0) return false;

        for (var i = 0; i < group.Length; i += 2)
        {
            switch (group.AsSpan(i, 2))
            {
                case "TS": result.Thunderstorm = true; break;
                case "SH": result.Showers = true; break;
                case "FZ": result.Freezing = true; break;
                case "BL" or "DR": result.Blowing = true; break;
                case "MI" or "BC" or "PR": result.Partial = true; break;
                case "RA": result.Rain = true; break;
                case "DZ": result.Drizzle = true; break;
                case "SN": result.Snow = true; break;
                case "SG": result.SnowGrains = true; break;
                case "PL": result.IcePellets = true; break;
                case "GR": result.Hail = true; break;
                case "GS": result.SmallHail = true; break;
                case "UP": result.Unknown = true; break;
                case "FG": result.Fog = true; break;
                case "SS" or "DS": result.Duststorm = true; break;
                case "IC" or "BR" or "FU" or "VA" or "DU" or "SA" or "HZ" or "PY" or "PO" or "SQ" or "FC": break;
                default: return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Selects a code by METAR intensity (-1 light, 0 moderate, 1 heavy).
    /// </summary>
    private static int ByIntensity(int intensity, WmoCode light, WmoCode moderate, WmoCode heavy) =>
        (int)(intensity < 0 ? light : intensity > 0 ? heavy : moderate);

    /// <summary>
    /// Determines whether the candidate code is more significant than the current one.
    /// Higher categories win; within a category the higher (more intense) code wins.
    /// </summary>
    private static bool IsMoreSignificant(int candidate, int current)
    {
        var candidateRank = GetSignificanceRank(candidate);
        var currentRank = GetSignificanceRank(current);
        return candidateRank > currentRank || (candidateRank == currentRank && candidate > current);
    }

    /// <summary>
    /// Ranks weather categories by significance (thunderstorm, freezing, snow, rain, drizzle, duststorm, fog).
    /// </summary>
    private static int GetSignificanceRank(int code) => code switch
    {
        >= (int)WmoCode.Thunderstorm => 7,
        (int)WmoCode.SlightFreezingDrizzle or (int)WmoCode.ModerateOrHeavyFreezingDrizzle or
            (int)WmoCode.SlightFreezingRain or (int)WmoCode.ModerateOrHeavyFreezingRain => 6,
        >= (int)WmoCode.ContinuousSlightSnow and <= (int)WmoCode.SnowGrains or
            (int)WmoCode.SlightSnowShowers or (int)WmoCode.ModerateOrHeavySnowShowers => 5,
        >= (int)WmoCode.ContinuousSlightRain and <= (int)WmoCode.ContinuousHeavyRain or
            >= (int)WmoCode.SlightRainShowers and <= (int)WmoCode.ViolentRainShowers => 4,
        >= (int)WmoCode.ContinuousSlightDrizzle and <= (int)WmoCode.ContinuousHeavyDrizzle => 3,
        (int)WmoCode.SlightOrModerateDuststormSteady or (int)WmoCode.SevereDuststormSteady => 2,
        (int)WmoCode.FogSteadySkyInvisible or (int)WmoCode.DepositingRimeFogSkyVisible => 1,
        _ => 0
    };

    #endregion

    #region Nested Types

    /// <summary>
    /// The descriptors and phenomena found in one METAR present-weather group.
    /// </summary>
    private struct MetarGroup
    {
        public bool Thunderstorm;
        public bool Showers;
        public bool Freezing;
        public bool Blowing;
        public bool Partial;
        public bool Rain;
        public bool Drizzle;
        public bool Snow;
        public bool SnowGrains;
        public bool IcePellets;
        public bool Hail;
        public bool SmallHail;
        public bool Unknown;
        public bool Fog;
        public bool Duststorm;
    }

    #endregion
}
