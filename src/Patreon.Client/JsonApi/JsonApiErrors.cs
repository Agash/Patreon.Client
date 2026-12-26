using System.Text.Json.Serialization;

namespace Patreon.Client.JsonApi;

/// <summary>The body of a failed answer.</summary>
internal sealed record JsonApiErrors
{
    /// <summary>Gets what went wrong.</summary>
    [JsonPropertyName("errors")]
    public IReadOnlyList<JsonApiError>? Errors { get; init; }

    /// <summary>Gets what went wrong, when the answer comes from Patreon's edge instead of its API.</summary>
    [JsonPropertyName("detail")]
    public string? Detail { get; init; }

    /// <summary>Gets the seconds to wait, when the answer comes from the edge.</summary>
    [JsonPropertyName("retry_after_seconds")]
    public int? RetryAfterSeconds { get; init; }
}
