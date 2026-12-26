using Patreon.Client.JsonApi;
using Patreon.Client.Models;

namespace Patreon.Client.Abstractions;

/// <summary>
/// Calls Patreon's API v2. A request Patreon refuses throws a <see cref="PatreonApiException"/>. Related resources
/// that a request includes are resolved with <see cref="JsonApiIncludedIndex"/>.
/// </summary>
public interface IPatreonApiClient
{
    /// <summary>Reads the signed-in user. Needs the <c>identity</c> scope.</summary>
    /// <param name="selection">What to return; null returns every documented attribute and nothing related.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The user.</returns>
    Task<JsonApiDocument<UserAttributes>> GetIdentityAsync(
        PatreonSelection? selection = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>Reads the signed-in user's campaigns; a creator has one. Needs the <c>campaigns</c> scope.</summary>
    /// <param name="selection">What to return; null returns every documented attribute and nothing related.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The campaigns.</returns>
    Task<JsonApiCollectionDocument<CampaignAttributes>> GetCampaignsAsync(
        PatreonSelection? selection = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>Reads a campaign. Needs the <c>campaigns</c> scope.</summary>
    /// <param name="campaignId">The campaign's id.</param>
    /// <param name="selection">What to return; null returns every documented attribute and nothing related.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The campaign.</returns>
    Task<JsonApiDocument<CampaignAttributes>> GetCampaignAsync(
        string campaignId,
        PatreonSelection? selection = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>Reads a campaign's tiers. Needs the <c>campaigns</c> scope.</summary>
    /// <param name="campaignId">The campaign's id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The tiers.</returns>
    Task<IReadOnlyList<JsonApiResource<TierAttributes>>> GetCampaignTiersAsync(
        string campaignId,
        CancellationToken cancellationToken = default
    );

    /// <summary>Reads a campaign's benefits. Needs the <c>campaigns</c> scope.</summary>
    /// <param name="campaignId">The campaign's id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The benefits.</returns>
    Task<IReadOnlyList<JsonApiResource<BenefitAttributes>>> GetCampaignBenefitsAsync(
        string campaignId,
        CancellationToken cancellationToken = default
    );

    /// <summary>Reads a campaign's members page by page. Needs the <c>campaigns.members</c> scope.</summary>
    /// <param name="campaignId">The campaign's id.</param>
    /// <param name="selection">What to return; null returns every documented attribute and nothing related.</param>
    /// <param name="pageSize">How many a page has; null leaves it to Patreon, which allows up to 1000.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The pages, each with the related resources of its members.</returns>
    IAsyncEnumerable<JsonApiCollectionDocument<MemberAttributes>> GetCampaignMembersAsync(
        string campaignId,
        PatreonSelection? selection = null,
        int? pageSize = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>Reads a member. Needs the <c>campaigns.members</c> scope.</summary>
    /// <param name="memberId">The member's id.</param>
    /// <param name="selection">What to return; null returns every documented attribute and nothing related.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The member.</returns>
    Task<JsonApiDocument<MemberAttributes>> GetMemberAsync(
        string memberId,
        PatreonSelection? selection = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>Reads a campaign's posts page by page. Needs the <c>campaigns.posts</c> scope.</summary>
    /// <param name="campaignId">The campaign's id.</param>
    /// <param name="selection">What to return; null returns every documented attribute and nothing related.</param>
    /// <param name="pageSize">How many a page has; null leaves it to Patreon, which allows up to 1000.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The pages, each with the related resources of its posts.</returns>
    IAsyncEnumerable<JsonApiCollectionDocument<PostAttributes>> GetCampaignPostsAsync(
        string campaignId,
        PatreonSelection? selection = null,
        int? pageSize = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>Reads a post. Needs the <c>campaigns.posts</c> scope.</summary>
    /// <param name="postId">The post's id.</param>
    /// <param name="selection">What to return; null returns every documented attribute and nothing related.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The post.</returns>
    Task<JsonApiDocument<PostAttributes>> GetPostAsync(
        string postId,
        PatreonSelection? selection = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Plans or starts a live stream. Patreon offers this to selected apps so far; it needs the <c>w:campaigns.lives</c>
    /// scope and a campaign that is eligible for live streams.
    /// </summary>
    /// <param name="live">The live stream; its state says whether it is planned or starts now.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The live stream.</returns>
    Task<JsonApiDocument<LiveAttributes>> CreateLiveAsync(
        PatreonLiveChange live,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Reads a live stream, the address and key to send it to included. Needs the <c>campaigns.lives</c> scope.
    /// </summary>
    /// <param name="liveId">The live stream's id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The live stream.</returns>
    Task<JsonApiDocument<LiveAttributes>> GetLiveAsync(
        string liveId,
        CancellationToken cancellationToken = default
    );

    /// <summary>Changes, starts or ends a live stream. Needs the <c>w:campaigns.lives</c> scope.</summary>
    /// <param name="liveId">The live stream's id.</param>
    /// <param name="change">What to change.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The live stream.</returns>
    Task<JsonApiDocument<LiveAttributes>> UpdateLiveAsync(
        string liveId,
        PatreonLiveChange change,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Reads the webhooks this app created, their secrets included. Needs the <c>w:campaigns.webhook</c> scope.
    /// </summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The webhooks.</returns>
    Task<IReadOnlyList<JsonApiResource<WebhookAttributes>>> GetWebhooksAsync(
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Creates a webhook. Patreon makes the secret its deliveries are signed with. Needs the <c>w:campaigns.webhook</c>
    /// scope.
    /// </summary>
    /// <param name="campaignId">The campaign's id.</param>
    /// <param name="address">The address Patreon posts to.</param>
    /// <param name="triggers">The events, from <see cref="Webhooks.PatreonWebhookTriggers"/>.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The webhook with its secret.</returns>
    Task<JsonApiDocument<WebhookAttributes>> CreateWebhookAsync(
        string campaignId,
        Uri address,
        IReadOnlyList<string> triggers,
        CancellationToken cancellationToken = default
    );

    /// <summary>Changes a webhook. Needs the <c>w:campaigns.webhook</c> scope.</summary>
    /// <param name="webhookId">The webhook's id.</param>
    /// <param name="paused">False sends what waited while Patreon paused the webhook; null keeps it as it is.</param>
    /// <param name="address">The new address; null keeps it.</param>
    /// <param name="triggers">The new events; null keeps them.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The webhook.</returns>
    Task<JsonApiDocument<WebhookAttributes>> UpdateWebhookAsync(
        string webhookId,
        bool? paused = null,
        Uri? address = null,
        IReadOnlyList<string>? triggers = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>Deletes a webhook. Needs the <c>w:campaigns.webhook</c> scope.</summary>
    /// <param name="webhookId">The webhook's id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>A task that ends when it is deleted.</returns>
    Task DeleteWebhookAsync(string webhookId, CancellationToken cancellationToken = default);
}
