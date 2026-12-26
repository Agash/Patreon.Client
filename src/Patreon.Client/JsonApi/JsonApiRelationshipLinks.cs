using System.Text.Json.Serialization;

namespace Patreon.Client.JsonApi;

/// <summary>Where a relationship and what it links to can be read.</summary>
/// <param name="Related">The address of the linked resources.</param>
/// <param name="Self">The address of the relationship.</param>
public sealed record JsonApiRelationshipLinks(
    [property: JsonPropertyName("related")] Uri? Related = null,
    [property: JsonPropertyName("self")] Uri? Self = null
);
