using System.Text.Json.Serialization;

namespace Patreon.Client.JsonApi;

/// <summary>Represents a JSON:API error object.</summary>
public sealed class JsonApiError
{
    /// <summary>Gets the id of this failure, to name it to Patreon's support.</summary>
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>Gets the numeric error code.</summary>
    [JsonPropertyName("code")]
    public int? Code { get; init; }

    /// <summary>Gets the named error code.</summary>
    [JsonPropertyName("code_name")]
    public string? CodeName { get; init; }

    /// <summary>Gets a human-readable error detail.</summary>
    [JsonPropertyName("detail")]
    public string? Detail { get; init; }

    /// <summary>Gets the HTTP status code associated with the error.</summary>
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>Gets a short error title.</summary>
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>Gets the seconds to wait before the next request, when there were too many.</summary>
    [JsonPropertyName("retry_after_seconds")]
    public int? RetryAfterSeconds { get; init; }
}
