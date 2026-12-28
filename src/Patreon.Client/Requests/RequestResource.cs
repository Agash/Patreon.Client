using System.Text.Json.Serialization;

namespace Patreon.Client.Requests;

/// <summary>A resource as it is sent.</summary>
/// <typeparam name="TAttributes">What it sets.</typeparam>
internal sealed record RequestResource<TAttributes>
{
    /// <summary>Gets the resource's type.</summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }

    /// <summary>Gets the resource to change; null creates one.</summary>
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>Gets what to set. Unset members are left out, so a change touches only what it names.</summary>
    [JsonPropertyName("attributes")]
    public required TAttributes Attributes { get; init; }

    /// <summary>Gets what a new resource belongs to.</summary>
    [JsonPropertyName("relationships")]
    public RequestRelationships? Relationships { get; init; }
}
