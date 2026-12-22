using System.ComponentModel;

namespace Xcalibur.Weather.Models.Implementation.WeatherForecast;

/// <summary>
/// WMO (World Meteorological Organization) 4677 present weather codes (ww), in numeric order.
/// The underlying value of each member is the WMO code, so the enum can be cast to and from <see cref="int"/>.
/// </summary>
/// <remarks>
/// Codes 0-3 use the common forecast-provider meaning (clear sky, mainly clear, partly cloudy, overcast).
/// Codes 20-29 describe weather that occurred during the preceding hour, but not at the time of observation.
/// Codes 91-94 describe precipitation at the time of observation after a thunderstorm during the preceding hour.
/// </remarks>
public enum WmoCode
{
    #region 00-09: No precipitation at the station / sky and visibility phenomena

    /// <summary>Clear sky.</summary>
    [Description("Clear sky")]
    ClearSky = 0,

    /// <summary>Mainly clear.</summary>
    [Description("Mainly clear")]
    MainlyClear = 1,

    /// <summary>Partly cloudy.</summary>
    [Description("Partly cloudy")]
    PartlyCloudy = 2,

    /// <summary>Overcast.</summary>
    [Description("Overcast")]
    Overcast = 3,

    /// <summary>Visibility reduced by smoke.</summary>
    [Description("Visibility reduced by smoke")]
    Smoke = 4,

    /// <summary>Haze.</summary>
    [Description("Haze")]
    Haze = 5,

    /// <summary>Widespread dust in suspension in the air, not raised by wind at or near the station.</summary>
    [Description("Widespread dust in suspension in the air, not raised by wind at or near the station")]
    WidespreadDust = 6,

    /// <summary>Dust or sand raised by wind at or near the station, no well-developed whirls.</summary>
    [Description("Dust or sand raised by wind at or near the station, no well-developed whirls")]
    DustOrSandRaisedByWind = 7,

    /// <summary>Well-developed dust or sand whirls seen at or near the station.</summary>
    [Description("Well-developed dust or sand whirls seen at or near the station")]
    DustOrSandWhirls = 8,

    /// <summary>Duststorm or sandstorm within sight, or at the station during the preceding hour.</summary>
    [Description("Duststorm or sandstorm within sight, or at the station during the preceding hour")]
    DuststormOrSandstormInSight = 9,

    #endregion

    #region 10-19: No precipitation at the station

    /// <summary>Mist.</summary>
    [Description("Mist")]
    Mist = 10,

    /// <summary>Patches of shallow fog or ice fog.</summary>
    [Description("Patches of shallow fog or ice fog")]
    PatchesOfShallowFog = 11,

    /// <summary>More or less continuous shallow fog or ice fog.</summary>
    [Description("More or less continuous shallow fog or ice fog")]
    ContinuousShallowFog = 12,

    /// <summary>Lightning visible, no thunder heard.</summary>
    [Description("Lightning visible, no thunder heard")]
    LightningVisible = 13,

    /// <summary>Precipitation within sight, not reaching the ground.</summary>
    [Description("Precipitation within sight, not reaching the ground")]
    PrecipitationInSightNotReachingGround = 14,

    /// <summary>Precipitation within sight, reaching the ground, distant (more than 5 km).</summary>
    [Description("Precipitation within sight, reaching the ground, distant (more than 5 km)")]
    DistantPrecipitation = 15,

    /// <summary>Precipitation within sight, reaching the ground, near to but not at the station.</summary>
    [Description("Precipitation within sight, reaching the ground, near to but not at the station")]
    NearbyPrecipitation = 16,

    /// <summary>Thunderstorm, but no precipitation at the time of observation.</summary>
    [Description("Thunderstorm, but no precipitation at the time of observation")]
    ThunderstormNoPrecipitation = 17,

    /// <summary>Squalls.</summary>
    [Description("Squalls")]
    Squalls = 18,

    /// <summary>Funnel cloud(s).</summary>
    [Description("Funnel cloud(s)")]
    FunnelClouds = 19,

    #endregion

    #region 20-29: Events during the preceding hour, not at the time of observation

    /// <summary>Drizzle (not freezing) or snow grains.</summary>
    [Description("Drizzle (not freezing) or snow grains")]
    RecentDrizzleOrSnowGrains = 20,

    /// <summary>Rain (not freezing).</summary>
    [Description("Rain (not freezing)")]
    RecentRain = 21,

    /// <summary>Snow.</summary>
    [Description("Snow")]
    RecentSnow = 22,

    /// <summary>Rain and snow or ice pellets.</summary>
    [Description("Rain and snow or ice pellets")]
    RecentRainAndSnow = 23,

    /// <summary>Freezing drizzle or freezing rain.</summary>
    [Description("Freezing drizzle or freezing rain")]
    RecentFreezingDrizzleOrRain = 24,

    /// <summary>Shower(s) of rain.</summary>
    [Description("Shower(s) of rain")]
    RecentRainShowers = 25,

    /// <summary>Shower(s) of snow, or of rain and snow.</summary>
    [Description("Shower(s) of snow, or of rain and snow")]
    RecentSnowShowers = 26,

    /// <summary>Shower(s) of hail, or of rain and hail.</summary>
    [Description("Shower(s) of hail, or of rain and hail")]
    RecentHailShowers = 27,

    /// <summary>Fog or ice fog.</summary>
    [Description("Fog or ice fog")]
    RecentFog = 28,

    /// <summary>Thunderstorm (with or without precipitation).</summary>
    [Description("Thunderstorm (with or without precipitation)")]
    RecentThunderstorm = 29,

    #endregion

    #region 30-39: Duststorm, sandstorm, drifting or blowing snow

    /// <summary>Slight or moderate duststorm or sandstorm, has decreased during the preceding hour.</summary>
    [Description("Slight or moderate duststorm or sandstorm, has decreased during the preceding hour")]
    SlightOrModerateDuststormDecreasing = 30,

    /// <summary>Slight or moderate duststorm or sandstorm, no appreciable change during the preceding hour.</summary>
    [Description("Slight or moderate duststorm or sandstorm, no appreciable change during the preceding hour")]
    SlightOrModerateDuststormSteady = 31,

    /// <summary>Slight or moderate duststorm or sandstorm, has begun or increased during the preceding hour.</summary>
    [Description("Slight or moderate duststorm or sandstorm, has begun or increased during the preceding hour")]
    SlightOrModerateDuststormIncreasing = 32,

    /// <summary>Severe duststorm or sandstorm, has decreased during the preceding hour.</summary>
    [Description("Severe duststorm or sandstorm, has decreased during the preceding hour")]
    SevereDuststormDecreasing = 33,

    /// <summary>Severe duststorm or sandstorm, no appreciable change during the preceding hour.</summary>
    [Description("Severe duststorm or sandstorm, no appreciable change during the preceding hour")]
    SevereDuststormSteady = 34,

    /// <summary>Severe duststorm or sandstorm, has begun or increased during the preceding hour.</summary>
    [Description("Severe duststorm or sandstorm, has begun or increased during the preceding hour")]
    SevereDuststormIncreasing = 35,

    /// <summary>Slight or moderate drifting snow, generally low (below eye level).</summary>
    [Description("Slight or moderate drifting snow, generally low (below eye level)")]
    SlightOrModerateDriftingSnowLow = 36,

    /// <summary>Heavy drifting snow, generally low (below eye level).</summary>
    [Description("Heavy drifting snow, generally low (below eye level)")]
    HeavyDriftingSnowLow = 37,

    /// <summary>Slight or moderate blowing snow, generally high (above eye level).</summary>
    [Description("Slight or moderate blowing snow, generally high (above eye level)")]
    SlightOrModerateBlowingSnowHigh = 38,

    /// <summary>Heavy blowing snow, generally high (above eye level).</summary>
    [Description("Heavy blowing snow, generally high (above eye level)")]
    HeavyBlowingSnowHigh = 39,

    #endregion

    #region 40-49: Fog or ice fog at the time of observation

    /// <summary>Fog or ice fog at a distance, not at the station during the preceding hour.</summary>
    [Description("Fog or ice fog at a distance, not at the station during the preceding hour")]
    FogAtDistance = 40,

    /// <summary>Fog or ice fog in patches.</summary>
    [Description("Fog or ice fog in patches")]
    FogPatches = 41,

    /// <summary>Fog or ice fog, sky visible, has become thinner during the preceding hour.</summary>
    [Description("Fog or ice fog, sky visible, has become thinner during the preceding hour")]
    FogThinningSkyVisible = 42,

    /// <summary>Fog or ice fog, sky invisible, has become thinner during the preceding hour.</summary>
    [Description("Fog or ice fog, sky invisible, has become thinner during the preceding hour")]
    FogThinningSkyInvisible = 43,

    /// <summary>Fog or ice fog, sky visible, no appreciable change during the preceding hour.</summary>
    [Description("Fog or ice fog, sky visible, no appreciable change during the preceding hour")]
    FogSteadySkyVisible = 44,

    /// <summary>Fog or ice fog, sky invisible, no appreciable change during the preceding hour.</summary>
    [Description("Fog or ice fog, sky invisible, no appreciable change during the preceding hour")]
    FogSteadySkyInvisible = 45,

    /// <summary>Fog or ice fog, sky visible, has begun or become thicker during the preceding hour.</summary>
    [Description("Fog or ice fog, sky visible, has begun or become thicker during the preceding hour")]
    FogThickeningSkyVisible = 46,

    /// <summary>Fog or ice fog, sky invisible, has begun or become thicker during the preceding hour.</summary>
    [Description("Fog or ice fog, sky invisible, has begun or become thicker during the preceding hour")]
    FogThickeningSkyInvisible = 47,

    /// <summary>Fog, depositing rime, sky visible.</summary>
    [Description("Fog, depositing rime, sky visible")]
    DepositingRimeFogSkyVisible = 48,

    /// <summary>Fog, depositing rime, sky invisible.</summary>
    [Description("Fog, depositing rime, sky invisible")]
    DepositingRimeFogSkyInvisible = 49,

    #endregion

    #region 50-59: Drizzle

    /// <summary>Drizzle, not freezing, intermittent, slight at the time of observation.</summary>
    [Description("Drizzle, not freezing, intermittent, slight at the time of observation")]
    IntermittentSlightDrizzle = 50,

    /// <summary>Drizzle, not freezing, continuous, slight at the time of observation.</summary>
    [Description("Drizzle, not freezing, continuous, slight at the time of observation")]
    ContinuousSlightDrizzle = 51,

    /// <summary>Drizzle, not freezing, intermittent, moderate at the time of observation.</summary>
    [Description("Drizzle, not freezing, intermittent, moderate at the time of observation")]
    IntermittentModerateDrizzle = 52,

    /// <summary>Drizzle, not freezing, continuous, moderate at the time of observation.</summary>
    [Description("Drizzle, not freezing, continuous, moderate at the time of observation")]
    ContinuousModerateDrizzle = 53,

    /// <summary>Drizzle, not freezing, intermittent, heavy (dense) at the time of observation.</summary>
    [Description("Drizzle, not freezing, intermittent, heavy (dense) at the time of observation")]
    IntermittentHeavyDrizzle = 54,

    /// <summary>Drizzle, not freezing, continuous, heavy (dense) at the time of observation.</summary>
    [Description("Drizzle, not freezing, continuous, heavy (dense) at the time of observation")]
    ContinuousHeavyDrizzle = 55,

    /// <summary>Drizzle, freezing, slight.</summary>
    [Description("Drizzle, freezing, slight")]
    SlightFreezingDrizzle = 56,

    /// <summary>Drizzle, freezing, moderate or heavy (dense).</summary>
    [Description("Drizzle, freezing, moderate or heavy (dense)")]
    ModerateOrHeavyFreezingDrizzle = 57,

    /// <summary>Drizzle and rain, slight.</summary>
    [Description("Drizzle and rain, slight")]
    SlightDrizzleAndRain = 58,

    /// <summary>Drizzle and rain, moderate or heavy.</summary>
    [Description("Drizzle and rain, moderate or heavy")]
    ModerateOrHeavyDrizzleAndRain = 59,

    #endregion

    #region 60-69: Rain

    /// <summary>Rain, not freezing, intermittent, slight at the time of observation.</summary>
    [Description("Rain, not freezing, intermittent, slight at the time of observation")]
    IntermittentSlightRain = 60,

    /// <summary>Rain, not freezing, continuous, slight at the time of observation.</summary>
    [Description("Rain, not freezing, continuous, slight at the time of observation")]
    ContinuousSlightRain = 61,

    /// <summary>Rain, not freezing, intermittent, moderate at the time of observation.</summary>
    [Description("Rain, not freezing, intermittent, moderate at the time of observation")]
    IntermittentModerateRain = 62,

    /// <summary>Rain, not freezing, continuous, moderate at the time of observation.</summary>
    [Description("Rain, not freezing, continuous, moderate at the time of observation")]
    ContinuousModerateRain = 63,

    /// <summary>Rain, not freezing, intermittent, heavy at the time of observation.</summary>
    [Description("Rain, not freezing, intermittent, heavy at the time of observation")]
    IntermittentHeavyRain = 64,

    /// <summary>Rain, not freezing, continuous, heavy at the time of observation.</summary>
    [Description("Rain, not freezing, continuous, heavy at the time of observation")]
    ContinuousHeavyRain = 65,

    /// <summary>Rain, freezing, slight.</summary>
    [Description("Rain, freezing, slight")]
    SlightFreezingRain = 66,

    /// <summary>Rain, freezing, moderate or heavy.</summary>
    [Description("Rain, freezing, moderate or heavy")]
    ModerateOrHeavyFreezingRain = 67,

    /// <summary>Rain or drizzle and snow, slight.</summary>
    [Description("Rain or drizzle and snow, slight")]
    SlightRainOrDrizzleAndSnow = 68,

    /// <summary>Rain or drizzle and snow, moderate or heavy.</summary>
    [Description("Rain or drizzle and snow, moderate or heavy")]
    ModerateOrHeavyRainOrDrizzleAndSnow = 69,

    #endregion

    #region 70-79: Solid precipitation not in showers

    /// <summary>Intermittent fall of snowflakes, slight at the time of observation.</summary>
    [Description("Intermittent fall of snowflakes, slight at the time of observation")]
    IntermittentSlightSnow = 70,

    /// <summary>Continuous fall of snowflakes, slight at the time of observation.</summary>
    [Description("Continuous fall of snowflakes, slight at the time of observation")]
    ContinuousSlightSnow = 71,

    /// <summary>Intermittent fall of snowflakes, moderate at the time of observation.</summary>
    [Description("Intermittent fall of snowflakes, moderate at the time of observation")]
    IntermittentModerateSnow = 72,

    /// <summary>Continuous fall of snowflakes, moderate at the time of observation.</summary>
    [Description("Continuous fall of snowflakes, moderate at the time of observation")]
    ContinuousModerateSnow = 73,

    /// <summary>Intermittent fall of snowflakes, heavy at the time of observation.</summary>
    [Description("Intermittent fall of snowflakes, heavy at the time of observation")]
    IntermittentHeavySnow = 74,

    /// <summary>Continuous fall of snowflakes, heavy at the time of observation.</summary>
    [Description("Continuous fall of snowflakes, heavy at the time of observation")]
    ContinuousHeavySnow = 75,

    /// <summary>Diamond dust (with or without fog).</summary>
    [Description("Diamond dust (with or without fog)")]
    DiamondDust = 76,

    /// <summary>Snow grains (with or without fog).</summary>
    [Description("Snow grains (with or without fog)")]
    SnowGrains = 77,

    /// <summary>Isolated star-like snow crystals (with or without fog).</summary>
    [Description("Isolated star-like snow crystals (with or without fog)")]
    SnowCrystals = 78,

    /// <summary>Ice pellets.</summary>
    [Description("Ice pellets")]
    IcePellets = 79,

    #endregion

    #region 80-90: Showers

    /// <summary>Rain shower(s), slight.</summary>
    [Description("Rain shower(s), slight")]
    SlightRainShowers = 80,

    /// <summary>Rain shower(s), moderate or heavy.</summary>
    [Description("Rain shower(s), moderate or heavy")]
    ModerateOrHeavyRainShowers = 81,

    /// <summary>Rain shower(s), violent.</summary>
    [Description("Rain shower(s), violent")]
    ViolentRainShowers = 82,

    /// <summary>Shower(s) of rain and snow mixed, slight.</summary>
    [Description("Shower(s) of rain and snow mixed, slight")]
    SlightRainAndSnowShowers = 83,

    /// <summary>Shower(s) of rain and snow mixed, moderate or heavy.</summary>
    [Description("Shower(s) of rain and snow mixed, moderate or heavy")]
    ModerateOrHeavyRainAndSnowShowers = 84,

    /// <summary>Snow shower(s), slight.</summary>
    [Description("Snow shower(s), slight")]
    SlightSnowShowers = 85,

    /// <summary>Snow shower(s), moderate or heavy.</summary>
    [Description("Snow shower(s), moderate or heavy")]
    ModerateOrHeavySnowShowers = 86,

    /// <summary>Shower(s) of snow pellets or small hail, with or without rain or rain and snow mixed, slight.</summary>
    [Description("Shower(s) of snow pellets or small hail, with or without rain or rain and snow mixed, slight")]
    SlightSnowPelletShowers = 87,

    /// <summary>Shower(s) of snow pellets or small hail, with or without rain or rain and snow mixed, moderate or heavy.</summary>
    [Description("Shower(s) of snow pellets or small hail, with or without rain or rain and snow mixed, moderate or heavy")]
    ModerateOrHeavySnowPelletShowers = 88,

    /// <summary>Shower(s) of hail, with or without rain or rain and snow mixed, not associated with thunder, slight.</summary>
    [Description("Shower(s) of hail, with or without rain or rain and snow mixed, not associated with thunder, slight")]
    SlightHailShowers = 89,

    /// <summary>Shower(s) of hail, with or without rain or rain and snow mixed, not associated with thunder, moderate or heavy.</summary>
    [Description("Shower(s) of hail, with or without rain or rain and snow mixed, not associated with thunder, moderate or heavy")]
    ModerateOrHeavyHailShowers = 90,

    #endregion

    #region 91-99: Thunderstorm

    /// <summary>Slight rain at the time of observation; thunderstorm during the preceding hour but not at the time of observation.</summary>
    [Description("Slight rain at the time of observation; thunderstorm during the preceding hour but not at the time of observation")]
    SlightRainAfterThunderstorm = 91,

    /// <summary>Moderate or heavy rain at the time of observation; thunderstorm during the preceding hour but not at the time of observation.</summary>
    [Description("Moderate or heavy rain at the time of observation; thunderstorm during the preceding hour but not at the time of observation")]
    ModerateOrHeavyRainAfterThunderstorm = 92,

    /// <summary>Slight snow, or rain and snow mixed, or hail at the time of observation; thunderstorm during the preceding hour but not at the time of observation.</summary>
    [Description("Slight snow, or rain and snow mixed, or hail at the time of observation; thunderstorm during the preceding hour but not at the time of observation")]
    SlightSnowAfterThunderstorm = 93,

    /// <summary>Moderate or heavy snow, or rain and snow mixed, or hail at the time of observation; thunderstorm during the preceding hour but not at the time of observation.</summary>
    [Description("Moderate or heavy snow, or rain and snow mixed, or hail at the time of observation; thunderstorm during the preceding hour but not at the time of observation")]
    ModerateOrHeavySnowAfterThunderstorm = 94,

    /// <summary>Thunderstorm, slight or moderate, without hail but with rain and/or snow at the time of observation.</summary>
    [Description("Thunderstorm, slight or moderate, without hail but with rain and/or snow at the time of observation")]
    Thunderstorm = 95,

    /// <summary>Thunderstorm, slight or moderate, with hail at the time of observation.</summary>
    [Description("Thunderstorm, slight or moderate, with hail at the time of observation")]
    ThunderstormWithSlightHail = 96,

    /// <summary>Thunderstorm, heavy, without hail but with rain and/or snow at the time of observation.</summary>
    [Description("Thunderstorm, heavy, without hail but with rain and/or snow at the time of observation")]
    HeavyThunderstorm = 97,

    /// <summary>Thunderstorm combined with duststorm or sandstorm at the time of observation.</summary>
    [Description("Thunderstorm combined with duststorm or sandstorm at the time of observation")]
    ThunderstormWithDuststorm = 98,

    /// <summary>Thunderstorm, heavy, with hail at the time of observation.</summary>
    [Description("Thunderstorm, heavy, with hail at the time of observation")]
    ThunderstormWithHeavyHail = 99

    #endregion
}
