using System.Text.Json;

namespace Patreon.Client.Events;

/// <summary>An event of a type this library does not know.</summary>
public sealed record PatreonUnknownWebhookEvent : PatreonWebhookEvent
{
    /// <summary>Gets the whole delivery.</summary>
    public required JsonElement Payload { get; init; }
}
