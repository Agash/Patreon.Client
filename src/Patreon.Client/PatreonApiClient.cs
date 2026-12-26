using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Patreon.Client.Abstractions;
using Patreon.Client.JsonApi;
using Patreon.Client.Models;
using Patreon.Client.Requests;

namespace Patreon.Client;

/// <summary>Calls Patreon's API v2.</summary>
/// <param name="httpClient">
/// Sends the requests and signs them in with its <c>Authorization</c> header. A base address of its own replaces
/// Patreon's.
/// </param>
public sealed class PatreonApiClient(HttpClient httpClient) : IPatreonApiClient
{
    private static readonly Uri _patreon = new("https://www.patreon.com/api/oauth2/v2/");

    private readonly HttpClient _httpClient = httpClient
        ?? throw new ArgumentNullException(nameof(httpClient));

    /// <inheritdoc/>
    public Task<JsonApiDocument<UserAttributes>> GetIdentityAsync(
        PatreonSelection? selection = null,
        CancellationToken cancellationToken = default
    ) =>
        GetAsync(
            PatreonQuery.Of("identity", "user", selection),
            PatreonJsonContext.Default.JsonApiDocumentUserAttributes,
            cancellationToken
        );

    /// <inheritdoc/>
    public Task<JsonApiCollectionDocument<CampaignAttributes>> GetCampaignsAsync(
        PatreonSelection? selection = null,
        CancellationToken cancellationToken = default
    ) =>
        GetAsync(
            PatreonQuery.Of("campaigns", "campaign", selection),
            PatreonJsonContext.Default.JsonApiCollectionDocumentCampaignAttributes,
            cancellationToken
        );

    /// <inheritdoc/>
    public Task<JsonApiDocument<CampaignAttributes>> GetCampaignAsync(
        string campaignId,
        PatreonSelection? selection = null,
        CancellationToken cancellationToken = default
    ) =>
        GetAsync(
            PatreonQuery.Of(PathOf("campaigns", campaignId), "campaign", selection),
            PatreonJsonContext.Default.JsonApiDocumentCampaignAttributes,
            cancellationToken
        );

    /// <inheritdoc/>
    public async Task<IReadOnlyList<JsonApiResource<TierAttributes>>> GetCampaignTiersAsync(
        string campaignId,
        CancellationToken cancellationToken = default
    )
    {
        JsonApiDocument<CampaignAttributes> campaign = await GetCampaignAsync(
                campaignId,
                new PatreonSelection { Include = ["tiers"] },
                cancellationToken
            )
            .ConfigureAwait(false);
        return new JsonApiIncludedIndex(campaign.Included).All<TierAttributes>();
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<JsonApiResource<BenefitAttributes>>> GetCampaignBenefitsAsync(
        string campaignId,
        CancellationToken cancellationToken = default
    )
    {
        JsonApiDocument<CampaignAttributes> campaign = await GetCampaignAsync(
                campaignId,
                new PatreonSelection { Include = ["benefits"] },
                cancellationToken
            )
            .ConfigureAwait(false);
        return new JsonApiIncludedIndex(campaign.Included).All<BenefitAttributes>();
    }

    /// <inheritdoc/>
    public IAsyncEnumerable<JsonApiCollectionDocument<MemberAttributes>> GetCampaignMembersAsync(
        string campaignId,
        PatreonSelection? selection = null,
        int? pageSize = null,
        CancellationToken cancellationToken = default
    )
    {
        string path = $"{PathOf("campaigns", campaignId)}/members";
        return GetPagesAsync(
            cursor => PatreonQuery.Of(path, "member", selection, pageSize, cursor),
            PatreonJsonContext.Default.JsonApiCollectionDocumentMemberAttributes,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<JsonApiDocument<MemberAttributes>> GetMemberAsync(
        string memberId,
        PatreonSelection? selection = null,
        CancellationToken cancellationToken = default
    ) =>
        GetAsync(
            PatreonQuery.Of(PathOf("members", memberId), "member", selection),
            PatreonJsonContext.Default.JsonApiDocumentMemberAttributes,
            cancellationToken
        );

    /// <inheritdoc/>
    public IAsyncEnumerable<JsonApiCollectionDocument<PostAttributes>> GetCampaignPostsAsync(
        string campaignId,
        PatreonSelection? selection = null,
        int? pageSize = null,
        CancellationToken cancellationToken = default
    )
    {
        string path = $"{PathOf("campaigns", campaignId)}/posts";
        return GetPagesAsync(
            cursor => PatreonQuery.Of(path, "post", selection, pageSize, cursor),
            PatreonJsonContext.Default.JsonApiCollectionDocumentPostAttributes,
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<JsonApiDocument<PostAttributes>> GetPostAsync(
        string postId,
        PatreonSelection? selection = null,
        CancellationToken cancellationToken = default
    ) =>
        GetAsync(
            PatreonQuery.Of(PathOf("posts", postId), "post", selection),
            PatreonJsonContext.Default.JsonApiDocumentPostAttributes,
            cancellationToken
        );

    /// <inheritdoc/>
    public Task<JsonApiDocument<LiveAttributes>> CreateLiveAsync(
        PatreonLiveChange live,
        CancellationToken cancellationToken = default
    ) => SendLiveAsync(HttpMethod.Post, "lives", id: null, live, cancellationToken);

    /// <inheritdoc/>
    public Task<JsonApiDocument<LiveAttributes>> GetLiveAsync(
        string liveId,
        CancellationToken cancellationToken = default
    ) =>
        GetAsync(
            PatreonQuery.Of(PathOf("lives", liveId), "live"),
            PatreonJsonContext.Default.JsonApiDocumentLiveAttributes,
            cancellationToken
        );

    /// <inheritdoc/>
    public Task<JsonApiDocument<LiveAttributes>> UpdateLiveAsync(
        string liveId,
        PatreonLiveChange change,
        CancellationToken cancellationToken = default
    ) =>
        SendLiveAsync(HttpMethod.Patch, PathOf("lives", liveId), liveId, change, cancellationToken);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<JsonApiResource<WebhookAttributes>>> GetWebhooksAsync(
        CancellationToken cancellationToken = default
    )
    {
        List<JsonApiResource<WebhookAttributes>> webhooks = [];
        await foreach (
            JsonApiCollectionDocument<WebhookAttributes> page in GetPagesAsync(
                    static cursor => PatreonQuery.Of("webhooks", "webhook", cursor: cursor),
                    PatreonJsonContext.Default.JsonApiCollectionDocumentWebhookAttributes,
                    cancellationToken
                )
                .ConfigureAwait(false)
        )
        {
            webhooks.AddRange(page.Data ?? []);
        }

        return webhooks;
    }

    /// <inheritdoc/>
    public Task<JsonApiDocument<WebhookAttributes>> CreateWebhookAsync(
        string campaignId,
        Uri address,
        IReadOnlyList<string> triggers,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrEmpty(campaignId);
        ArgumentNullException.ThrowIfNull(address);
        ArgumentNullException.ThrowIfNull(triggers);
        return SendWebhookAsync(
            HttpMethod.Post,
            "webhooks",
            new RequestResource<WebhookRequestAttributes>
            {
                Type = "webhook",
                Attributes = new() { Uri = address, Triggers = triggers },
                Relationships = new(new(new ResourceIdentifier("campaign", campaignId))),
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public Task<JsonApiDocument<WebhookAttributes>> UpdateWebhookAsync(
        string webhookId,
        bool? paused = null,
        Uri? address = null,
        IReadOnlyList<string>? triggers = null,
        CancellationToken cancellationToken = default
    ) =>
        SendWebhookAsync(
            HttpMethod.Patch,
            PathOf("webhooks", webhookId),
            new RequestResource<WebhookRequestAttributes>
            {
                Type = "webhook",
                Id = webhookId,
                Attributes = new()
                {
                    Paused = paused,
                    Uri = address,
                    Triggers = triggers,
                },
            },
            cancellationToken
        );

    /// <inheritdoc/>
    public async Task DeleteWebhookAsync(
        string webhookId,
        CancellationToken cancellationToken = default
    )
    {
        using HttpResponseMessage response = await SendAsync(
                HttpMethod.Delete,
                new Uri(PathOf("webhooks", webhookId), UriKind.Relative),
                content: null,
                cancellationToken
            )
            .ConfigureAwait(false);
    }

    private static string PathOf(string resources, string id)
    {
        ArgumentException.ThrowIfNullOrEmpty(id);
        return $"{resources}/{Uri.EscapeDataString(id)}";
    }

    private static async Task<JsonApiErrors> ErrorsOfAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken
    )
    {
        try
        {
            return await response
                .Content.ReadFromJsonAsync(
                    PatreonRequestJsonContext.Default.JsonApiErrors,
                    cancellationToken
                )
                .ConfigureAwait(false)
                ?? new JsonApiErrors();
        }
        catch (JsonException)
        {
            // A proxy's error page is no JSON; the status says enough.
            return new JsonApiErrors();
        }
    }

    private static async Task<PatreonApiException> RefusalOfAsync(
        string request,
        HttpResponseMessage response,
        CancellationToken cancellationToken
    )
    {
        JsonApiErrors body = await ErrorsOfAsync(response, cancellationToken).ConfigureAwait(false);
        IReadOnlyList<JsonApiError> errors = body switch
        {
            { Errors: { Count: > 0 } listed } => listed,
            { Detail: { } detail } => [new JsonApiError { Detail = detail }],
            _ => [],
        };
        int? wait = body.RetryAfterSeconds ?? errors.Max(static error => error.RetryAfterSeconds);
        return new PatreonApiException(
            request,
            response.StatusCode,
            errors,
            wait is int seconds ? TimeSpan.FromSeconds(seconds) : response.Headers.RetryAfter?.Delta
        );
    }

    private async IAsyncEnumerable<JsonApiCollectionDocument<T>> GetPagesAsync<T>(
        Func<string?, Uri> addressOf,
        JsonTypeInfo<JsonApiCollectionDocument<T>> typeInfo,
        [EnumeratorCancellation] CancellationToken cancellationToken
    )
        where T : class
    {
        string? cursor = null;
        do
        {
            JsonApiCollectionDocument<T> page = await GetAsync(
                    addressOf(cursor),
                    typeInfo,
                    cancellationToken
                )
                .ConfigureAwait(false);
            yield return page;
            cursor = page.Meta?.Pagination?.Cursors?.Next;
        } while (!string.IsNullOrEmpty(cursor));
    }

    private Task<JsonApiDocument<WebhookAttributes>> SendWebhookAsync(
        HttpMethod method,
        string path,
        RequestResource<WebhookRequestAttributes> webhook,
        CancellationToken cancellationToken
    ) =>
        RequestAsync(
            method,
            PatreonQuery.Of(path, "webhook"),
            JsonContent.Create(
                new RequestDocument<WebhookRequestAttributes>(webhook),
                PatreonRequestJsonContext.Default.RequestDocumentWebhookRequestAttributes
            ),
            PatreonJsonContext.Default.JsonApiDocumentWebhookAttributes,
            cancellationToken
        );

    private Task<JsonApiDocument<LiveAttributes>> SendLiveAsync(
        HttpMethod method,
        string path,
        string? id,
        PatreonLiveChange live,
        CancellationToken cancellationToken
    )
    {
        ArgumentNullException.ThrowIfNull(live);
        return RequestAsync(
            method,
            PatreonQuery.Of(path, "live"),
            JsonContent.Create(
                new RequestDocument<PatreonLiveChange>(
                    new RequestResource<PatreonLiveChange>
                    {
                        Type = "live",
                        Id = id,
                        Attributes = live,
                    }
                ),
                PatreonRequestJsonContext.Default.RequestDocumentPatreonLiveChange
            ),
            PatreonJsonContext.Default.JsonApiDocumentLiveAttributes,
            cancellationToken
        );
    }

    private Task<T> GetAsync<T>(
        Uri address,
        JsonTypeInfo<T> typeInfo,
        CancellationToken cancellationToken
    ) => RequestAsync(HttpMethod.Get, address, content: null, typeInfo, cancellationToken);

    private async Task<T> RequestAsync<T>(
        HttpMethod method,
        Uri address,
        HttpContent? content,
        JsonTypeInfo<T> typeInfo,
        CancellationToken cancellationToken
    )
    {
        using HttpResponseMessage response = await SendAsync(
                method,
                address,
                content,
                cancellationToken
            )
            .ConfigureAwait(false);
        return await response
            .Content.ReadFromJsonAsync(typeInfo, cancellationToken)
            .ConfigureAwait(false)
            ?? throw new JsonException("Patreon answered with an empty document.");
    }

    private async Task<HttpResponseMessage> SendAsync(
        HttpMethod method,
        Uri address,
        HttpContent? content,
        CancellationToken cancellationToken
    )
    {
        using HttpRequestMessage request = new(
            method,
            new Uri(_httpClient.BaseAddress ?? _patreon, address)
        )
        {
            Content = content,
        };
        PatreonUserAgent.AddTo(request, _httpClient);
        HttpResponseMessage response = await _httpClient
            .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
            .ConfigureAwait(false);
        if (response.IsSuccessStatusCode)
        {
            return response;
        }

        using (response)
        {
            throw await RefusalOfAsync(
                    $"{method} {request.RequestUri?.AbsolutePath}",
                    response,
                    cancellationToken
                )
                .ConfigureAwait(false);
        }
    }
}
