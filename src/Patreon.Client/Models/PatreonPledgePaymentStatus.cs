namespace Patreon.Client.Models;

/// <summary>How the payment of a pledge stands.</summary>
public enum PatreonPledgePaymentStatus
{
    /// <summary>A value this version does not know.</summary>
    Unknown,

    /// <summary>It waits to be charged.</summary>
    Queued,

    /// <summary>It is under way.</summary>
    Pending,

    /// <summary>It was paid.</summary>
    Valid,

    /// <summary>It was declined.</summary>
    Declined,

    /// <summary>It was marked as fraud.</summary>
    Fraud,

    /// <summary>It is switched off.</summary>
    Disabled,
}
