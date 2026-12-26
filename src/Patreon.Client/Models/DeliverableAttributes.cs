using System.Text.Json.Serialization;

namespace Patreon.Client.Models;

/// <summary>
/// One delivery of a benefit to a member. An attribute is null when it was not asked for or Patreon has no value.
/// </summary>
public sealed class DeliverableAttributes
{
    /// <summary>Gets the state: <c>delivered</c>, <c>not_delivered</c> or <c>wont_deliver</c>.</summary>
    [JsonPropertyName("delivery_status")]
    public string? DeliveryStatus { get; init; }

    /// <summary>Gets when it is due.</summary>
    [JsonPropertyName("due_at")]
    public DateTimeOffset? DueAt { get; init; }

    /// <summary>Gets when it was delivered.</summary>
    [JsonPropertyName("completed_at")]
    public DateTimeOffset? CompletedAt { get; init; }
}
