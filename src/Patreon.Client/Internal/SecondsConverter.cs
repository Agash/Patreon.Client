using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Patreon.Client.Internal;

/// <summary>Reads a duration Patreon gives in seconds, as a number or as text.</summary>
internal sealed class SecondsConverter : JsonConverter<TimeSpan>
{
    /// <inheritdoc/>
    public override TimeSpan Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        double seconds;
        if (reader.TokenType == JsonTokenType.Number)
        {
            seconds = reader.GetDouble();
        }
        else if (
            reader.TokenType != JsonTokenType.String
            || !double.TryParse(
                reader.GetString(),
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out seconds
            )
        )
        {
            throw new JsonException("The duration is not a number of seconds.");
        }

        return TimeSpan.FromSeconds(seconds);
    }

    /// <inheritdoc/>
    public override void Write(
        Utf8JsonWriter writer,
        TimeSpan value,
        JsonSerializerOptions options
    ) => writer.WriteNumberValue(value.TotalSeconds);
}
