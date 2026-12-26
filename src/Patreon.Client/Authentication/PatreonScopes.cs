namespace Patreon.Client.Authentication;

/// <summary>The scopes of API v2. Patreon adds new scopes to those a user granted before.</summary>
public static class PatreonScopes
{
    /// <summary>Read the signed-in user's profile.</summary>
    public const string Identity = "identity";

    /// <summary>Read the signed-in user's email address.</summary>
    public const string IdentityEmail = "identity[email]";

    /// <summary>Read every membership of the signed-in user, not only the one of the app's own campaign.</summary>
    public const string IdentityMemberships = "identity.memberships";

    /// <summary>Read the user's campaigns.</summary>
    public const string Campaigns = "campaigns";

    /// <summary>Read the members of a campaign.</summary>
    public const string Members = "campaigns.members";

    /// <summary>Read the members' email addresses.</summary>
    public const string MembersEmail = "campaigns.members[email]";

    /// <summary>Read the members' postal addresses.</summary>
    public const string MembersAddress = "campaigns.members.address";

    /// <summary>Read the posts of a campaign.</summary>
    public const string Posts = "campaigns.posts";

    /// <summary>Manage the app's webhooks of a campaign.</summary>
    public const string ManageWebhooks = "w:campaigns.webhook";

    /// <summary>Read the live streams of a campaign.</summary>
    public const string Lives = "campaigns.lives";

    /// <summary>Plan, start and end live streams.</summary>
    public const string ManageLives = "w:campaigns.lives";
}
