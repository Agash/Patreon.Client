namespace Patreon.Client.Models;

/// <summary>How far a delivery of a benefit is.</summary>
public enum PatreonDeliveryStatus
{
    /// <summary>A value this version does not know.</summary>
    Unknown,

    /// <summary>It is still owed.</summary>
    NotDelivered,

    /// <summary>It was delivered.</summary>
    Delivered,

    /// <summary>It will not be delivered.</summary>
    WontDeliver,
}
