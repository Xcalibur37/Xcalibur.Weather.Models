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

    /// <summary>00: Clear sky.</summary>
    ClearSky = 0,

    /// <summary>01: Mainly clear.</summary>
    MainlyClear = 1,

    /// <summary>02: Partly cloudy.</summary>
    PartlyCloudy = 2,

    /// <summary>03: Overcast.</summary>
    Overcast = 3,

    /// <summary>04: Visibility reduced by smoke.</summary>
    Smoke = 4,

    /// <summary>05: Haze.</summary>
    Haze = 5,

    /// <summary>06: Widespread dust in suspension in the air, not raised by wind at or near the station.</summary>
    WidespreadDust = 6,

    /// <summary>07: Dust or sand raised by wind at or near the station, no well-developed whirls.</summary>
    DustOrSandRaisedByWind = 7,

    /// <summary>08: Well-developed dust or sand whirls seen at or near the station.</summary>
    DustOrSandWhirls = 8,

    /// <summary>09: Duststorm or sandstorm within sight, or at the station during the preceding hour.</summary>
    DuststormOrSandstormInSight = 9,

    #endregion

    #region 10-19: No precipitation at the station

    /// <summary>10: Mist.</summary>
    Mist = 10,

    /// <summary>11: Patches of shallow fog or ice fog.</summary>
    PatchesOfShallowFog = 11,

    /// <summary>12: More or less continuous shallow fog or ice fog.</summary>
    ContinuousShallowFog = 12,

    /// <summary>13: Lightning visible, no thunder heard.</summary>
    LightningVisible = 13,

    /// <summary>14: Precipitation within sight, not reaching the ground.</summary>
    PrecipitationInSightNotReachingGround = 14,

    /// <summary>15: Precipitation within sight, reaching the ground, distant (more than 5 km).</summary>
    DistantPrecipitation = 15,

    /// <summary>16: Precipitation within sight, reaching the ground, near to but not at the station.</summary>
    NearbyPrecipitation = 16,

    /// <summary>17: Thunderstorm, but no precipitation at the time of observation.</summary>
    ThunderstormNoPrecipitation = 17,

    /// <summary>18: Squalls.</summary>
    Squalls = 18,

    /// <summary>19: Funnel cloud(s).</summary>
    FunnelClouds = 19,

    #endregion

    #region 20-29: Events during the preceding hour, not at the time of observation

    /// <summary>20: Drizzle (not freezing) or snow grains.</summary>
    RecentDrizzleOrSnowGrains = 20,

    /// <summary>21: Rain (not freezing).</summary>
    RecentRain = 21,

    /// <summary>22: Snow.</summary>
    RecentSnow = 22,

    /// <summary>23: Rain and snow or ice pellets.</summary>
    RecentRainAndSnow = 23,

    /// <summary>24: Freezing drizzle or freezing rain.</summary>
    RecentFreezingDrizzleOrRain = 24,

    /// <summary>25: Shower(s) of rain.</summary>
    RecentRainShowers = 25,

    /// <summary>26: Shower(s) of snow, or of rain and snow.</summary>
    RecentSnowShowers = 26,

    /// <summary>27: Shower(s) of hail, or of rain and hail.</summary>
    RecentHailShowers = 27,

    /// <summary>28: Fog or ice fog.</summary>
    RecentFog = 28,

    /// <summary>29: Thunderstorm (with or without precipitation).</summary>
    RecentThunderstorm = 29,

    #endregion

    #region 30-39: Duststorm, sandstorm, drifting or blowing snow

    /// <summary>30: Slight or moderate duststorm or sandstorm, has decreased during the preceding hour.</summary>
    SlightOrModerateDuststormDecreasing = 30,

    /// <summary>31: Slight or moderate duststorm or sandstorm, no appreciable change during the preceding hour.</summary>
    SlightOrModerateDuststormSteady = 31,

    /// <summary>32: Slight or moderate duststorm or sandstorm, has begun or increased during the preceding hour.</summary>
    SlightOrModerateDuststormIncreasing = 32,

    /// <summary>33: Severe duststorm or sandstorm, has decreased during the preceding hour.</summary>
    SevereDuststormDecreasing = 33,

    /// <summary>34: Severe duststorm or sandstorm, no appreciable change during the preceding hour.</summary>
    SevereDuststormSteady = 34,

    /// <summary>35: Severe duststorm or sandstorm, has begun or increased during the preceding hour.</summary>
    SevereDuststormIncreasing = 35,

    /// <summary>36: Slight or moderate drifting snow, generally low (below eye level).</summary>
    SlightOrModerateDriftingSnowLow = 36,

    /// <summary>37: Heavy drifting snow, generally low (below eye level).</summary>
    HeavyDriftingSnowLow = 37,

    /// <summary>38: Slight or moderate blowing snow, generally high (above eye level).</summary>
    SlightOrModerateBlowingSnowHigh = 38,

    /// <summary>39: Heavy blowing snow, generally high (above eye level).</summary>
    HeavyBlowingSnowHigh = 39,

    #endregion

    #region 40-49: Fog or ice fog at the time of observation

    /// <summary>40: Fog or ice fog at a distance, not at the station during the preceding hour.</summary>
    FogAtDistance = 40,

    /// <summary>41: Fog or ice fog in patches.</summary>
    FogPatches = 41,

    /// <summary>42: Fog or ice fog, sky visible, has become thinner during the preceding hour.</summary>
    FogThinningSkyVisible = 42,

    /// <summary>43: Fog or ice fog, sky invisible, has become thinner during the preceding hour.</summary>
    FogThinningSkyInvisible = 43,

    /// <summary>44: Fog or ice fog, sky visible, no appreciable change during the preceding hour.</summary>
    FogSteadySkyVisible = 44,

    /// <summary>45: Fog or ice fog, sky invisible, no appreciable change during the preceding hour.</summary>
    FogSteadySkyInvisible = 45,

    /// <summary>46: Fog or ice fog, sky visible, has begun or become thicker during the preceding hour.</summary>
    FogThickeningSkyVisible = 46,

    /// <summary>47: Fog or ice fog, sky invisible, has begun or become thicker during the preceding hour.</summary>
    FogThickeningSkyInvisible = 47,

    /// <summary>48: Fog, depositing rime, sky visible.</summary>
    DepositingRimeFogSkyVisible = 48,

    /// <summary>49: Fog, depositing rime, sky invisible.</summary>
    DepositingRimeFogSkyInvisible = 49,

    #endregion

    #region 50-59: Drizzle

    /// <summary>50: Drizzle, not freezing, intermittent, slight at the time of observation.</summary>
    IntermittentSlightDrizzle = 50,

    /// <summary>51: Drizzle, not freezing, continuous, slight at the time of observation.</summary>
    ContinuousSlightDrizzle = 51,

    /// <summary>52: Drizzle, not freezing, intermittent, moderate at the time of observation.</summary>
    IntermittentModerateDrizzle = 52,

    /// <summary>53: Drizzle, not freezing, continuous, moderate at the time of observation.</summary>
    ContinuousModerateDrizzle = 53,

    /// <summary>54: Drizzle, not freezing, intermittent, heavy (dense) at the time of observation.</summary>
    IntermittentHeavyDrizzle = 54,

    /// <summary>55: Drizzle, not freezing, continuous, heavy (dense) at the time of observation.</summary>
    ContinuousHeavyDrizzle = 55,

    /// <summary>56: Drizzle, freezing, slight.</summary>
    SlightFreezingDrizzle = 56,

    /// <summary>57: Drizzle, freezing, moderate or heavy (dense).</summary>
    ModerateOrHeavyFreezingDrizzle = 57,

    /// <summary>58: Drizzle and rain, slight.</summary>
    SlightDrizzleAndRain = 58,

    /// <summary>59: Drizzle and rain, moderate or heavy.</summary>
    ModerateOrHeavyDrizzleAndRain = 59,

    #endregion

    #region 60-69: Rain

    /// <summary>60: Rain, not freezing, intermittent, slight at the time of observation.</summary>
    IntermittentSlightRain = 60,

    /// <summary>61: Rain, not freezing, continuous, slight at the time of observation.</summary>
    ContinuousSlightRain = 61,

    /// <summary>62: Rain, not freezing, intermittent, moderate at the time of observation.</summary>
    IntermittentModerateRain = 62,

    /// <summary>63: Rain, not freezing, continuous, moderate at the time of observation.</summary>
    ContinuousModerateRain = 63,

    /// <summary>64: Rain, not freezing, intermittent, heavy at the time of observation.</summary>
    IntermittentHeavyRain = 64,

    /// <summary>65: Rain, not freezing, continuous, heavy at the time of observation.</summary>
    ContinuousHeavyRain = 65,

    /// <summary>66: Rain, freezing, slight.</summary>
    SlightFreezingRain = 66,

    /// <summary>67: Rain, freezing, moderate or heavy.</summary>
    ModerateOrHeavyFreezingRain = 67,

    /// <summary>68: Rain or drizzle and snow, slight.</summary>
    SlightRainOrDrizzleAndSnow = 68,

    /// <summary>69: Rain or drizzle and snow, moderate or heavy.</summary>
    ModerateOrHeavyRainOrDrizzleAndSnow = 69,

    #endregion

    #region 70-79: Solid precipitation not in showers

    /// <summary>70: Intermittent fall of snowflakes, slight at the time of observation.</summary>
    IntermittentSlightSnow = 70,

    /// <summary>71: Continuous fall of snowflakes, slight at the time of observation.</summary>
    ContinuousSlightSnow = 71,

    /// <summary>72: Intermittent fall of snowflakes, moderate at the time of observation.</summary>
    IntermittentModerateSnow = 72,

    /// <summary>73: Continuous fall of snowflakes, moderate at the time of observation.</summary>
    ContinuousModerateSnow = 73,

    /// <summary>74: Intermittent fall of snowflakes, heavy at the time of observation.</summary>
    IntermittentHeavySnow = 74,

    /// <summary>75: Continuous fall of snowflakes, heavy at the time of observation.</summary>
    ContinuousHeavySnow = 75,

    /// <summary>76: Diamond dust (with or without fog).</summary>
    DiamondDust = 76,

    /// <summary>77: Snow grains (with or without fog).</summary>
    SnowGrains = 77,

    /// <summary>78: Isolated star-like snow crystals (with or without fog).</summary>
    SnowCrystals = 78,

    /// <summary>79: Ice pellets.</summary>
    IcePellets = 79,

    #endregion

    #region 80-90: Showers

    /// <summary>80: Rain shower(s), slight.</summary>
    SlightRainShowers = 80,

    /// <summary>81: Rain shower(s), moderate or heavy.</summary>
    ModerateOrHeavyRainShowers = 81,

    /// <summary>82: Rain shower(s), violent.</summary>
    ViolentRainShowers = 82,

    /// <summary>83: Shower(s) of rain and snow mixed, slight.</summary>
    SlightRainAndSnowShowers = 83,

    /// <summary>84: Shower(s) of rain and snow mixed, moderate or heavy.</summary>
    ModerateOrHeavyRainAndSnowShowers = 84,

    /// <summary>85: Snow shower(s), slight.</summary>
    SlightSnowShowers = 85,

    /// <summary>86: Snow shower(s), moderate or heavy.</summary>
    ModerateOrHeavySnowShowers = 86,

    /// <summary>87: Shower(s) of snow pellets or small hail, with or without rain or rain and snow mixed, slight.</summary>
    SlightSnowPelletShowers = 87,

    /// <summary>88: Shower(s) of snow pellets or small hail, with or without rain or rain and snow mixed, moderate or heavy.</summary>
    ModerateOrHeavySnowPelletShowers = 88,

    /// <summary>89: Shower(s) of hail, with or without rain or rain and snow mixed, not associated with thunder, slight.</summary>
    SlightHailShowers = 89,

    /// <summary>90: Shower(s) of hail, with or without rain or rain and snow mixed, not associated with thunder, moderate or heavy.</summary>
    ModerateOrHeavyHailShowers = 90,

    #endregion

    #region 91-99: Thunderstorm

    /// <summary>91: Slight rain at the time of observation; thunderstorm during the preceding hour but not at the time of observation.</summary>
    SlightRainAfterThunderstorm = 91,

    /// <summary>92: Moderate or heavy rain at the time of observation; thunderstorm during the preceding hour but not at the time of observation.</summary>
    ModerateOrHeavyRainAfterThunderstorm = 92,

    /// <summary>93: Slight snow, or rain and snow mixed, or hail at the time of observation; thunderstorm during the preceding hour but not at the time of observation.</summary>
    SlightSnowAfterThunderstorm = 93,

    /// <summary>94: Moderate or heavy snow, or rain and snow mixed, or hail at the time of observation; thunderstorm during the preceding hour but not at the time of observation.</summary>
    ModerateOrHeavySnowAfterThunderstorm = 94,

    /// <summary>95: Thunderstorm, slight or moderate, without hail but with rain and/or snow at the time of observation.</summary>
    Thunderstorm = 95,

    /// <summary>96: Thunderstorm, slight or moderate, with hail at the time of observation.</summary>
    ThunderstormWithSlightHail = 96,

    /// <summary>97: Thunderstorm, heavy, without hail but with rain and/or snow at the time of observation.</summary>
    HeavyThunderstorm = 97,

    /// <summary>98: Thunderstorm combined with duststorm or sandstorm at the time of observation.</summary>
    ThunderstormWithDuststorm = 98,

    /// <summary>99: Thunderstorm, heavy, with hail at the time of observation.</summary>
    ThunderstormWithHeavyHail = 99

    #endregion
}
