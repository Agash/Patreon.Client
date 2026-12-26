using System.Text.Json.Serialization;

namespace Patreon.Client.Models;

/// <summary>
/// A person's membership of a campaign. An attribute is null when it was not asked for or Patreon has no value.
/// </summary>
public sealed class MemberAttributes
{
    /// <summary>Gets the member's name.</summary>
    [JsonPropertyName("full_name")]
    public string? FullName { get; init; }

    /// <summary>
    /// Gets the member's email address. Needs the <c>campaigns.members[email]</c> scope and is only returned when asked
    /// for by name.
    /// </summary>
    [JsonPropertyName("email")]
    public string? Email { get; init; }

    /// <summary>Gets the creator's note about the member.</summary>
    [JsonPropertyName("note")]
    public string? Note { get; init; }

    /// <summary>
    /// Gets the state: <c>active_patron</c>, <c>declined_patron</c> or <c>former_patron</c>; <see langword="null"/> for
    /// someone who never paid.
    /// </summary>
    [JsonPropertyName("patron_status")]
    public string? PatronStatus { get; init; }

    /// <summary>Gets what the member's tiers are worth now, in cents of the campaign's currency.</summary>
    [JsonPropertyName("currently_entitled_amount_cents")]
    public int? CurrentlyEntitledAmountCents { get; init; }

    /// <summary>Gets what the member pays at the next charge, in cents.</summary>
    [JsonPropertyName("will_pay_amount_cents")]
    public int? WillPayAmountCents { get; init; }

    /// <summary>Gets what the member has paid the campaign so far, in cents.</summary>
    [JsonPropertyName("campaign_lifetime_support_cents")]
    public int? CampaignLifetimeSupportCents { get; init; }

    /// <summary>Gets when the member was last charged.</summary>
    [JsonPropertyName("last_charge_date")]
    public DateTimeOffset? LastChargeDate { get; init; }

    /// <summary>Gets how that charge went, for example <c>Paid</c> or <c>Declined</c>.</summary>
    [JsonPropertyName("last_charge_status")]
    public string? LastChargeStatus { get; init; }

    /// <summary>Gets when the member is charged next.</summary>
    [JsonPropertyName("next_charge_date")]
    public DateTimeOffset? NextChargeDate { get; init; }

    /// <summary>Gets the months between two charges.</summary>
    [JsonPropertyName("pledge_cadence")]
    public int? PledgeCadence { get; init; }

    /// <summary>Gets when the member's first pledge began.</summary>
    [JsonPropertyName("pledge_relationship_start")]
    public DateTimeOffset? PledgeRelationshipStart { get; init; }

    /// <summary>Gets a value indicating whether the member is on a free trial.</summary>
    [JsonPropertyName("is_free_trial")]
    public bool? IsFreeTrial { get; init; }

    /// <summary>Gets a value indicating whether someone gave the member their membership.</summary>
    [JsonPropertyName("is_gifted")]
    public bool? IsGifted { get; init; }
}
