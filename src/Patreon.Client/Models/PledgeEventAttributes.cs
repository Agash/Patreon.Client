using System.Text.Json.Serialization;

namespace Patreon.Client.Models;

/// <summary>
/// One change or charge in a member's history. An attribute is null when it was not asked for or Patreon has no value.
/// </summary>
public sealed class PledgeEventAttributes
{
    /// <summary>
    /// Gets what happened: <c>pledge_start</c>, <c>pledge_upgrade</c>, <c>pledge_downgrade</c>, <c>pledge_delete</c> or
    /// <c>subscription</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>Gets when it happened.</summary>
    [JsonPropertyName("date")]
    public DateTimeOffset? Date { get; init; }

    /// <summary>Gets the amount, in cents of <see cref="CurrencyCode"/>.</summary>
    [JsonPropertyName("amount_cents")]
    public int? AmountCents { get; init; }

    /// <summary>Gets the patron's currency.</summary>
    [JsonPropertyName("currency_code")]
    public string? CurrencyCode { get; init; }

    /// <summary>Gets the state of the payment, for example <c>Paid</c>, <c>Declined</c> or <c>Refunded</c>.</summary>
    [JsonPropertyName("payment_status")]
    public string? PaymentStatus { get; init; }

    /// <summary>Gets the state of the pledge's payment, for example <c>valid</c> or <c>declined</c>.</summary>
    [JsonPropertyName("pledge_payment_status")]
    public string? PledgePaymentStatus { get; init; }

    /// <summary>Gets the id of the tier it is about.</summary>
    [JsonPropertyName("tier_id")]
    public string? TierId { get; init; }

    /// <summary>Gets the title of that tier.</summary>
    [JsonPropertyName("tier_title")]
    public string? TierTitle { get; init; }
}
