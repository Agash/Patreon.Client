namespace Patreon.Client.Models;

/// <summary>How a charge went.</summary>
public enum PatreonPaymentStatus
{
    /// <summary>A value this version does not know.</summary>
    Unknown,

    /// <summary>It was paid.</summary>
    Paid,

    /// <summary>It was declined.</summary>
    Declined,

    /// <summary>It was deleted.</summary>
    Deleted,

    /// <summary>It is under way.</summary>
    Pending,

    /// <summary>It was refunded.</summary>
    Refunded,

    /// <summary>It was marked as fraud.</summary>
    Fraud,

    /// <summary>Patreon refunded it.</summary>
    RefundedByPatreon,

    /// <summary>Something else, which Patreon does not name.</summary>
    Other,

    /// <summary>A part of it was refunded.</summary>
    PartiallyRefunded,

    /// <summary>It is a free trial, so nothing was charged.</summary>
    FreeTrial,

    /// <summary>A refund is under way.</summary>
    RefundPending,

    /// <summary>A refund was declined.</summary>
    RefundDeclined,
}
