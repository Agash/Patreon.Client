using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace Patreon.Client.JsonApi;

/// <summary>
/// Represents a JSON:API document containing a collection of resource objects.
/// </summary>
/// <typeparam name="TAttributes">The type of the resource attributes.</typeparam>
public sealed class JsonApiCollectionDocument<TAttributes>
    where TAttributes : class
{
    /// <summary>Gets the primary resource data collection.</summary>
    [JsonPropertyName("data")]
    public required IReadOnlyList<JsonApiResource<TAttributes>> Data { get; init; }

    /// <summary>
    /// Gets the related resources the request included; empty when there are none. <see cref="JsonApiIncludedIndex"/>
    /// finds them by relationship.
    /// </summary>
    [AllowNull]
    [JsonPropertyName("included")]
    public IReadOnlyList<JsonApiResource> Included
    {
        get => field ?? [];
        init;
    }

    /// <summary>Gets document-level metadata.</summary>
    [JsonPropertyName("meta")]
    public JsonApiMeta? Meta { get; init; }

    /// <summary>Gets document-level links.</summary>
    [JsonPropertyName("links")]
    public JsonApiLinks? Links { get; init; }
}
