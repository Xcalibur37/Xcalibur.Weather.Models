using System.Text.Json.Serialization;
using Xcalibur.Extensions.MVVM.V2.Models;

namespace Xcalibur.Weather.Models.Implementation.WeatherForecast
{
    /// <summary>
    /// Base class for forecast point.
    /// </summary>
    /// <seealso cref="ModelBase" />
    public abstract class BaseForecastPoint : ModelBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the date time.
        /// </summary>
        /// <value>
        /// The date time.
        /// </value>
        public string? DateValue { get; set; }

        /// <summary>
        /// Gets or sets the time zone.
        /// </summary>
        /// <value>
        /// The time zone.
        /// </value>
        public string? TimeZone { get; set; }

        /// <summary>
        /// Gets or sets the weather code.
        /// </summary>
        /// <value>
        /// The weather code.
        /// </value>
        public int? WeatherCode { get; set; }

        /// <summary>
        /// Gets or sets the is day time.
        /// </summary>
        /// <value>
        /// The is day time.
        /// </value>
        public bool IsDayTime { get; set; } = true;

        /// <summary>
        /// Gets or sets the is current date.
        /// </summary>
        /// <value>
        /// The is current date.
        /// </value>
        public bool IsCurrent { get; set; } = false;

        #endregion

        #region Methods

        /// <summary>
        /// Safely retrieves a value from an array at the specified index.
        /// Handles null arrays, out-of-bounds indices, and NaN values.
        /// If the retrieved value is null or NaN, returns the current value to preserve existing data.
        /// </summary>
        /// <param name="array">The array to retrieve the value from.</param>
        /// <param name="index">The index of the value.</param>
        /// <param name="currentValue">The current value to return if the array value is null, out of bounds, or NaN.</param>
        /// <returns>The value at the index, or currentValue if the array is null, index is out of bounds, or value is NaN.</returns>
        protected static double? GetValueAtIndex(double[]? array, int index, double? currentValue = null)
        {
            if (array == null || index < 0 || index >= array.Length) return currentValue;

            // Check for NaN values and return current value if found
            var value = array[index];
            return double.IsNaN(value) ? currentValue : value;
        }

        /// <summary>
        /// Safely retrieves a value from an array of nullable doubles at the specified index.
        /// Handles null arrays, out-of-bounds indices, null values, and NaN values.
        /// If the retrieved value is null or NaN, returns the current value to preserve existing data.
        /// </summary>
        /// <param name="array">The array to retrieve the value from.</param>
        /// <param name="index">The index of the value.</param>
        /// <param name="currentValue">The current value to return if the array value is null, out of bounds, or NaN.</param>
        /// <returns>The value at the index, or currentValue if the array is null, index is out of bounds, value is null, or value is NaN.</returns>
        protected static double? GetValueAtIndex(double?[]? array, int index, double? currentValue = null)
        {
            if (array == null || index < 0 || index >= array.Length) return currentValue;

            // Check for null values and return current value if found
            var value = array[index];
            return value == null ? currentValue : double.IsNaN(value.Value) ? currentValue : value;
        }

        /// <summary>
        /// Safely retrieves a value from an array at the specified index.
        /// Handles null arrays and out-of-bounds indices.
        /// If the retrieved value is null, returns the current value to preserve existing data.
        /// </summary>
        /// <param name="array">The array to retrieve the value from.</param>
        /// <param name="index">The index of the value.</param>
        /// <param name="currentValue">The current value to return if the array value is null or out of bounds.</param>
        /// <returns>The value at the index, or currentValue if the array is null or index is out of bounds.</returns>
        protected static int? GetValueAtIndex(int[]? array, int index, int? currentValue = null) => 
            array == null || index < 0 || index >= array.Length ? currentValue : array[index];

        /// <summary>
        /// Safely retrieves a value from an array of nullable ints at the specified index.
        /// Handles null arrays, out-of-bounds indices, and null values.
        /// If the retrieved value is null, returns the current value to preserve existing data.
        /// </summary>
        /// <param name="array">The array to retrieve the value from.</param>
        /// <param name="index">The index of the value.</param>
        /// <param name="currentValue">The current value to return if the array value is null, out of bounds, or null.</param>
        /// <returns>The value at the index, or currentValue if the array is null, index is out of bounds, or value is null.</returns>
        protected static int? GetValueAtIndex(int?[]? array, int index, int? currentValue = null) => 
            array == null || index < 0 || index >= array.Length ? currentValue : array[index] ?? currentValue;

        /// <summary>
        /// Safely retrieves a value from an array at the specified index.
        /// Handles null arrays and out-of-bounds indices.
        /// If the retrieved value is null, returns the current value to preserve existing data.
        /// </summary>
        /// <param name="array">The array to retrieve the value from.</param>
        /// <param name="index">The index of the value.</param>
        /// <param name="currentValue">The current value to return if the array value is null or out of bounds.</param>
        /// <returns>The value at the index, or currentValue if the array is null, index is out of bounds, or value is null.</returns>
        protected static string? GetValueAtIndex(string?[]? array, int index, string? currentValue = null) => 
            array == null || index < 0 || index >= array.Length ? currentValue : array[index] ?? currentValue;

        #endregion
    }
}
