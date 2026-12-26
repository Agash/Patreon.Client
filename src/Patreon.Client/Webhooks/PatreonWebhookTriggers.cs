namespace Patreon.Client.Webhooks;

/// <summary>The events a webhook can report.</summary>
public static class PatreonWebhookTriggers
{
    /// <summary>Someone became a member, free members included.</summary>
    public const string MemberCreated = "members:create";

    /// <summary>A membership changed; every charge changes it.</summary>
    public const string MemberUpdated = "members:update";

    /// <summary>A membership that never had a payment was deleted.</summary>
    public const string MemberDeleted = "members:delete";

    /// <summary>A member pledged. Free and gifted memberships do not report this.</summary>
    public const string PledgeCreated = "members:pledge:create";

    /// <summary>A member moved to a higher or lower pledge.</summary>
    public const string PledgeUpdated = "members:pledge:update";

    /// <summary>A member ended their pledge.</summary>
    public const string PledgeDeleted = "members:pledge:delete";

    /// <summary>A post was published.</summary>
    public const string PostPublished = "posts:publish";

    /// <summary>A post was changed.</summary>
    public const string PostUpdated = "posts:update";

    /// <summary>A post was deleted.</summary>
    public const string PostDeleted = "posts:delete";

    /// <summary>Gets the events about members and their pledges.</summary>
    public static IReadOnlyList<string> Memberships { get; } =
    [MemberCreated, MemberUpdated, MemberDeleted, PledgeCreated, PledgeUpdated, PledgeDeleted];

    /// <summary>Gets every event.</summary>
    public static IReadOnlyList<string> All { get; } =
    [.. Memberships, PostPublished, PostUpdated, PostDeleted];
}
