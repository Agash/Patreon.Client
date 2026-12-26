namespace Patreon.Client.Events;

/// <summary>
/// <c>members:pledge:create</c>, <c>members:pledge:update</c> or <c>members:pledge:delete</c>: a member's pledge was
/// made, changed or canceled.
/// </summary>
public sealed record PatreonPledgeWebhookEvent : PatreonMembershipWebhookEvent;
