using System.Text.Json.Serialization;

namespace Patreon.Client.Requests;

/// <summary>What a webhook request sets.</summary>
internal sealed record WebhookRequestAttributes
{
    /// <summary>Gets whether deliveries are paused.</summary>
    [JsonPropertyName("paused")]
    public bool? Paused { get; init; }

    /// <summary>Gets the address deliveries go to.</summary>
    [JsonPropertyName("uri")]
    public Uri? Uri { get; init; }

    /// <summary>Gets the events to deliver.</summary>
    [JsonPropertyName("triggers")]
    public IReadOnlyList<string>? Triggers { get; init; }
}
