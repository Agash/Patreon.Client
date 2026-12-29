namespace Patreon.Client.Models;

/// <summary>Whether a member pays.</summary>
public enum PatreonPatronStatus
{
    /// <summary>A value this version does not know.</summary>
    Unknown,

    /// <summary>The member pays.</summary>
    ActivePatron,

    /// <summary>The member's last payment was declined.</summary>
    DeclinedPatron,

    /// <summary>The member stopped paying.</summary>
    FormerPatron,
}
