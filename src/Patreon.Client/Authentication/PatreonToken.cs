namespace Patreon.Client.Authentication;

/// <summary>What Patreon signs requests in with, and when it ends.</summary>
public sealed record PatreonToken
{
    /// <summary>Gets the token requests are signed in with.</summary>
    public required string AccessToken { get; init; }

    /// <summary>Gets when the access token expires, by the clock of <see cref="PatreonOAuthClient"/>.</summary>
    public required DateTimeOffset ExpiresAt { get; init; }

    /// <summary>Gets the token that gets the next one. It works once: store the new one after each refresh.</summary>
    public required string RefreshToken { get; init; }

    /// <summary>Gets what the user allowed, from <see cref="PatreonScopes"/>; empty when Patreon does not say.</summary>
    public IReadOnlyList<string> Scopes { get; init; } = [];

    /// <summary>Returns the token without its secrets.</summary>
    /// <returns>When it expires.</returns>
    public override string ToString() => $"{nameof(PatreonToken)} {{ ExpiresAt = {ExpiresAt:O} }}";
}
