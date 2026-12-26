namespace Patreon.Client.Webhooks;

/// <summary>How the deliveries of one webhook are verified.</summary>
public sealed class PatreonWebhookOptions
{
    /// <summary>
    /// Gets the secret the deliveries are signed with. Patreon shows it in the creator portal and returns it for
    /// webhooks registered through the API.
    /// </summary>
    public required string WebhookSecret { get; init; }
}
