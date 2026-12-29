using System.Text.Json.Serialization;

namespace Patreon.Client.Models;

/// <summary>What to set on a live stream. Only the members that are set are sent.</summary>
public sealed record PatreonLiveChange
{
    /// <summary>
    /// Gets the state. A new live stream needs <see cref="PatreonLiveState.PreLive"/> or
    /// <see cref="PatreonLiveState.Live"/>.
    /// </summary>
    [JsonPropertyName("state")]
    public PatreonLiveState? State { get; init; }

    /// <summary>Gets the title.</summary>
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>Gets the description.</summary>
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>Gets when it starts; a planned live stream needs it.</summary>
    [JsonPropertyName("scheduled_for")]
    public DateTimeOffset? ScheduledFor { get; init; }

    /// <summary>Gets who may watch: ids of the campaign's <c>live_access_rules</c>.</summary>
    [JsonPropertyName("live_access_rule_ids")]
    public IReadOnlyList<long>? LiveAccessRuleIds { get; init; }
}
