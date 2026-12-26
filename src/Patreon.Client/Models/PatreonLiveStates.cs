namespace Patreon.Client.Models;

/// <summary>The states of a live stream. It goes from planned to live to ended, and an ended one stays ended.</summary>
public static class PatreonLiveStates
{
    /// <summary>It is planned.</summary>
    public const string Planned = "pre_live";

    /// <summary>It is live.</summary>
    public const string Live = "live";

    /// <summary>It is over.</summary>
    public const string Ended = "live_ended";
}
