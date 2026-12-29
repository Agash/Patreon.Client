namespace Patreon.Client.Models;

/// <summary>How far a live stream is. It goes from planned to live to ended, and an ended one stays ended.</summary>
public enum PatreonLiveState
{
    /// <summary>A value this version does not know.</summary>
    Unknown,

    /// <summary>It is planned.</summary>
    PreLive,

    /// <summary>It is live.</summary>
    Live,

    /// <summary>It is over.</summary>
    LiveEnded,
}
