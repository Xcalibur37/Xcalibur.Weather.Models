using Xcalibur.Weather.Models.Implementation.WeatherForecast;

namespace Xcalibur.Weather.Models.Implementation.Observations;

/// <summary>
/// Decoders for the national present-weather code tables (DWD, ECCC and JMA).
/// </summary>
public static partial class ObservationWeatherCodes
{
    #region Constants

    /// <summary>
    /// Marks a valid report of weather that has no matching code (for example "no significant weather", mist or haze).
    /// </summary>
    private const int NoSignificantWeather = -1;

    private const int ClearSky = (int)WmoCode.ClearSky;
    private const int MainlyClear = (int)WmoCode.MainlyClear;
    private const int PartlyCloudy = (int)WmoCode.PartlyCloudy;
    private const int Overcast = (int)WmoCode.Overcast;
    private const int Duststorm = (int)WmoCode.SlightOrModerateDuststormSteady;
    private const int SevereDuststorm = (int)WmoCode.SevereDuststormSteady;
    private const int Fog = (int)WmoCode.FogSteadySkyInvisible;
    private const int RimeFog = (int)WmoCode.DepositingRimeFogSkyVisible;
    private const int LightDrizzle = (int)WmoCode.ContinuousSlightDrizzle;
    private const int Drizzle = (int)WmoCode.ContinuousModerateDrizzle;
    private const int HeavyDrizzle = (int)WmoCode.ContinuousHeavyDrizzle;
    private const int LightFreezingDrizzle = (int)WmoCode.SlightFreezingDrizzle;
    private const int FreezingDrizzle = (int)WmoCode.ModerateOrHeavyFreezingDrizzle;
    private const int LightRain = (int)WmoCode.ContinuousSlightRain;
    private const int Rain = (int)WmoCode.ContinuousModerateRain;
    private const int HeavyRain = (int)WmoCode.ContinuousHeavyRain;
    private const int LightFreezingRain = (int)WmoCode.SlightFreezingRain;
    private const int FreezingRain = (int)WmoCode.ModerateOrHeavyFreezingRain;
    private const int LightSnow = (int)WmoCode.ContinuousSlightSnow;
    private const int Snow = (int)WmoCode.ContinuousModerateSnow;
    private const int HeavySnow = (int)WmoCode.ContinuousHeavySnow;
    private const int SnowGrains = (int)WmoCode.SnowGrains;
    private const int LightRainShowers = (int)WmoCode.SlightRainShowers;
    private const int RainShowers = (int)WmoCode.ModerateOrHeavyRainShowers;
    private const int ViolentRainShowers = (int)WmoCode.ViolentRainShowers;
    private const int LightSnowShowers = (int)WmoCode.SlightSnowShowers;
    private const int SnowShowers = (int)WmoCode.ModerateOrHeavySnowShowers;
    private const int Thunderstorm = (int)WmoCode.Thunderstorm;
    private const int ThunderstormWithHail = (int)WmoCode.ThunderstormWithSlightHail;
    private const int ThunderstormWithHeavyHail = (int)WmoCode.ThunderstormWithHeavyHail;

    #endregion

    #region Public Methods

    /// <summary>
    /// Decodes a DWD POI <c>present_weather</c> code (DWD table "Zuordnung Code present_weather", codes 1-31).
    /// </summary>
    /// <param name="code">The DWD present-weather code.</param>
    /// <param name="cloudCoverPercent">The total cloud cover percentage, used to grade the sky state.</param>
    /// <returns>The WMO code, or <c>null</c> when the code is missing or unknown.</returns>
    public static int? FromDwdPresentWeather(int? code, double? cloudCoverPercent)
    {
        var decoded = code switch
        {
            1 => ClearSky,
            2 => MainlyClear,
            3 => PartlyCloudy,
            4 => Overcast,
            5 => Fog,
            6 => RimeFog,
            7 => LightRain,
            8 => Rain,
            9 => HeavyRain,
            10 or 11 or 17 => FreezingRain,
            12 or 15 => Snow,
            13 or 16 => HeavySnow,
            14 => LightSnow,
            18 => RainShowers,
            19 => ViolentRainShowers,
            >= 20 and <= 25 => SnowShowers,
            >= 26 and <= 28 => Thunderstorm,
            29 => ThunderstormWithHail,
            30 => ThunderstormWithHeavyHail,
            31 => NoSignificantWeather,
            _ => (int?)null
        };

        // Grade the sky from the measured cloud cover with the forecast thresholds, so observed and forecast sky states agree
        if (decoded == NoSignificantWeather || IsSkyCode(decoded))
        {
            return FromCloudCoverPercent(cloudCoverPercent) ?? (decoded == NoSignificantWeather ? null : decoded);
        }

        return decoded;
    }

    /// <summary>
    /// Decodes ECCC SWOB <c>prsnt_wx_#</c> codes (MSC standard <c>present_weather</c> code table, which covers
    /// manned codes 0-184, automated codes 300-418 and extended codes 500-875) into the most significant WMO code.
    /// </summary>
    /// <param name="cloudCoverPercent">The total cloud cover percentage, used when no significant weather is reported.</param>
    /// <param name="codes">The reported present-weather codes.</param>
    /// <returns>
    /// The most significant code; the sky state when only non-significant weather was reported;
    /// or <c>null</c> when no valid present weather was reported.
    /// </returns>
    public static int? FromEcccPresentWeather(double? cloudCoverPercent, params ReadOnlySpan<int?> codes)
    {
        int? best = null;
        var reported = false;

        foreach (var code in codes)
        {
            if (code is not { } value || DecodeEccc(value) is not { } decoded) continue;

            reported = true;
            if (decoded == NoSignificantWeather) continue;
            if (best is null || IsMoreSignificant(decoded, best.Value)) best = decoded;
        }

        return best ?? (reported ? FromCloudCoverPercent(cloudCoverPercent) : null);
    }

    /// <summary>
    /// Gets the total cloud cover percentage from ECCC SWOB <c>cld_amt_code_#</c> layer amounts
    /// (MSC standard <c>total_cloud_amount</c> code table). Layer amounts are cumulative for hourly
    /// aviation reports, so the largest layer amount is the total.
    /// </summary>
    /// <param name="codes">The layer amount codes.</param>
    /// <returns>The cloud cover percentage, or <c>null</c> when no layer amount is recognized.</returns>
    public static double? CloudCoverPercentFromEcccAmountCodes(params ReadOnlySpan<int?> codes)
    {
        double? result = null;
        foreach (var code in codes)
        {
            if (code is not { } value || DecodeEcccCloudAmount(value) is not { } percent) continue;
            if (result is null || percent > result) result = percent;
        }

        return result;
    }

    /// <summary>
    /// Decodes a JMA AMeDAS <c>weather</c> code (JMA AMeDAS weather table, codes 0-16; 30 unknown, 31 missing).
    /// </summary>
    /// <param name="code">The JMA weather code.</param>
    /// <returns>The WMO code, or <c>null</c> when the code is missing, unknown or has no matching code.</returns>
    public static int? FromJmaWeather(int? code) => code switch
    {
        // 晴 (fine) covers up to 8/10 cloud and 曇 (cloudy) 9/10 or more
        0 => MainlyClear,
        1 => Overcast,
        3 => Fog,
        4 => LightRain,
        5 => Drizzle,
        6 => FreezingDrizzle,
        7 => Rain,
        8 or 11 => FreezingRain,
        9 or 10 => Snow,
        12 => SnowGrains,
        13 or 15 => RainShowers,
        14 => SnowShowers,
        16 => Thunderstorm,
        _ => null
    };

    #endregion

    #region Private Methods

    /// <summary>
    /// Decodes a single ECCC <c>total_cloud_amount</c> code into a cloud cover percentage, using the same
    /// values as METAR sky-cover abbreviations. Forecast, aviation-chart, partial obscuration and
    /// reserved codes are not decoded.
    /// </summary>
    /// <param name="code">The ECCC cloud amount code.</param>
    /// <returns>The cloud cover percentage, or <c>null</c> when the code has no cloud amount.</returns>
    private static double? DecodeEcccCloudAmount(int code) => code switch
    {
        // Sky clear, no cloud detected, nil significant cloud and CAVOK
        0 or 42 or 43 or 45 or 48 or 50 or 51 or 52 => 0.0,
        1 or 54 => FewPercent,
        2 or 55 => ScatteredPercent,
        3 or 56 => BrokenPercent,
        4 or 57 => OvercastPercent,

        // 1-8 oktas
        >= 32 and <= 39 => (code - 31) * OvercastPercent / 8,

        // Sky obscured (reported as vertical visibility in METAR)
        40 or 46 => OvercastPercent,
        _ => null
    };

    /// <summary>
    /// Decodes a single ECCC present-weather code. Recent weather (preceding hour), vicinity phenomena,
    /// obscurations and blowing phenomena are reported as <see cref="NoSignificantWeather"/>.
    /// </summary>
    /// <param name="code">The ECCC present-weather code.</param>
    /// <returns>The WMO code, <see cref="NoSignificantWeather"/>, or <c>null</c> for missing, reserved or error codes.</returns>
    private static int? DecodeEccc(int code) => code switch
    {
        // Manned observations (0-184)
        17 or 120 or 122 or 123 or 145 or 146 => Thunderstorm,
        121 => ThunderstormWithHail,
        124 => ThunderstormWithHeavyHail,
        >= 30 and <= 32 or 156 or 158 => Duststorm,
        >= 33 and <= 35 or 157 or 159 => SevereDuststorm,
        >= 42 and <= 47 or 138 or 141 => Fog,
        48 or 49 or 139 => RimeFog,
        50 or 51 or 54 => LightDrizzle,
        52 or 55 => Drizzle,
        53 or 56 => HeavyDrizzle,
        57 or 58 => LightFreezingDrizzle,
        >= 59 and <= 61 => FreezingDrizzle,
        62 or 64 or 65 or 68 or 116 => LightRain,
        63 or 66 or 69 or 117 => Rain,
        67 or 70 => HeavyRain,
        71 or 72 or 93 or 94 or 152 or 153 => LightFreezingRain,
        >= 73 and <= 75 or 92 or 95 or 96 or 154 or 155 => FreezingRain,
        76 or 78 or 79 or 82 or 118 => LightSnow,
        77 or 80 or 83 or 119 => Snow,
        81 or 84 => HeavySnow,
        >= 86 and <= 90 => SnowGrains,
        97 or 98 => LightRainShowers,
        99 or 101 or >= 111 and <= 113 or 115 => RainShowers,
        100 or 114 => ViolentRainShowers,
        102 or 104 or 105 or 109 or 148 or 149 => LightSnowShowers,
        103 or >= 106 and <= 108 or 110 or 150 or 151 => SnowShowers,
        >= 0 and <= 184 => NoSignificantWeather,

        // Automated station observations (300-418; WMO 4680 offset by 300)
        399 or 400 or 401 or 403 or 404 => Thunderstorm,
        402 => ThunderstormWithHail,
        405 => ThunderstormWithHeavyHail,
        330 or >= 332 and <= 334 => Fog,
        335 => RimeFog,
        351 or 352 => LightDrizzle,
        350 or 353 => Drizzle,
        354 => HeavyDrizzle,
        355 or 356 => LightFreezingDrizzle,
        357 or 358 => FreezingDrizzle,
        340 or 341 or 343 or 359 or 363 or 364 or 410 or 411 => LightRain,
        360 or 362 or 365 or 412 => Rain,
        342 or 344 or 366 or 413 => HeavyRain,
        347 or 367 or 368 or 379 => LightFreezingRain,
        348 or 369 or 370 or 380 or 381 => FreezingRain,
        345 or 371 or 375 or 376 or 415 => LightSnow,
        372 or 374 or 377 or 416 => Snow,
        346 or 378 or 417 => HeavySnow,
        382 => SnowGrains,
        386 => LightRainShowers,
        385 or 387 or >= 394 and <= 397 => RainShowers,
        388 or 389 or 398 => ViolentRainShowers,
        390 => LightSnowShowers,
        391 or 392 => SnowShowers,
        >= 300 and <= 305 or >= 310 and <= 312 or 318 or >= 320 and <= 329 or 331 or 383 or 408 or 409 =>
            NoSignificantWeather,

        // Manned or automated extended codes (500-875)
        517 or 828 or 840 or >= 850 and <= 857 => Thunderstorm,
        530 => Duststorm,
        >= 545 and <= 549 => Fog,
        >= 550 and <= 552 => LightDrizzle,
        553 or 554 or 846 => Drizzle,
        >= 555 and <= 557 => HeavyDrizzle,
        560 or 561 or 816 or 841 => LightRain,
        562 or 563 or 580 or 817 or 842 => Rain,
        >= 564 and <= 567 or 843 or 845 => HeavyRain,
        836 => LightFreezingRain,
        581 or 837 or 838 => FreezingRain,
        559 or 570 or 871 => LightSnow,
        571 or 572 or 579 or 582 or 583 or 586 or 587 or 590 or 591 or >= 813 and <= 815 or >= 820 and <= 823 or 872 =>
            Snow,
        >= 573 and <= 577 => HeavySnow,
        584 or 585 or >= 824 and <= 827 => SnowGrains,
        848 or 859 => LightRainShowers,
        588 or 589 or 812 or 818 or 819 or 860 => RainShowers,
        861 => ViolentRainShowers,
        862 => LightSnowShowers,
        863 or 864 => SnowShowers,
        504 or >= 506 and <= 511 or 513 or >= 519 and <= 528 or 539 or >= 541 and <= 544 or 578 or 592 or 593 or 808 or
            >= 829 and <= 835 or 839 or 847 or 849 or 858 or >= 865 and <= 870 or >= 873 and <= 875 =>
            NoSignificantWeather,

        // Missing (809-811), error (414), "other" (418), reserved and unused codes
        _ => null
    };

    #endregion
}
