using System.Text.Json.Serialization;

namespace Patreon.Client.Authentication;

/// <summary>What Patreon answers a sign-in or a refresh with.</summary>
public sealed record PatreonToken
{
    /// <summary>Gets the token requests are signed in with.</summary>
    [JsonPropertyName("access_token")]
    public required string AccessToken { get; init; }

    /// <summary>Gets the token that gets the next one. It works once: store the new one after each refresh.</summary>
    [JsonPropertyName("refresh_token")]
    public required string RefreshToken { get; init; }

    /// <summary>Gets the seconds until the access token expires.</summary>
    [JsonPropertyName("expires_in")]
    public required int ExpiresInSeconds { get; init; }

    /// <summary>Gets the granted scopes, separated by spaces.</summary>
    [JsonPropertyName("scope")]
    public string? Scope { get; init; }

    /// <summary>Gets when the access token expires, by the clock of <see cref="PatreonOAuthClient"/>.</summary>
    [JsonIgnore]
    public DateTimeOffset ExpiresAt { get; init; }
}
