using System.Text.Json.Serialization;

namespace Patreon.Client.JsonApi;

/// <summary>A link to at most one resource.</summary>
public sealed record JsonApiToOne
{
    /// <summary>Gets the linked resource; null when there is none.</summary>
    [JsonPropertyName("data")]
    public ResourceIdentifier? Data { get; init; }

    /// <summary>Gets where the linked resource can be read.</summary>
    [JsonPropertyName("links")]
    public JsonApiRelationshipLinks? Links { get; init; }
}
