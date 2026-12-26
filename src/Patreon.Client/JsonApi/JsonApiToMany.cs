using System.Text.Json.Serialization;

namespace Patreon.Client.JsonApi;

/// <summary>A link to any number of resources.</summary>
public sealed record JsonApiToMany
{
    /// <summary>Gets the linked resources; null when Patreon only says where to read them.</summary>
    [JsonPropertyName("data")]
    public IReadOnlyList<ResourceIdentifier>? Data { get; init; }

    /// <summary>Gets where the linked resources can be read.</summary>
    [JsonPropertyName("links")]
    public JsonApiRelationshipLinks? Links { get; init; }

    /// <summary>Gets the linked resources' ids, in the order they were sent.</summary>
    [JsonIgnore]
    public IReadOnlyList<string> Ids => [.. (Data ?? []).Select(static resource => resource.Id)];
}
