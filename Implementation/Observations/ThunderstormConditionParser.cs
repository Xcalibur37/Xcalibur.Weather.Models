namespace Xcalibur.Weather.Models.Implementation.Observations;

/// <summary>
/// Detects thunderstorm and lightning activity in observation condition text.
/// Understands METAR present-weather groups (e.g. <c>+TSRA</c>, <c>VCTS</c>) and plain
/// English descriptions (e.g. "Thunderstorms and Rain") using whole tokens, so words that
/// merely contain the letters "TS" (such as "GUSTS") are not treated as thunderstorms.
/// </summary>
public static class ThunderstormConditionParser
{
    private static readonly char[] Separators = [' ', '\t', ',', ';', '/', '(', ')', '.', '|'];

    /// <summary>
    /// Two-letter METAR present-weather descriptors and phenomena.
    /// </summary>
    private static readonly HashSet<string> MetarGroups =
    [
        "MI", "PR", "BC", "DR", "BL", "SH", "TS", "FZ",
        "DZ", "RA", "SN", "SG", "IC", "PL", "GR", "GS", "UP",
        "BR", "FG", "FU", "VA", "DU", "SA", "HZ", "PY",
        "PO", "SQ", "FC", "SS", "DS"
    ];

    /// <summary>
    /// Parses the condition text into a <see cref="ThunderStormCondition"/>.
    /// </summary>
    /// <param name="conditions">The condition text (METAR groups or English description).</param>
    /// <returns>The detected condition, or <see cref="ThunderStormCondition.None"/>.</returns>
    public static ThunderStormCondition Parse(string? conditions)
    {
        if (string.IsNullOrWhiteSpace(conditions)) return ThunderStormCondition.None;

        var tokens = conditions.ToUpperInvariant().Split(Separators, StringSplitOptions.RemoveEmptyEntries);
        if (tokens.Length == 0) return ThunderStormCondition.None;

        var result = ParseMetarTokens(tokens);
        if (result != ThunderStormCondition.None) return result;

        result = ParseEnglishText(tokens);
        return result != ThunderStormCondition.None ? result : ParseLightning(tokens);
    }

    /// <summary>
    /// Parses METAR present-weather tokens such as <c>TS</c>, <c>-TSRA</c>, <c>+TSGR</c> or <c>VCTS</c>.
    /// </summary>
    private static ThunderStormCondition ParseMetarTokens(string[] tokens)
    {
        foreach (var raw in tokens)
        {
            var token = raw;
            var heavy = false;
            var light = false;
            var vicinity = false;

            // Recent weather (RE..) describes the past hour, not current conditions
            if (token.StartsWith("RE", StringComparison.Ordinal)) continue;

            if (token.StartsWith('+')) { heavy = true; token = token[1..]; }
            else if (token.StartsWith('-')) { light = true; token = token[1..]; }

            if (token.StartsWith("VC", StringComparison.Ordinal)) { vicinity = true; token = token[2..]; }

            if (!TryGetMetarGroups(token, out var groups) || !groups.Contains("TS")) continue;

            if (groups.Contains("GR") || groups.Contains("GS")) return ThunderStormCondition.ThunderstormWithHail;
            if (groups.Contains("RA")) return ThunderStormCondition.ThunderstormWithRain;
            if (groups.Contains("SN")) return ThunderStormCondition.ThunderstormWithSnow;
            if (groups.Contains("DZ")) return ThunderStormCondition.ThunderstormWithDrizzle;
            if (heavy) return ThunderStormCondition.HeavyThunderstorm;
            if (light) return ThunderStormCondition.LightThunderstorm;
            return vicinity ? ThunderStormCondition.ThunderstormInVicinity : ThunderStormCondition.Thunderstorm;
        }

        return ThunderStormCondition.None;
    }

    /// <summary>
    /// Splits a token into two-letter METAR groups; fails if any group is not a METAR code.
    /// </summary>
    private static bool TryGetMetarGroups(string token, out List<string> groups)
    {
        groups = [];
        if (token.Length == 0 || token.Length % 2 != 0) return false;

        for (var i = 0; i < token.Length; i += 2)
        {
            var group = token.Substring(i, 2);
            if (!MetarGroups.Contains(group)) return false;
            groups.Add(group);
        }

        return true;
    }

    /// <summary>
    /// Parses English descriptions such as "Thunderstorm", "Light Rain and Thunderstorms" or
    /// "Thunderstorm in Vicinity".
    /// </summary>
    private static ThunderStormCondition ParseEnglishText(string[] tokens)
    {
        var hasThunder = false;
        foreach (var token in tokens)
        {
            if (!token.StartsWith("THUNDER", StringComparison.Ordinal)) continue;
            hasThunder = true;
            break;
        }

        if (!hasThunder) return ThunderStormCondition.None;

        if (ContainsWord(tokens, "HAIL")) return ThunderStormCondition.ThunderstormWithHail;
        if (ContainsWord(tokens, "RAIN") || ContainsWord(tokens, "SHOWER")) return ThunderStormCondition.ThunderstormWithRain;
        if (ContainsWord(tokens, "SNOW")) return ThunderStormCondition.ThunderstormWithSnow;
        if (ContainsWord(tokens, "DRIZZLE")) return ThunderStormCondition.ThunderstormWithDrizzle;
        if (ContainsWord(tokens, "VICINITY")) return ThunderStormCondition.ThunderstormInVicinity;

        // Intensity words must match whole tokens ("LIGHT" must not match "LIGHTNING")
        if (Array.IndexOf(tokens, "HEAVY") >= 0 || Array.IndexOf(tokens, "SEVERE") >= 0) return ThunderStormCondition.HeavyThunderstorm;
        return Array.IndexOf(tokens, "LIGHT") >= 0 ? ThunderStormCondition.LightThunderstorm : ThunderStormCondition.Thunderstorm;
    }

    /// <summary>
    /// Parses lightning remarks such as <c>FRQ LTG</c>, <c>OCNL LTGICCG</c> or "Lightning".
    /// </summary>
    private static ThunderStormCondition ParseLightning(string[] tokens)
    {
        var hasLightning = false;
        foreach (var token in tokens)
        {
            if (!token.StartsWith("LTG", StringComparison.Ordinal) && token != "LTNG" &&
                !token.StartsWith("LIGHTNING", StringComparison.Ordinal)) continue;
            hasLightning = true;
            break;
        }

        if (!hasLightning) return ThunderStormCondition.None;

        if (Array.IndexOf(tokens, "FRQ") >= 0) return ThunderStormCondition.LightningFrequent;
        if (Array.IndexOf(tokens, "OCNL") >= 0) return ThunderStormCondition.LightningOccasional;
        return Array.IndexOf(tokens, "DSNT") >= 0 ? ThunderStormCondition.LightningDistant : ThunderStormCondition.Lightning;
    }

    /// <summary>
    /// Determines whether any token contains the given word (e.g. "SHOWERS" or "THUNDERSHOWERS" contain "SHOWER").
    /// </summary>
    private static bool ContainsWord(string[] tokens, string word)
    {
        foreach (var token in tokens)
        {
            if (token.Contains(word, StringComparison.Ordinal)) return true;
        }

        return false;
    }
}
