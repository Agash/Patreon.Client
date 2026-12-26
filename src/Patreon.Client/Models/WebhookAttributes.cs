using System.Text.Json.Serialization;

namespace Patreon.Client.Models;

/// <summary>A webhook. An attribute is null when it was not asked for or Patreon has no value.</summary>
public sealed class WebhookAttributes
{
    /// <summary>Gets the address Patreon posts to.</summary>
    [JsonPropertyName("uri")]
    public Uri? Uri { get; init; }

    /// <summary>Gets the events Patreon posts, from <see cref="Webhooks.PatreonWebhookTriggers"/>.</summary>
    [JsonPropertyName("triggers")]
    public IReadOnlyList<string>? Triggers { get; init; }

    /// <summary>Gets the secret the deliveries are signed with.</summary>
    [JsonPropertyName("secret")]
    public string? Secret { get; init; }

    /// <summary>
    /// Gets a value indicating whether Patreon stopped sending after repeated failures. Setting it to <see
    /// langword="false"/> sends what is waiting.
    /// </summary>
    [JsonPropertyName("paused")]
    public bool? Paused { get; init; }

    /// <summary>Gets how many deliveries failed in a row.</summary>
    [JsonPropertyName("num_consecutive_times_failed")]
    public int? NumConsecutiveTimesFailed { get; init; }

    /// <summary>Gets when Patreon last tried to deliver.</summary>
    [JsonPropertyName("last_attempted_at")]
    public DateTimeOffset? LastAttemptedAt { get; init; }
}
