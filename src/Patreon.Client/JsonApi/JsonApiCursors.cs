using System.Text.Json.Serialization;

namespace Patreon.Client.JsonApi;

/// <summary>Represents JSON:API pagination cursor values.</summary>
public sealed class JsonApiCursors
{
    /// <summary>Gets the cursor pointing to the next page of results.</summary>
    [JsonPropertyName("next")]
    public string? Next { get; init; }
}
