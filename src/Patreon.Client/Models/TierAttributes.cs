using System.Text.Json.Serialization;

namespace Patreon.Client.Models;

/// <summary>A tier of a campaign. An attribute is null when it was not asked for or Patreon has no value.</summary>
public sealed class TierAttributes
{
    /// <summary>Gets the title.</summary>
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>Gets the description, as HTML.</summary>
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>Gets the price in cents.</summary>
    [JsonPropertyName("amount_cents")]
    public int? AmountCents { get; init; }

    /// <summary>Gets how many patrons have the tier.</summary>
    [JsonPropertyName("patron_count")]
    public int? PatronCount { get; init; }

    /// <summary>Gets how many posts the tier can read.</summary>
    [JsonPropertyName("post_count")]
    public int? PostCount { get; init; }

    /// <summary>Gets a value indicating whether the tier is published.</summary>
    [JsonPropertyName("published")]
    public bool? Published { get; init; }

    /// <summary>Gets when the tier was created.</summary>
    [JsonPropertyName("created_at")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>Gets when the tier was last changed.</summary>
    [JsonPropertyName("edited_at")]
    public DateTimeOffset? EditedAt { get; init; }

    /// <summary>Gets when the tier was published.</summary>
    [JsonPropertyName("published_at")]
    public DateTimeOffset? PublishedAt { get; init; }

    /// <summary>Gets when the tier was withdrawn.</summary>
    [JsonPropertyName("unpublished_at")]
    public DateTimeOffset? UnpublishedAt { get; init; }

    /// <summary>Gets the address to join the tier at.</summary>
    [JsonPropertyName("url")]
    public Uri? Url { get; init; }

    /// <summary>Gets the picture's address.</summary>
    [JsonPropertyName("image_url")]
    public Uri? ImageUrl { get; init; }

    /// <summary>Gets how many patrons the tier can have.</summary>
    [JsonPropertyName("user_limit")]
    public int? UserLimit { get; init; }

    /// <summary>Gets how many places are left.</summary>
    [JsonPropertyName("remaining")]
    public int? Remaining { get; init; }

    /// <summary>Gets a value indicating whether the tier needs a postal address.</summary>
    [JsonPropertyName("requires_shipping")]
    public bool? RequiresShipping { get; init; }

    /// <summary>Gets the Discord roles the tier gives.</summary>
    [JsonPropertyName("discord_role_ids")]
    public IReadOnlyList<string>? DiscordRoleIds { get; init; }
}
