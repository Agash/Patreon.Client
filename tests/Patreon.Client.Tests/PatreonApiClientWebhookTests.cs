using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Patreon.Client.JsonApi;
using Patreon.Client.Models;

namespace Patreon.Client.Tests;

/// <summary>The webhook calls, by the requests they send.</summary>
[TestClass]
public sealed class PatreonApiClientWebhookTests(TestContext testContext)
{
    private const string Webhook = """
        { "id": "7", "type": "webhook", "attributes": {
            "uri": "https://example.com/hook", "secret": "s3cret", "paused": true, "triggers": ["members:create"] } }
        """;

    // API v2 returns no attribute that is not asked for.
    [TestMethod]
    public async Task GetWebhooksAsyncAsksForEveryAttribute()
    {
        using RecordingHandler handler = new($$"""{ "data": [ {{Webhook}} ] }""");
        using HttpClient http = Client(handler);

        JsonApiCollectionDocument<WebhookAttributes>? webhooks = await Api(http)
            .GetWebhooksAsync(testContext.CancellationToken);

        Assert.AreEqual(
            "fields[webhook]=last_attempted_at,num_consecutive_times_failed,paused,secret,triggers,uri",
            Uri.UnescapeDataString(handler.Address!.Query.TrimStart('?'))
        );
        Assert.AreEqual("s3cret", webhooks!.Data!.Single().Attributes!.Secret);
    }

    [TestMethod]
    public async Task CreateWebhookAsyncNamesTheCampaign()
    {
        using RecordingHandler handler = new($$"""{ "data": {{Webhook}} }""");
        using HttpClient http = Client(handler);

        JsonApiDocument<WebhookAttributes>? created = await Api(http)
            .CreateWebhookAsync(
                "12345",
                "https://example.com/hook",
                ["members:create"],
                testContext.CancellationToken
            );

        using JsonDocument sent = JsonDocument.Parse(handler.Body!);
        JsonElement campaign = sent
            .RootElement.GetProperty("data")
            .GetProperty("relationships")
            .GetProperty("campaign")
            .GetProperty("data");
        Assert.AreEqual("campaign", campaign.GetProperty("type").GetString());
        Assert.AreEqual("12345", campaign.GetProperty("id").GetString());
        Assert.AreEqual("s3cret", created!.Data!.Attributes!.Secret);
    }

    [TestMethod]
    public async Task UpdateWebhookAsyncSendsOnlyWhatChanges()
    {
        using RecordingHandler handler = new($$"""{ "data": {{Webhook}} }""");
        using HttpClient http = Client(handler);

        _ = await Api(http)
            .UpdateWebhookAsync(
                "7",
                paused: false,
                cancellationToken: testContext.CancellationToken
            );

        using JsonDocument sent = JsonDocument.Parse(handler.Body!);
        JsonElement data = sent.RootElement.GetProperty("data");
        Assert.AreEqual("7", data.GetProperty("id").GetString());
        Assert.AreEqual("""{"paused":false}""", data.GetProperty("attributes").GetRawText());
        Assert.IsFalse(data.TryGetProperty("relationships", out _));
    }

    private static HttpClient Client(HttpMessageHandler handler) =>
        new(handler, disposeHandler: false)
        {
            BaseAddress = new Uri("https://www.patreon.com/api/oauth2/v2/"),
        };

    private static PatreonApiClient Api(HttpClient http) =>
        new(http, NullLogger<PatreonApiClient>.Instance);

    private sealed class RecordingHandler(string answer) : HttpMessageHandler
    {
        public Uri? Address { get; private set; }

        public string? Body { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            Address = request.RequestUri;
            Body = request.Content is null
                ? null
                : await request.Content.ReadAsStringAsync(cancellationToken);
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(answer, Encoding.UTF8, "application/json"),
            };
        }
    }
}
