using Patreon.Client.JsonApi;
using Patreon.Client.Models;

namespace Patreon.Client.Events;

/// <summary>A change to a member of the campaign, with what Patreon sent along about their tiers and campaign.</summary>
public closed record PatreonMembershipWebhookEvent : PatreonWebhookEvent
{
    /// <summary>Gets the member's document as Patreon sent it.</summary>
    public required JsonApiDocument<MemberAttributes>? Document { get; init; }

    /// <summary>Gets the member's attributes.</summary>
    public MemberAttributes? Attributes => Document?.Data?.Attributes;

    /// <summary>Gets the ids of the tiers the member is entitled to.</summary>
    public IReadOnlyList<string> EntitledTierIds { get; init; } = [];

    /// <summary>Gets the titles of those tiers, for the tiers the delivery includes.</summary>
    public IReadOnlyList<string> EntitledTierTitles { get; init; } = [];

    /// <summary>Gets the campaign, when the delivery includes it. Its currency is the one of the member's amounts.</summary>
    public CampaignAttributes? Campaign { get; init; }
}
