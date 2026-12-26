using System.Text.Json.Serialization;

namespace Patreon.Client.Models;

/// <summary>A live stream on Patreon. An attribute is null when it was not asked for or Patreon has no value.</summary>
public sealed class LiveAttributes
{
    /// <summary>Gets the title.</summary>
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>Gets the description.</summary>
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>Gets the state, one of <see cref="PatreonLiveStates"/>.</summary>
    [JsonPropertyName("state")]
    public string? State { get; init; }

    /// <summary>Gets when it is planned to start.</summary>
    [JsonPropertyName("scheduled_for")]
    public DateTimeOffset? ScheduledFor { get; init; }

    /// <summary>Gets the address to send the stream to.</summary>
    [JsonPropertyName("rtmp_url")]
    public Uri? RtmpUrl { get; init; }

    /// <summary>Gets the key to send the stream with.</summary>
    [JsonPropertyName("stream_key")]
    public string? StreamKey { get; init; }
}
