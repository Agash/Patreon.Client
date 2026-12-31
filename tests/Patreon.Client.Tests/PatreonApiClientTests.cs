using System.Net;
using System.Text;
using System.Text.Json;
using Patreon.Client.JsonApi;
using Patreon.Client.Models;

namespace Patreon.Client.Tests;

/// <summary>The API calls, by the requests they send.</summary>
[TestClass]
public sealed class PatreonApiClientTests(TestContext testContext)
{
    private const string Webhook = """
        { "id": "7", "type": "webhook", "attributes": {
            "uri": "https://example.com/hook", "secret": "s3cret", "paused": true, "triggers": ["members:create"] } }
        """;

    // API v2 returns no attribute that is not asked for.
    [TestMethod]
    public async Task GetWebhooksAsync_Always_AsksForEveryAttribute()
    {
        using RecordingHandler handler = new($$"""{ "data": [ {{Webhook}} ] }""");
        using HttpClient http = Client(handler);

        IReadOnlyList<JsonApiResource<WebhookAttributes>> webhooks = await Api(http)
            .GetWebhooksAsync(testContext.CancellationToken);

        Assert.AreEqual(
            "fields[webhook]=uri,triggers,secret,paused,num_consecutive_times_failed,last_attempted_at",
            Uri.UnescapeDataString((handler.Address?.Query ?? string.Empty).TrimStart('?'))
        );
        JsonApiResource<WebhookAttributes> webhook = Assert.ContainsSingle(webhooks);
        Assert.IsNotNull(webhook.Attributes);
        Assert.AreEqual("s3cret", webhook.Attributes.Secret);
    }

    [TestMethod]
    public async Task CreateWebhookAsync_NewWebhook_NamesTheCampaign()
    {
        using RecordingHandler handler = new($$"""{ "data": {{Webhook}} }""");
        using HttpClient http = Client(handler);

        JsonApiDocument<WebhookAttributes> created = await Api(http)
            .CreateWebhookAsync(
                "12345",
                new Uri("https://example.com/hook"),
                ["members:create"],
                testContext.CancellationToken
            );

        var sent = JsonElement.Parse(handler.Body ?? string.Empty);
        JsonElement campaign = sent.GetProperty("data")
            .GetProperty("relationships")
            .GetProperty("campaign")
            .GetProperty("data");
        Assert.AreEqual("campaign", campaign.GetProperty("type").GetString());
        Assert.AreEqual("12345", campaign.GetProperty("id").GetString());
        Assert.IsNotNull(created.Data.Attributes);
        Assert.AreEqual("s3cret", created.Data.Attributes.Secret);
    }

    [TestMethod]
    public async Task UpdateWebhookAsync_OneChange_SendsOnlyWhatChanges()
    {
        using RecordingHandler handler = new($$"""{ "data": {{Webhook}} }""");
        using HttpClient http = Client(handler);

        _ = await Api(http)
            .UpdateWebhookAsync(
                "7",
                paused: false,
                cancellationToken: testContext.CancellationToken
            );

        var sent = JsonElement.Parse(handler.Body ?? string.Empty);
        JsonElement data = sent.GetProperty("data");
        Assert.AreEqual("7", data.GetProperty("id").GetString());
        Assert.AreEqual("""{"paused":false}""", data.GetProperty("attributes").GetRawText());
        Assert.IsFalse(data.TryGetProperty("relationships", out _));
    }

    [TestMethod]
    public async Task DeleteWebhookAsync_PatreonRefuses_ThrowsWithItsReason()
    {
        using RecordingHandler handler = new(
            """{ "errors": [ { "code_name": "Unauthorized", "detail": "The access token is not valid." } ] }""",
            HttpStatusCode.Unauthorized
        );
        using HttpClient http = Client(handler);

        PatreonApiException refusal = await Assert.ThrowsExactlyAsync<PatreonApiException>(() =>
            Api(http).DeleteWebhookAsync("7", testContext.CancellationToken)
        );

        Assert.AreEqual(HttpStatusCode.Unauthorized, refusal.StatusCode);
        Assert.AreEqual("Unauthorized", Assert.ContainsSingle(refusal.Errors).CodeName);
        Assert.Contains("The access token is not valid.", refusal.Message);
    }

    [TestMethod]
    public async Task GetCampaignPostsAsync_SeveralPages_ReadsEveryPost()
    {
        using RecordingHandler handler = new(
            HttpStatusCode.OK,
            """{ "data": [ { "id": "1", "type": "post" } ], "meta": { "pagination": { "total": 2, "cursors": { "next": "page 2" } } } }""",
            """{ "data": [ { "id": "2", "type": "post" } ], "meta": { "pagination": { "total": 2, "cursors": { "next": null } } } }"""
        );
        using HttpClient http = Client(handler);

        List<string> posts = [];
        await foreach (
            JsonApiCollectionDocument<PostAttributes> page in Api(http)
                .GetCampaignPostsAsync(
                    "12345",
                    pageSize: 1,
                    cancellationToken: testContext.CancellationToken
                )
        )
        {
            posts.AddRange(page.Data.Select(static post => post.Id));
        }

        Assert.AreSequenceEqual(["1", "2"], posts);
        Assert.EndsWith(
            "&page%5Bcount%5D=1&page%5Bcursor%5D=page%202",
            handler.Address?.Query ?? string.Empty
        );
    }

    // Included resources come back empty unless their attributes are asked for as well.
    [TestMethod]
    public async Task GetMemberAsync_IncludesTiers_AsksForTheirAttributes()
    {
        using RecordingHandler handler = new("""{ "data": { "id": "m", "type": "member" } }""");
        using HttpClient http = Client(handler);

        _ = await Api(http)
            .GetMemberAsync(
                "m",
                new PatreonSelection
                {
                    Include = ["currently_entitled_tiers"],
                    Fields = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
                    {
                        ["member"] = ["full_name", "email"],
                    },
                },
                testContext.CancellationToken
            );

        Assert.AreEqual(
            $"?fields[member]=full_name,email&fields[tier]={string.Join(',', PatreonFields.Tier)}&include=currently_entitled_tiers",
            Uri.UnescapeDataString(handler.Address?.Query ?? string.Empty)
        );
    }

    [TestMethod]
    [DataRow("benefit", "benefit")]
    [DataRow("campaigns", "campaign")]
    [DataRow("media", "media")]
    public async Task GetMemberAsync_IncludesRelationship_NamesTheAttributesOfItsType(
        string relationship,
        string type
    )
    {
        using RecordingHandler handler = new("""{ "data": { "id": "m", "type": "member" } }""");
        using HttpClient http = Client(handler);

        _ = await Api(http)
            .GetMemberAsync(
                "m",
                new PatreonSelection { Include = [relationship] },
                testContext.CancellationToken
            );

        Assert.Contains(
            $"&fields[{type}]={string.Join(',', PatreonFields.Of(type))}&",
            Uri.UnescapeDataString(handler.Address?.Query ?? string.Empty)
        );
    }

    [TestMethod]
    public async Task UpdateLiveAsync_Start_SendsOnlyTheState()
    {
        using RecordingHandler handler = new(
            """{ "data": { "id": "1235", "type": "live", "attributes": { "state": "live", "stream_key": "" } } }"""
        );
        using HttpClient http = Client(handler);

        JsonApiDocument<LiveAttributes> live = await Api(http)
            .UpdateLiveAsync(
                "1235",
                new PatreonLiveChange { State = PatreonLiveState.Live },
                testContext.CancellationToken
            );

        Assert.AreEqual(
            """{"data":{"type":"live","id":"1235","attributes":{"state":"live"}}}""",
            handler.Body
        );
        Assert.IsNotNull(live.Data.Attributes);
        Assert.AreEqual(PatreonLiveState.Live, live.Data.Attributes.State);
    }

    [TestMethod]
    [DataRow(
        """{ "errors": [ { "code": null, "code_name": "RequestThrottled", "status": "429", "retry_after_seconds": 9 } ] }""",
        9
    )]
    [DataRow("""{ "detail": "Too many errors.", "retry_after_seconds": 1800 }""", 1800)]
    public async Task GetIdentityAsync_TooManyRequests_SaysHowLongToWait(string answer, int seconds)
    {
        using RecordingHandler handler = new(answer, HttpStatusCode.TooManyRequests);
        using HttpClient http = Client(handler);

        PatreonApiException refusal = await Assert.ThrowsExactlyAsync<PatreonApiException>(() =>
            Api(http).GetIdentityAsync(cancellationToken: testContext.CancellationToken)
        );

        Assert.AreEqual(TimeSpan.FromSeconds(seconds), refusal.RetryAfter);
        _ = Assert.ContainsSingle(refusal.Errors);
    }

    // Patreon refuses requests that name no user agent.
    [TestMethod]
    public async Task GetIdentityAsync_BareHttpClient_AsksPatreonWithAUserAgent()
    {
        using RecordingHandler handler = new("""{ "data": { "id": "u", "type": "user" } }""");
        using HttpClient http = new(handler, disposeHandler: false);

        _ = await Api(http).GetIdentityAsync(cancellationToken: testContext.CancellationToken);

        Assert.IsNotNull(handler.Address);
        Assert.AreEqual("/api/oauth2/v2/identity", handler.Address.AbsolutePath);
        Assert.StartsWith("Patreon.Client", handler.UserAgent ?? string.Empty);
    }

    private static HttpClient Client(HttpMessageHandler handler) =>
        new(handler, disposeHandler: false)
        {
            BaseAddress = new Uri("https://www.patreon.com/api/oauth2/v2/"),
        };

    private static PatreonApiClient Api(HttpClient http) => new(http);

    private sealed class RecordingHandler(HttpStatusCode status, params string[] answers)
        : HttpMessageHandler
    {
        private readonly Queue<string> _answers = new(answers);

        public RecordingHandler(string answer, HttpStatusCode status = HttpStatusCode.OK)
            : this(status, answer) { }

        public Uri? Address { get; private set; }

        public string? Body { get; private set; }

        public string? UserAgent { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            Address = request.RequestUri;
            UserAgent = request.Headers.UserAgent.ToString();
            Body = request.Content is null
                ? null
                : await request.Content.ReadAsStringAsync(cancellationToken);
            return new HttpResponseMessage(status)
            {
                Content = new StringContent(_answers.Dequeue(), Encoding.UTF8, "application/json"),
            };
        }
    }
}
