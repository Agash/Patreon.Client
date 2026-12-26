using System.Text.Json.Serialization;

namespace Patreon.Client.JsonApi;

/// <summary>Represents JSON:API document-level links.</summary>
public sealed class JsonApiLinks
{
    /// <summary>Gets the URL for the next page of results.</summary>
    [JsonPropertyName("next")]
    public string? Next { get; init; }

    /// <summary>Gets the self URL for the current document.</summary>
    [JsonPropertyName("self")]
    public string? Self { get; init; }
}
