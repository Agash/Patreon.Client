using Patreon.Client.JsonApi;
using Patreon.Client.Models;

namespace Patreon.Client.Events;

/// <summary>
/// Raised when Patreon sends a pledge lifecycle event.
/// Event types: <c>members:pledge:create</c>, <c>members:pledge:update</c>, <c>members:pledge:delete</c>.
/// </summary>
/// <remarks>
/// Pledge events use the <c>member</c> resource type. The full JSON:API document is available
/// via <see cref="Document"/>, giving access to <c>data.relationships</c> (e.g. currently
/// entitled tier IDs) and side-loaded included resources.
/// Use <see cref="Patreon.Client.JsonApi.JsonApiIncludedIndex"/> to resolve included resources.
/// </remarks>
public sealed record PatreonPledgeWebhookEvent : PatreonWebhookEvent
{
    /// <summary>
    /// Gets the full JSON:API document payload from the webhook, including side-loaded
    /// relationships and included resources.
    /// </summary>
    public required JsonApiDocument<MemberAttributes>? Document { get; init; }

    /// <summary>Convenience accessor for the primary resource attributes.</summary>
    public MemberAttributes? Attributes => Document?.Data?.Attributes;

    /// <summary>
    /// Gets the IDs of the tiers the member is currently entitled to at the time of this pledge event.
    /// Extracted from <c>data.relationships.currently_entitled_tiers.data[].id</c>
    /// at parse time so callers do not need to navigate the raw JSON.
    /// </summary>
    public IReadOnlyList<string> EntitledTierIds { get; init; } = [];

    /// <summary>
    /// Gets the titles of the entitled tiers, resolved from the payload's <c>included</c> resources. A tier the
    /// payload does not include, or that has no title, is left out.
    /// </summary>
    public IReadOnlyList<string> EntitledTierTitles { get; init; } = [];

    /// <summary>
    /// Gets the member's campaign, resolved from the payload's <c>included</c> resources through the member's
    /// <c>campaign</c> relationship. Null when the webhook's scopes leave it out. Member amounts such as
    /// <see cref="MemberAttributes.WillPayAmountCents"/> are in <see cref="CampaignAttributes.Currency"/>.
    /// </summary>
    public CampaignAttributes? Campaign { get; init; }
}
