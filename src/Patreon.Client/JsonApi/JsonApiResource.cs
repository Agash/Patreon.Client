using System.Text.Json.Serialization;

namespace Patreon.Client.JsonApi;

/// <summary>
/// A resource. Its attributes are in the derived type: <see cref="JsonApiResource{TAttributes}"/> for the types this
/// library knows and <see cref="JsonApiUnknownResource"/> for others.
/// </summary>
[JsonConverter(typeof(JsonApiResourceConverter))]
public abstract class JsonApiResource
{
    /// <summary>Gets the resource's id.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>Gets the resource's type, for example <c>member</c>.</summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }

    /// <summary>Gets what the resource is linked to.</summary>
    [JsonPropertyName("relationships")]
    public JsonApiRelationships? Relationships { get; init; }
}
