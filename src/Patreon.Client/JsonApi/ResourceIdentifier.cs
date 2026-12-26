using System.Text.Json.Serialization;

namespace Patreon.Client.JsonApi;

/// <summary>A resource by type and id.</summary>
/// <param name="Type">The resource's type.</param>
/// <param name="Id">The resource's id.</param>
public sealed record ResourceIdentifier(
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("id")] string Id
);
