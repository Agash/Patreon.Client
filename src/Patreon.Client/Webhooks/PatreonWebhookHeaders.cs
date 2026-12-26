namespace Patreon.Client.Webhooks;

/// <summary>The headers of Patreon's deliveries.</summary>
public static class PatreonWebhookHeaders
{
    /// <summary>The signature: the body's HMAC-MD5 with the webhook's secret, in hexadecimal.</summary>
    public const string Signature = "X-Patreon-Signature";

    /// <summary>What the delivery reports, for example <c>members:pledge:create</c>.</summary>
    public const string Event = "X-Patreon-Event";
}
