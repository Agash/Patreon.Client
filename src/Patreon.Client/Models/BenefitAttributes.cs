using System.Text.Json;
using System.Text.Json.Serialization;

namespace Patreon.Client.Models;

/// <summary>
/// What members get for a tier. An attribute is null when it was not asked for or Patreon has no value.
/// </summary>
public sealed class BenefitAttributes
{
    /// <summary>Gets the title.</summary>
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>Gets the description.</summary>
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>Gets the kind of benefit, for example <c>custom</c>.</summary>
    [JsonPropertyName("benefit_type")]
    public string? BenefitType { get; init; }

    /// <summary>
    /// Gets when its deliverables are due, for example <c>eom_monthly</c> or <c>one_time_immediate</c>.
    /// </summary>
    [JsonPropertyName("rule_type")]
    public string? RuleType { get; init; }

    /// <summary>Gets when the benefit was created.</summary>
    [JsonPropertyName("created_at")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>Gets a value indicating whether the benefit is published.</summary>
    [JsonPropertyName("is_published")]
    public bool? IsPublished { get; init; }

    /// <summary>Gets a value indicating whether the benefit was deleted.</summary>
    [JsonPropertyName("is_deleted")]
    public bool? IsDeleted { get; init; }

    /// <summary>Gets a value indicating whether the benefit is closed to new patrons.</summary>
    [JsonPropertyName("is_ended")]
    public bool? IsEnded { get; init; }

    /// <summary>Gets how many tiers have the benefit.</summary>
    [JsonPropertyName("tiers_count")]
    public int? TiersCount { get; init; }

    /// <summary>Gets how many deliverables are due today.</summary>
    [JsonPropertyName("deliverables_due_today_count")]
    public int? DeliverablesDueTodayCount { get; init; }

    /// <summary>Gets how many deliverables were delivered.</summary>
    [JsonPropertyName("delivered_deliverables_count")]
    public int? DeliveredDeliverablesCount { get; init; }

    /// <summary>Gets how many deliverables are still to be delivered.</summary>
    [JsonPropertyName("not_delivered_deliverables_count")]
    public int? NotDeliveredDeliverablesCount { get; init; }

    /// <summary>Gets when the next deliverable is due.</summary>
    [JsonPropertyName("next_deliverable_due_date")]
    public DateTimeOffset? NextDeliverableDueDate { get; init; }

    /// <summary>Gets the benefit's id in the app that manages it.</summary>
    [JsonPropertyName("app_external_id")]
    public string? AppExternalId { get; init; }

    /// <summary>Gets what the app that manages the benefit stored with it, in a shape only that app knows.</summary>
    [JsonPropertyName("app_meta")]
    public JsonElement? AppMeta { get; init; }
}
