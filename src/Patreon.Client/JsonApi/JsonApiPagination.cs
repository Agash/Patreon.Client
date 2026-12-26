using System.Text.Json.Serialization;

namespace Patreon.Client.JsonApi;

/// <summary>Represents JSON:API pagination metadata.</summary>
public sealed class JsonApiPagination
{
    /// <summary>Gets the total number of resources.</summary>
    [JsonPropertyName("total")]
    public int Total { get; init; }

    /// <summary>Gets the pagination cursors.</summary>
    [JsonPropertyName("cursors")]
    public JsonApiCursors? Cursors { get; init; }
}
