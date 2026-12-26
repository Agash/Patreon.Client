using System.Text.Json;
using System.Text.Json.Serialization;

namespace Patreon.Client.JsonApi;

/// <summary>A resource of a type this library does not know, or whose attributes do not fit the known type.</summary>
public sealed class JsonApiUnknownResource : JsonApiResource
{
    /// <summary>Gets the attributes as Patreon sent them; nothing says what they are.</summary>
    [JsonPropertyName("attributes")]
    public JsonElement? Attributes { get; init; }
}
