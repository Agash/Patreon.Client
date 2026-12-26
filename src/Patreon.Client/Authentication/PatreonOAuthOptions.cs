namespace Patreon.Client.Authentication;

/// <summary>An app registered at <c>https://www.patreon.com/portal/registration/register-clients</c>.</summary>
public sealed class PatreonOAuthOptions
{
    /// <summary>Gets the client ID.</summary>
    public required string ClientId { get; init; }

    /// <summary>Gets the client secret.</summary>
    public required string ClientSecret { get; init; }

    /// <summary>Gets the address Patreon returns the user to; one of those registered for the app.</summary>
    public required Uri RedirectUri { get; init; }
}
