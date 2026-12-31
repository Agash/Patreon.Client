namespace Patreon.Client.Events;

/// <summary>
/// An event Patreon sent: a change to a member (<see cref="PatreonMembershipWebhookEvent"/>), to a post
/// (<see cref="PatreonPostWebhookEvent"/>), or one this library does not know
/// (<see cref="PatreonUnknownWebhookEvent"/>).
/// </summary>
public closed record PatreonWebhookEvent
{
    /// <summary>
    /// Gets the trigger the event was sent for, for example <c>members:create</c>. The known ones are in
    /// <see cref="Webhooks.PatreonWebhookTriggers"/>.
    /// </summary>
    public required string EventType { get; init; }
}
