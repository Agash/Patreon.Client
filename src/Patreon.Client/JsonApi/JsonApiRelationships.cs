using System.Text.Json.Serialization;

namespace Patreon.Client.JsonApi;

/// <summary>
/// What a resource is linked to. A resource has the relationships of its type; the others are null. The linked
/// resources themselves are in the document's <c>Included</c> when the request included them.
/// </summary>
public sealed record JsonApiRelationships
{
    /// <summary>Gets a member's postal address.</summary>
    [JsonPropertyName("address")]
    public JsonApiToOne? Address { get; init; }

    /// <summary>Gets a deliverable's benefit.</summary>
    [JsonPropertyName("benefit")]
    public JsonApiToOne? Benefit { get; init; }

    /// <summary>Gets a campaign's or tier's benefits.</summary>
    [JsonPropertyName("benefits")]
    public JsonApiToMany? Benefits { get; init; }

    /// <summary>Gets the campaign the resource belongs to.</summary>
    [JsonPropertyName("campaign")]
    public JsonApiToOne? Campaign { get; init; }

    /// <summary>Gets the campaigns an address is used for.</summary>
    [JsonPropertyName("campaigns")]
    public JsonApiToMany? Campaigns { get; init; }

    /// <summary>Gets the app connection a benefit came from.</summary>
    [JsonPropertyName("campaign_installation")]
    public JsonApiToOne? CampaignInstallation { get; init; }

    /// <summary>Gets the apps connected to a campaign.</summary>
    [JsonPropertyName("campaign_installations")]
    public JsonApiToMany? CampaignInstallations { get; init; }

    /// <summary>Gets the app that created a webhook.</summary>
    [JsonPropertyName("client")]
    public JsonApiToOne? Client { get; init; }

    /// <summary>Gets a campaign's creator.</summary>
    [JsonPropertyName("creator")]
    public JsonApiToOne? Creator { get; init; }

    /// <summary>Gets the tiers a member has now.</summary>
    [JsonPropertyName("currently_entitled_tiers")]
    public JsonApiToMany? CurrentlyEntitledTiers { get; init; }

    /// <summary>Gets a benefit's deliverables.</summary>
    [JsonPropertyName("deliverables")]
    public JsonApiToMany? Deliverables { get; init; }

    /// <summary>Gets a campaign's goals.</summary>
    [JsonPropertyName("goals")]
    public JsonApiToMany? Goals { get; init; }

    /// <summary>Gets the rules a campaign's or live stream's viewers can be chosen by.</summary>
    [JsonPropertyName("live_access_rules")]
    public JsonApiToMany? LiveAccessRules { get; init; }

    /// <summary>Gets a post's files.</summary>
    [JsonPropertyName("media")]
    public JsonApiToMany? Media { get; init; }

    /// <summary>Gets the member a deliverable is for.</summary>
    [JsonPropertyName("member")]
    public JsonApiToOne? Member { get; init; }

    /// <summary>Gets a user's memberships.</summary>
    [JsonPropertyName("memberships")]
    public JsonApiToMany? Memberships { get; init; }

    /// <summary>Gets the person a pledge event is about.</summary>
    [JsonPropertyName("patron")]
    public JsonApiToOne? Patron { get; init; }

    /// <summary>Gets what happened to a member's pledge.</summary>
    [JsonPropertyName("pledge_history")]
    public JsonApiToMany? PledgeHistory { get; init; }

    /// <summary>Gets the tier an access rule or pledge event is about.</summary>
    [JsonPropertyName("tier")]
    public JsonApiToOne? Tier { get; init; }

    /// <summary>Gets a tier's picture.</summary>
    [JsonPropertyName("tier_image")]
    public JsonApiToOne? TierImage { get; init; }

    /// <summary>Gets a campaign's tiers, or those that have a benefit.</summary>
    [JsonPropertyName("tiers")]
    public JsonApiToMany? Tiers { get; init; }

    /// <summary>Gets the person a resource belongs to.</summary>
    [JsonPropertyName("user")]
    public JsonApiToOne? User { get; init; }
}
