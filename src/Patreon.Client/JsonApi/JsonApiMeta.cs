using System.Text.Json.Serialization;

namespace Patreon.Client.JsonApi;

/// <summary>Represents JSON:API document-level metadata.</summary>
public sealed class JsonApiMeta
{
    /// <summary>Gets pagination information.</summary>
    [JsonPropertyName("pagination")]
    public JsonApiPagination? Pagination { get; init; }
}
