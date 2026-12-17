namespace Xcalibur.Weather.Models.Implementation.Condition;

/// <summary>
/// Represents the result of resolving the current weather condition
/// </summary>
public sealed class ConditionResolutionResult
{
    /// <summary>
    /// Gets the current weather code.
    /// </summary>
    /// <value>
    /// The current weather code.
    /// </value>
    public int? CurrentWeatherCode { get; init; }

    /// <summary>
    /// Gets the current confidence.
    /// </summary>
    /// <value>
    /// The current confidence.
    /// </value>
    public double CurrentConfidence { get; init; }

    /// <summary>
    /// Gets the developing weather code.
    /// </summary>
    /// <value>
    /// The developing weather code.
    /// </value>
    public int? DevelopingWeatherCode { get; init; }

    /// <summary>
    /// Gets the developing confidence.
    /// </summary>
    /// <value>
    /// The developing confidence.
    /// </value>
    public double DevelopingConfidence { get; init; }

    /// <summary>
    /// Gets a value indicating whether [sources disagree].
    /// </summary>
    /// <value>
    ///   <c>true</c> if [sources disagree]; otherwise, <c>false</c>.
    /// </value>
    public bool SourcesDisagree { get; init; }

    /// <summary>
    /// Gets the quality score.
    /// </summary>
    /// <value>
    /// The quality score.
    /// </value>
    public double QualityScore { get; init; }

    /// <summary>
    /// Gets the trend.
    /// </summary>
    /// <value>
    /// The trend.
    /// </value>
    public WeatherTrend Trend { get; init; }

    /// <summary>
    /// Gets a value indicating whether this instance is observed.
    /// </summary>
    /// <value>
    ///   <c>true</c> if this instance is observed; otherwise, <c>false</c>.
    /// </value>
    public bool IsObserved { get; init; }
}