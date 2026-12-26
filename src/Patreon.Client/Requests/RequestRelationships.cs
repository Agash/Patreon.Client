using System.Text.Json.Serialization;

namespace Patreon.Client.Requests;

/// <summary>What a new resource belongs to.</summary>
/// <param name="Campaign">The campaign.</param>
internal sealed record RequestRelationships(
    [property: JsonPropertyName("campaign")] RelatedResource Campaign
);
