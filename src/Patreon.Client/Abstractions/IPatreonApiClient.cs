using Patreon.Client.JsonApi;
using Patreon.Client.Models;

namespace Patreon.Client.Abstractions;

/// <summary>
/// Provides typed access to the Patreon API v2 REST endpoints.
/// </summary>
public interface IPatreonApiClient
{
    /// <summary>
    /// Returns information about the currently authenticated creator.
    /// Corresponds to <c>GET /identity</c>.
    /// </summary>
    /// <param name="fields">Optional set of attribute fields to include (e.g. <c>full_name,email</c>).</param>
    /// <param name="include">Optional related resources to side-load (e.g. <c>memberships</c>).</param>
    /// <param name="cancellationToken">A token that may be used to cancel the operation.</param>
    /// <returns>A <see cref="JsonApiDocument{T}"/> containing the user resource, or <see langword="null"/>.</returns>
    Task<JsonApiDocument<UserAttributes>?> GetIdentityAsync(
        IEnumerable<string>? fields = null,
        IEnumerable<string>? include = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns all campaigns owned by the currently authenticated creator.
    /// Corresponds to <c>GET /campaigns</c>.
    /// </summary>
    /// <param name="fields">Optional set of attribute fields to include.</param>
    /// <param name="include">Optional related resources to side-load.</param>
    /// <param name="cancellationToken">A token that may be used to cancel the operation.</param>
    /// <returns>A <see cref="JsonApiCollectionDocument{T}"/> containing campaign resources, or <see langword="null"/>.</returns>
    Task<JsonApiCollectionDocument<CampaignAttributes>?> GetCampaignsAsync(
        IEnumerable<string>? fields = null,
        IEnumerable<string>? include = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a single campaign by ID.
    /// Corresponds to <c>GET /campaigns/{campaignId}</c>.
    /// </summary>
    /// <param name="campaignId">The Patreon campaign ID.</param>
    /// <param name="fields">Optional set of attribute fields to include.</param>
    /// <param name="include">Optional related resources to side-load.</param>
    /// <param name="cancellationToken">A token that may be used to cancel the operation.</param>
    /// <returns>A <see cref="JsonApiDocument{T}"/> containing the campaign resource, or <see langword="null"/>.</returns>
    Task<JsonApiDocument<CampaignAttributes>?> GetCampaignAsync(
        string campaignId,
        IEnumerable<string>? fields = null,
        IEnumerable<string>? include = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns all members of a campaign, transparently paging through cursor-based pagination.
    /// Corresponds to <c>GET /campaigns/{campaignId}/members</c>.
    /// </summary>
    /// <param name="campaignId">The Patreon campaign ID.</param>
    /// <param name="fields">Optional set of attribute fields to include.</param>
    /// <param name="include">Optional related resources to side-load.</param>
    /// <param name="pageSize">The number of results per page (default: 20, max: 1000).</param>
    /// <param name="cancellationToken">A token that may be used to cancel the operation.</param>
    /// <returns>An async sequence of member resources.</returns>
    IAsyncEnumerable<JsonApiResource<MemberAttributes>> GetCampaignMembersAsync(
        string campaignId,
        IEnumerable<string>? fields = null,
        IEnumerable<string>? include = null,
        int pageSize = 20,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a single member by ID.
    /// Corresponds to <c>GET /members/{memberId}</c>.
    /// </summary>
    /// <param name="memberId">The Patreon member ID.</param>
    /// <param name="fields">Optional set of attribute fields to include.</param>
    /// <param name="include">Optional related resources to side-load.</param>
    /// <param name="cancellationToken">A token that may be used to cancel the operation.</param>
    /// <returns>A <see cref="JsonApiDocument{T}"/> containing the member resource, or <see langword="null"/>.</returns>
    Task<JsonApiDocument<MemberAttributes>?> GetMemberAsync(
        string memberId,
        IEnumerable<string>? fields = null,
        IEnumerable<string>? include = null,
        CancellationToken cancellationToken = default
    );

    // -- Posts --

    /// <summary>
    /// Returns all posts for a campaign.
    /// Corresponds to <c>GET /campaigns/{campaignId}/posts</c>.
    /// </summary>
    Task<JsonApiCollectionDocument<PostAttributes>?> GetCampaignPostsAsync(
        string campaignId,
        IEnumerable<string>? fields = null,
        IEnumerable<string>? include = null,
        int pageSize = 20,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a single post by ID.
    /// Corresponds to <c>GET /posts/{postId}</c>.
    /// </summary>
    Task<JsonApiDocument<PostAttributes>?> GetPostAsync(
        string postId,
        IEnumerable<string>? fields = null,
        IEnumerable<string>? include = null,
        CancellationToken cancellationToken = default
    );

    // -- Tiers --

    /// <summary>
    /// Returns all tiers for a campaign (side-loaded from the campaign resource).
    /// Corresponds to <c>GET /campaigns/{campaignId}?include=tiers</c>.
    /// </summary>
    Task<IReadOnlyList<JsonApiResource<TierAttributes>>?> GetCampaignTiersAsync(
        string campaignId,
        IEnumerable<string>? tierFields = null,
        CancellationToken cancellationToken = default
    );

    // -- Benefits --

    /// <summary>
    /// Returns all benefits for a campaign (side-loaded from the campaign resource).
    /// Corresponds to <c>GET /campaigns/{campaignId}?include=benefits</c>.
    /// </summary>
    /// <param name="campaignId">The Patreon campaign ID.</param>
    /// <param name="benefitFields">Optional set of benefit attribute fields to include.</param>
    /// <param name="cancellationToken">A token that may be used to cancel the operation.</param>
    /// <returns>A read-only list of benefit resources, or <see langword="null"/> if not available.</returns>
    Task<IReadOnlyList<JsonApiResource<BenefitAttributes>>?> GetCampaignBenefitsAsync(
        string campaignId,
        IEnumerable<string>? benefitFields = null,
        CancellationToken cancellationToken = default
    );

    // -- Webhooks --

    /// <summary>
    /// Returns the webhooks this client created, with every attribute, the <c>secret</c> included.
    /// Requires <c>w:campaigns.webhook</c> OAuth scope.
    /// Corresponds to <c>GET /webhooks</c>.
    /// </summary>
    Task<JsonApiCollectionDocument<WebhookAttributes>?> GetWebhooksAsync(
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Creates a new webhook for a campaign of the authenticated creator.
    /// Requires <c>w:campaigns.webhook</c> OAuth scope.
    /// Patreon makes the webhook's <c>secret</c>; its deliveries are signed with it.
    /// Corresponds to <c>POST /webhooks</c>.
    /// </summary>
    /// <param name="campaignId">The campaign the webhook reports on.</param>
    /// <param name="uri">The address Patreon posts to.</param>
    /// <param name="triggers">The events to post.</param>
    /// <param name="cancellationToken">A token that may be used to cancel the operation.</param>
    /// <returns>The webhook, or <see langword="null"/> when Patreon refused it.</returns>
    Task<JsonApiDocument<WebhookAttributes>?> CreateWebhookAsync(
        string campaignId,
        string uri,
        IReadOnlyList<string> triggers,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Updates an existing webhook (e.g. change URI, triggers, or unpause after failures).
    /// Requires <c>w:campaigns.webhook</c> OAuth scope.
    /// Corresponds to <c>PATCH /webhooks/{webhookId}</c>.
    /// </summary>
    Task<JsonApiDocument<WebhookAttributes>?> UpdateWebhookAsync(
        string webhookId,
        bool? paused = null,
        string? uri = null,
        IReadOnlyList<string>? triggers = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Deletes a webhook.
    /// Requires <c>w:campaigns.webhook</c> OAuth scope.
    /// Corresponds to <c>DELETE /webhooks/{webhookId}</c>.
    /// </summary>
    Task DeleteWebhookAsync(string webhookId, CancellationToken cancellationToken = default);
}
