using System.Security.Cryptography;
using System.Text;
using Agash.Webhook.Abstractions;
using Patreon.Client.Events;
using Patreon.Client.Webhooks;

namespace Patreon.Client.Tests.Webhooks;

/// <summary>Patreon's deliveries, from the signed request to the typed event.</summary>
[TestClass]
public sealed class PatreonWebhookHandlerTests(TestContext testContext)
{
    private const string Secret = "test-webhook-secret";

    private const string Member = """
        {
          "data": {
            "id": "member-7",
            "type": "member",
            "attributes": {
              "full_name": "Jane Patron",
              "email": "jane@example.com",
              "patron_status": "active_patron",
              "currently_entitled_amount_cents": 500,
              "campaign_lifetime_support_cents": 1500,
              "will_pay_amount_cents": 500
            },
            "relationships": {
              "campaign": { "data": { "type": "campaign", "id": "camp-9" } },
              "currently_entitled_tiers": {
                "data": [ { "type": "tier", "id": "101" }, { "type": "tier", "id": "102" } ]
              }
            }
          },
          "included": [
            { "type": "user", "id": "user-1", "attributes": { "full_name": "Jane Patron" } },
            { "type": "campaign", "id": "camp-9", "attributes": { "currency": "EUR", "patron_count": 12 } },
            { "type": "tier", "id": "101", "attributes": { "title": "Gold", "amount_cents": 1000 } }
          ]
        }
        """;

    [TestMethod]
    [DataRow("members:create")]
    [DataRow("members:update")]
    [DataRow("members:delete")]
    public async Task HandleAsync_MemberEvent_ReadsTheMember(string eventType)
    {
        WebhookHandleResult<PatreonWebhookEvent> result = await HandleAsync(Member, eventType);

        Assert.IsTrue(result.IsAuthenticated);
        Assert.IsTrue(result.IsKnownEvent);
        Assert.AreEqual(200, result.Response.StatusCode);
        PatreonMemberWebhookEvent member = Assert.IsInstanceOfType<PatreonMemberWebhookEvent>(
            result.Event
        );
        Assert.AreEqual(eventType, member.EventType);
        AssertMembership(member);
    }

    [TestMethod]
    [DataRow("members:pledge:create")]
    [DataRow("members:pledge:update")]
    [DataRow("members:pledge:delete")]
    public async Task HandleAsync_PledgeEvent_ReadsTheMember(string eventType)
    {
        WebhookHandleResult<PatreonWebhookEvent> result = await HandleAsync(Member, eventType);

        PatreonPledgeWebhookEvent pledge = Assert.IsInstanceOfType<PatreonPledgeWebhookEvent>(
            result.Event
        );
        Assert.AreEqual(eventType, pledge.EventType);
        AssertMembership(pledge);
    }

    [TestMethod]
    public async Task HandleAsync_MemberWithoutRelationships_HasNoTiers()
    {
        WebhookHandleResult<PatreonWebhookEvent> result = await HandleAsync(
            """{ "data": { "id": "member-8", "type": "member", "attributes": { "full_name": "Eve" } } }""",
            "members:update"
        );

        PatreonMemberWebhookEvent member = Assert.IsInstanceOfType<PatreonMemberWebhookEvent>(
            result.Event
        );
        Assert.IsEmpty(member.EntitledTierIds);
        Assert.IsEmpty(member.EntitledTierTitles);
        Assert.IsNull(member.Campaign);
    }

    [TestMethod]
    [DataRow("posts:publish")]
    [DataRow("posts:update")]
    [DataRow("posts:delete")]
    public async Task HandleAsync_PostEvent_ReadsThePost(string eventType)
    {
        WebhookHandleResult<PatreonWebhookEvent> result = await HandleAsync(
            """
            { "data": { "id": "post-789", "type": "post", "attributes": {
                "title": "New exclusive post!", "url": "/posts/post-789", "is_public": false } } }
            """,
            eventType
        );

        PatreonPostWebhookEvent post = Assert.IsInstanceOfType<PatreonPostWebhookEvent>(
            result.Event
        );
        Assert.AreEqual(eventType, post.EventType);
        Assert.AreEqual("post-789", post.PostId);
        Assert.IsNotNull(post.Attributes);
        Assert.AreEqual("New exclusive post!", post.Attributes.Title);
        Assert.IsNotNull(post.Attributes.Url);
        Assert.AreEqual("/posts/post-789", post.Attributes.Url.OriginalString);
    }

    [TestMethod]
    public async Task HandleAsync_UnknownEvent_KeepsThePayload()
    {
        WebhookHandleResult<PatreonWebhookEvent> result = await HandleAsync(
            """{ "data": { "id": "res-1", "type": "something", "attributes": { "level": 3 } } }""",
            "some:future:event"
        );

        Assert.IsTrue(result.IsAuthenticated);
        Assert.IsFalse(result.IsKnownEvent);
        Assert.AreEqual(200, result.Response.StatusCode);
        PatreonUnknownWebhookEvent unknown = Assert.IsInstanceOfType<PatreonUnknownWebhookEvent>(
            result.Event
        );
        Assert.AreEqual("some:future:event", unknown.EventType);
        Assert.AreEqual(
            3,
            unknown
                .Payload.GetProperty("data")
                .GetProperty("attributes")
                .GetProperty("level")
                .GetInt32()
        );
    }

    [TestMethod]
    [DataRow("badbadbadbad")]
    [DataRow(null)]
    public async Task HandleAsync_WrongSignature_Returns401(string? signature)
    {
        WebhookHandleResult<PatreonWebhookEvent> result = await HandleAsync(
            Request(Member, "members:create", signature)
        );

        Assert.AreEqual(401, result.Response.StatusCode);
        Assert.IsFalse(result.IsAuthenticated);
        Assert.IsNull(result.Event);
    }

    [TestMethod]
    [DataRow("{ this is not valid json !!!", "members:create")]
    [DataRow("[ 1", "some:future:event")]
    [DataRow("""{ "data": { "id": "1", "id": "2", "type": "member" } }""", "members:create")]
    [DataRow("""{ "data": { "id": "1", "id": "2" } }""", "some:future:event")]
    [DataRow("null", "members:create")]
    [DataRow("{}", "members:pledge:update")]
    [DataRow("""{ "data": null }""", "posts:publish")]
    public async Task HandleAsync_UnreadablePayload_Returns400AndSaysWhy(
        string body,
        string eventType
    )
    {
        WebhookHandleResult<PatreonWebhookEvent> result = await HandleAsync(body, eventType);

        Assert.AreEqual(400, result.Response.StatusCode);
        Assert.IsTrue(result.IsAuthenticated);
        Assert.IsNull(result.Event);
        Assert.Contains(eventType, result.FailureReason ?? string.Empty);
    }

    [TestMethod]
    public async Task HandleAsync_NoEventHeader_IsGenuineButUnread()
    {
        WebhookHandleResult<PatreonWebhookEvent> result = await HandleAsync(Member, string.Empty);

        Assert.IsTrue(result.IsAuthenticated);
        Assert.IsNull(result.Event);
        Assert.Contains(PatreonWebhookHeaders.Event, result.FailureReason ?? string.Empty);
    }

    private static void AssertMembership(PatreonMembershipWebhookEvent membership)
    {
        Assert.AreEqual("member-7", membership.MemberId);
        Assert.IsNotNull(membership.Attributes);
        Assert.AreEqual("Jane Patron", membership.Attributes.FullName);
        Assert.AreEqual(500, membership.Attributes.CurrentlyEntitledAmountCents);
        Assert.AreSequenceEqual(["101", "102"], membership.EntitledTierIds);
        Assert.AreSequenceEqual(["Gold"], membership.EntitledTierTitles);
        Assert.IsNotNull(membership.Campaign);
        Assert.AreEqual("EUR", membership.Campaign.Currency);
        Assert.AreEqual(12, membership.Campaign.PatronCount);
    }

    private static string Sign(string body) =>
        Convert.ToHexStringLower(
            CryptographicOperations.HmacData(
                HashAlgorithmName.MD5,
                Encoding.UTF8.GetBytes(Secret),
                Encoding.UTF8.GetBytes(body)
            )
        );

    private static WebhookRequest Request(string body, string eventType, string? signature) =>
        new()
        {
            Method = "POST",
            Path = "/webhooks/patreon",
            ContentType = "application/json",
            Body = Encoding.UTF8.GetBytes(body),
            Headers = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
            {
                [PatreonWebhookHeaders.Signature] = signature is null ? [] : [signature],
                [PatreonWebhookHeaders.Event] = [eventType],
            },
        };

    private Task<WebhookHandleResult<PatreonWebhookEvent>> HandleAsync(
        string body,
        string eventType
    ) => HandleAsync(Request(body, eventType, Sign(body)));

    private Task<WebhookHandleResult<PatreonWebhookEvent>> HandleAsync(WebhookRequest request) =>
        new PatreonWebhookHandler().HandleAsync(
            request,
            new PatreonWebhookOptions { WebhookSecret = Secret },
            testContext.CancellationToken
        );
}
