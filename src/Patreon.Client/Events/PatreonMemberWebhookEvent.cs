namespace Patreon.Client.Events;

/// <summary>
/// <c>members:create</c>, <c>members:update</c> or <c>members:delete</c>: any change to a member, charges and free
/// followers included.
/// </summary>
public sealed record PatreonMemberWebhookEvent : PatreonMembershipWebhookEvent;
