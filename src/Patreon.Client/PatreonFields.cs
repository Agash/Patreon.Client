using System.Text.Json.Serialization.Metadata;

namespace Patreon.Client;

/// <summary>
/// The attributes of each resource type, as the models in <see cref="Models"/> declare them. API v2 returns no
/// attribute that is not asked for, so a request asks for these unless its <see cref="PatreonSelection"/> names
/// others. The email addresses are left out: they need scopes of their own.
/// </summary>
public static class PatreonFields
{
    /// <summary>Gets the attributes of the type <c>address</c>.</summary>
    public static IReadOnlyList<string> Address { get; } =
        Of(PatreonJsonContext.Default.AddressAttributes);

    /// <summary>Gets the attributes of the type <c>access-rule</c>.</summary>
    public static IReadOnlyList<string> AccessRule { get; } =
        Of(PatreonJsonContext.Default.AccessRuleAttributes);

    /// <summary>Gets the attributes of the type <c>benefit</c>.</summary>
    public static IReadOnlyList<string> Benefit { get; } =
        Of(PatreonJsonContext.Default.BenefitAttributes);

    /// <summary>Gets the attributes of the type <c>campaign</c>.</summary>
    public static IReadOnlyList<string> Campaign { get; } =
        Of(PatreonJsonContext.Default.CampaignAttributes);

    /// <summary>Gets the attributes of the type <c>deliverable</c>.</summary>
    public static IReadOnlyList<string> Deliverable { get; } =
        Of(PatreonJsonContext.Default.DeliverableAttributes);

    /// <summary>Gets the attributes of the type <c>live</c>.</summary>
    public static IReadOnlyList<string> Live { get; } =
        Of(PatreonJsonContext.Default.LiveAttributes);

    /// <summary>Gets the attributes of the type <c>media</c>.</summary>
    public static IReadOnlyList<string> Media { get; } =
        Of(PatreonJsonContext.Default.MediaAttributes);

    /// <summary>Gets the attributes of the type <c>member</c>.</summary>
    public static IReadOnlyList<string> Member { get; } =
        Of(PatreonJsonContext.Default.MemberAttributes);

    /// <summary>Gets the attributes of the type <c>pledge-event</c>.</summary>
    public static IReadOnlyList<string> PledgeEvent { get; } =
        Of(PatreonJsonContext.Default.PledgeEventAttributes);

    /// <summary>Gets the attributes of the type <c>post</c>.</summary>
    public static IReadOnlyList<string> Post { get; } =
        Of(PatreonJsonContext.Default.PostAttributes);

    /// <summary>Gets the attributes of the type <c>tier</c>.</summary>
    public static IReadOnlyList<string> Tier { get; } =
        Of(PatreonJsonContext.Default.TierAttributes);

    /// <summary>Gets the attributes of the type <c>user</c>.</summary>
    public static IReadOnlyList<string> User { get; } =
        Of(PatreonJsonContext.Default.UserAttributes);

    /// <summary>Gets the attributes of the type <c>webhook</c>.</summary>
    public static IReadOnlyList<string> Webhook { get; } =
        Of(PatreonJsonContext.Default.WebhookAttributes);

    /// <summary>The attributes of a resource type.</summary>
    /// <param name="type">The type, for example <c>pledge-event</c>.</param>
    /// <returns>Its attributes; none for a type this library does not know.</returns>
    public static IReadOnlyList<string> Of(string type) =>
        type switch
        {
            "address" => Address,
            "access-rule" => AccessRule,
            "benefit" => Benefit,
            "campaign" => Campaign,
            "deliverable" => Deliverable,
            "live" => Live,
            "media" => Media,
            "member" => Member,
            "pledge-event" => PledgeEvent,
            "post" => Post,
            "tier" => Tier,
            "user" => User,
            "webhook" => Webhook,
            _ => [],
        };

    /// <summary>The type of the resources a relationship points to.</summary>
    /// <param name="relationship">The relationship, for example <c>currently_entitled_tiers</c>.</param>
    /// <returns>The type; null for a relationship this library does not know.</returns>
    internal static string? TypeOf(string relationship) =>
        relationship switch
        {
            "address" => "address",
            "benefit" or "benefits" => "benefit",
            "campaign" or "campaigns" => "campaign",
            "creator" or "patron" or "user" => "user",
            "currently_entitled_tiers" or "tier" or "tiers" => "tier",
            "deliverables" => "deliverable",
            "live_access_rules" => "access-rule",
            "member" or "memberships" => "member",
            "pledge_history" => "pledge-event",
            "media" or "tier_image" => "media",
            _ => null,
        };

    private static IReadOnlyList<string> Of(JsonTypeInfo model) =>
        [
            .. model
                .Properties.Select(static property => property.Name)
                .Where(static name => name != "email"),
        ];
}
