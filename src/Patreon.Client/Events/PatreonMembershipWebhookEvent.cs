using Patreon.Client.JsonApi;
using Patreon.Client.Models;

namespace Patreon.Client.Events;

/// <summary>A change to a member of the campaign, with what Patreon sent along about their tiers and campaign.</summary>
public closed record PatreonMembershipWebhookEvent : PatreonWebhookEvent
{
    /// <summary>Gets the member's document as Patreon sent it. The other properties are read from it.</summary>
    public required JsonApiDocument<MemberAttributes> Document
    {
        get;
        init
        {
            ArgumentNullException.ThrowIfNull(value);
            field = value;
            JsonApiIncludedIndex included = new(value.Included);
            JsonApiRelationships? links = value.Data.Relationships;
            EntitledTierIds = links?.CurrentlyEntitledTiers?.Ids ?? [];
            EntitledTierTitles =
            [
                .. included
                    .FindAll<TierAttributes>(links?.CurrentlyEntitledTiers)
                    .Select(static tier => tier.Attributes?.Title)
                    .OfType<string>()
                    .Where(static title => !string.IsNullOrWhiteSpace(title)),
            ];
            Campaign = included.Find<CampaignAttributes>(links?.Campaign?.Data?.Id)?.Attributes;
        }
    }

    /// <summary>Gets the member's id.</summary>
    public string MemberId => Document.Data.Id;

    /// <summary>Gets the member's attributes.</summary>
    public MemberAttributes? Attributes => Document.Data.Attributes;

    /// <summary>Gets the ids of the tiers the member is entitled to.</summary>
    public IReadOnlyList<string> EntitledTierIds { get; private init; } = [];

    /// <summary>Gets the titles of those tiers, for the tiers the delivery includes.</summary>
    public IReadOnlyList<string> EntitledTierTitles { get; private init; } = [];

    /// <summary>Gets the campaign, when the delivery includes it. Its currency is the one of the member's amounts.</summary>
    public CampaignAttributes? Campaign { get; private init; }
}
