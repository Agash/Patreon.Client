namespace Patreon.Client.Options;

/// <summary>
/// Configuration options for the Patreon API REST client.
/// </summary>
public sealed class PatreonClientOptions
{
    /// <summary>
    /// Gets or sets the access token requests are signed in with: the creator's token of the app, or one from
    /// <see cref="Authentication.PatreonOAuthClient"/>. Null when only webhooks are received.
    /// </summary>
    public string? AccessToken { get; set; }
}
