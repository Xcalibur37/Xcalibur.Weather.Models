using System.Text.RegularExpressions;

namespace Xcalibur.Weather.Models.Implementation.WeatherAlerts;

public static partial class AlertMapper
{
    [GeneratedRegex(@"\bwaterspouts?\b", RegexOptions.IgnoreCase)]
    private static partial Regex WaterspoutPattern();

    [GeneratedRegex(@"\bhurricane\s+force\s+winds?\b", RegexOptions.IgnoreCase)]
    private static partial Regex HurricaneForceWindPattern();

    [GeneratedRegex(@"\btropical\s+cyclone\b", RegexOptions.IgnoreCase)]
    private static partial Regex TropicalCyclonePattern();

    [GeneratedRegex(@"\btropical\s+depression\b", RegexOptions.IgnoreCase)]
    private static partial Regex TropicalDepressionPattern();

    [GeneratedRegex(@"\blightning\b", RegexOptions.IgnoreCase)]
    private static partial Regex LightningPattern();

    [GeneratedRegex(@"\bwind\s+chill\b", RegexOptions.IgnoreCase)]
    private static partial Regex WindChillPattern();

    [GeneratedRegex(@"\b(extreme|excessive)\s+wind\s+chill\b", RegexOptions.IgnoreCase)]
    private static partial Regex ExtremeWindChillPattern();

    [GeneratedRegex(@"\bwind(s|y)?\b", RegexOptions.IgnoreCase)]
    private static partial Regex WindPattern();

    [GeneratedRegex(@"\bsnow\s+squalls?\b", RegexOptions.IgnoreCase)]
    private static partial Regex SnowSquallPattern();

    [GeneratedRegex(@"\bwinter\s+weather\b|\bwintry\s+mix\b", RegexOptions.IgnoreCase)]
    private static partial Regex WinterWeatherPattern();

    [GeneratedRegex(@"\b(freezing|ice)\s+fog\b", RegexOptions.IgnoreCase)]
    private static partial Regex FreezingFogPattern();

    [GeneratedRegex(@"\bcold\b", RegexOptions.IgnoreCase)]
    private static partial Regex ColdPattern();

    [GeneratedRegex(@"\bdrought\b", RegexOptions.IgnoreCase)]
    private static partial Regex DroughtPattern();

    [GeneratedRegex(@"\bmarine\s+(weather\s+)?(warning|watch|advisory)\b", RegexOptions.IgnoreCase)]
    private static partial Regex MarinePattern();

    [GeneratedRegex(@"\b(hazardous\s+seas|high\s+seas|dangerous\s+waves|heavy\s+surf)\b", RegexOptions.IgnoreCase)]
    private static partial Regex HazardousSeasPattern();

    [GeneratedRegex(@"\bbeach\s+hazards?\b", RegexOptions.IgnoreCase)]
    private static partial Regex BeachHazardsPattern();

    [GeneratedRegex(@"\b(blowing|suspended)\s+dust\b|\bdust\s+advisory\b", RegexOptions.IgnoreCase)]
    private static partial Regex DustPattern();

    [GeneratedRegex(@"\b(ashfall|volcanic\s+ash)\b", RegexOptions.IgnoreCase)]
    private static partial Regex VolcanicAshPattern();

    [GeneratedRegex(@"\s*[-\u2010-\u2015]\s*", RegexOptions.Compiled)]
    private static partial Regex EventSeparatorPattern();
}
