namespace Xcalibur.Weather.Models.Helpers
{
    /// <summary>
    /// Open Meteo helper methods.
    /// </summary>
    public static class AqiValueHelper
    {
        /// <summary>
        /// Gets the aqi value description and details.
        /// </summary>
        extension(int? value)
        {
            /// <summary>
            /// Gets the aqi value description.
            /// </summary>
            /// <returns></returns>
            public string GetUsAqiValueDescription()
                => value switch
                {
                    null => "Unknown",
                    <= 49 => "Good",
                    <= 99 => "Moderate",
                    <= 149 => "Unhealthy: Sensitive",
                    <= 199 => "Unhealthy",
                    <= 299 => "Very Unhealthy",
                    _ => "Hazardous"
                };

            /// <summary>
            /// Gets the aqi value details.
            /// </summary>
            /// <returns></returns>
            public string GetUsAqiValueDetails()
                => value switch
                {
                    null => "Air quality is unknown.",
                    <= 49 => "Air quality is considered satisfactory, and air pollution poses little or no risk.",
                    <= 99 => "Air quality is acceptable; however, there may be a moderate health concern for a very small number of people who are unusually sensitive to air pollution.",
                    <= 149 => "Members of sensitive groups may experience health effects. The general public is not likely to be affected.",
                    <= 199 => "Everyone may begin to experience health effects; members of sensitive groups may experience more serious health effects.",
                    <= 299 => "Health warnings of emergency conditions. The entire population is more likely to be affected.",
                    _ => "Health alert: everyone may experience more serious health effects."
                };

            /// <summary>
            /// Gets the aqi value description.
            /// </summary>
            /// <returns></returns>
            public string GetEuAqiValueDescription()
                => value switch
                {
                    null => "Unknown",
                    <= 19 => "Good",
                    <= 39 => "Fair",
                    <= 59 => "Moderate",
                    <= 79 => "Poor",
                    <= 99 => "Very Poor",
                    _ => "Extremely Poor"
                };

            /// <summary>
            /// Gets the aqi value details.
            /// </summary>
            /// <returns></returns>
            public string GetEuAqiValueDetails()
                => value switch
                {
                    null => "Air quality is unknown.",
                    <= 19 => "Air quality is good; air pollution poses little or no risk.",
                    <= 39 => "Air quality is acceptable, though very sensitive people may notice minor effects.",
                    <= 59 => "Sensitive groups may experience health effects, but the general public is unlikely to be affected.",
                    <= 79 => "Sensitive groups may experience more serious health effects, and some of the general public may also be affected.",
                    <= 99 => "Air quality is very poor; health effects are likely for the entire population.",
                    _ => "Air quality is extremely poor; health effects are very likely for the entire population."
                };
        }
    }
}
