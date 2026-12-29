namespace Patreon.Client.Models;

/// <summary>What happened in a member's history.</summary>
public enum PatreonPledgeEventType
{
    /// <summary>A value this version does not know.</summary>
    Unknown,

    /// <summary>The member began to pay.</summary>
    PledgeStart,

    /// <summary>The member pays more.</summary>
    PledgeUpgrade,

    /// <summary>The member pays less.</summary>
    PledgeDowngrade,

    /// <summary>The member stopped paying.</summary>
    PledgeDelete,

    /// <summary>The member was charged.</summary>
    Subscription,
}
