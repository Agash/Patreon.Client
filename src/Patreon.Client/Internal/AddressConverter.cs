using System.Text.Json;
using System.Text.Json.Serialization;

namespace Patreon.Client.Internal;

/// <summary>
/// Reads an address, absolute or relative to patreon.com. Patreon sends empty text where it has none, for example for
/// the picture of someone who hides their identity; that and text that is no address become null.
/// </summary>
internal sealed class AddressConverter : JsonConverter<Uri?>
{
    /// <inheritdoc/>
    public override Uri? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    ) =>
        reader.GetString() is { } address
        && !string.IsNullOrWhiteSpace(address)
        && Uri.TryCreate(address, UriKind.RelativeOrAbsolute, out Uri? uri)
            ? uri
            : null;

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, Uri? value, JsonSerializerOptions options)
    {
        if (value is null)
        {
            writer.WriteNullValue();
        }
        else
        {
            writer.WriteStringValue(value.OriginalString);
        }
    }
}
