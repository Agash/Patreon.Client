using System.Text.Json.Serialization;

namespace Patreon.Client.Models;

/// <summary>An account a person linked to Patreon.</summary>
/// <param name="UserId">The person's id on that service.</param>
/// <param name="Url">The person's page there.</param>
/// <param name="Scopes">What Patreon may read there.</param>
public sealed record SocialConnection(
    [property: JsonPropertyName("user_id")] string? UserId = null,
    [property: JsonPropertyName("url")] Uri? Url = null,
    [property: JsonPropertyName("scopes")] IReadOnlyList<string>? Scopes = null
);
