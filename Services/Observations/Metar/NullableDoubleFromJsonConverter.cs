using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.Observations.Metar;

/// <summary>
/// Handles METAR fields that are declared as numeric but may arrive as a string
/// (e.g. wdir = "VRB") or as a JSON null. Open-ended values (e.g. visib = "10+") are read as
/// their lower bound. Other non-numeric strings are treated as null.
/// </summary>
public sealed class NullableDoubleFromJsonConverter : JsonConverter<double?>
{
    /// <summary>
    /// Reads and converts the JSON to type <typeparamref>
    ///     <name>T</name>
    /// </typeparamref>
    /// </summary>
    /// <param name="reader">The reader.</param>
    /// <param name="typeToConvert">The type to convert.</param>
    /// <param name="options">An object that specifies serialization options to use.</param>
    /// <returns>
    /// The converted value.
    /// </returns>
    public override double? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return reader.TokenType switch
        {
            JsonTokenType.Null => null,
            JsonTokenType.Number => reader.GetDouble(),
            JsonTokenType.String => double.TryParse(reader.GetString()?.TrimEnd('+'), CultureInfo.InvariantCulture, out var d) ? d : null,
            _ => null
        };
    }

    /// <summary>
    /// Writes a specified value as JSON.
    /// </summary>
    /// <param name="writer">The writer to write to.</param>
    /// <param name="value">The value to convert to JSON.</param>
    /// <param name="options">An object that specifies serialization options to use.</param>
    public override void Write(Utf8JsonWriter writer, double? value, JsonSerializerOptions options)
    {
        if (value.HasValue)
        {
            writer.WriteNumberValue(value.Value);
        }
        else
        {
            writer.WriteNullValue();
        }
    }
}
