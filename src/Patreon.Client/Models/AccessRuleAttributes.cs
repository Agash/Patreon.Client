using System.Text.Json.Serialization;

namespace Patreon.Client.Models;

/// <summary>
/// Who may see something: a tier's members, every patron or everyone. An attribute is null when it was not asked for or
/// Patreon has no value.
/// </summary>
public sealed class AccessRuleAttributes
{
    /// <summary>Gets the kind of rule, for example <c>tier</c> or <c>patron</c>.</summary>
    [JsonPropertyName("access_rule_type")]
    public string? AccessRuleType { get; init; }
}
