using System.Text.Json;
using System.Text.Json.Serialization;

namespace Xcalibur.Weather.Models.Services.Observations.Metar;

/// <summary>
/// Handles METAR fields that are declared as numeric but may arrive as a string
/// (e.g. wdir = "VRB") or as a JSON null. Non-numeric strings are treated as null.
/// </summary>
public sealed class NullableDoubleFromJsonConverter : JsonConverter<double?>
{
    public override double? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return reader.TokenType switch
        {
            JsonTokenType.Null => null,
            JsonTokenType.Number => reader.GetDouble(),
            JsonTokenType.String => double.TryParse(reader.GetString(), out var d) ? d : null,
            _ => null
        };
    }

    public override void Write(Utf8JsonWriter writer, double? value, JsonSerializerOptions options)
    {
        if (value.HasValue)
            writer.WriteNumberValue(value.Value);
        else
            writer.WriteNullValue();
    }
}
