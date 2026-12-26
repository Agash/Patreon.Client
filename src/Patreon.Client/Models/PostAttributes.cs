using System.Text.Json.Serialization;

namespace Patreon.Client.Models;

/// <summary>A post on a campaign. An attribute is null when it was not asked for or Patreon has no value.</summary>
public sealed class PostAttributes
{
    /// <summary>Gets the title.</summary>
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>Gets the text, which may be HTML.</summary>
    [JsonPropertyName("content")]
    public string? Content { get; init; }

    /// <summary>Gets the address, relative to patreon.com.</summary>
    [JsonPropertyName("url")]
    public Uri? Url { get; init; }

    /// <summary>Gets when the post was published.</summary>
    [JsonPropertyName("published_at")]
    public DateTimeOffset? PublishedAt { get; init; }

    /// <summary>Gets a value indicating whether everyone can read the post.</summary>
    [JsonPropertyName("is_public")]
    public bool? IsPublic { get; init; }

    /// <summary>Gets a value indicating whether patrons who pay per post are charged for the post.</summary>
    [JsonPropertyName("is_paid")]
    public bool? IsPaid { get; init; }

    /// <summary>Gets the ids of the tiers whose members can read the post.</summary>
    [JsonPropertyName("tiers")]
    public IReadOnlyList<long>? Tiers { get; init; }

    /// <summary>Gets the address of the embedded media.</summary>
    [JsonPropertyName("embed_url")]
    public Uri? EmbedUrl { get; init; }

    /// <summary>Gets what is embedded.</summary>
    [JsonPropertyName("embed_data")]
    public PostEmbedData? EmbedData { get; init; }

    /// <summary>Gets the id of the app that made the post.</summary>
    [JsonPropertyName("app_id")]
    public long? AppId { get; init; }

    /// <summary>Gets how far that app has processed the post.</summary>
    [JsonPropertyName("app_status")]
    public string? AppStatus { get; init; }
}
