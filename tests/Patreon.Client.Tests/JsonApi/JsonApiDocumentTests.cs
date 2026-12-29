using System.Text.Json;
using Patreon.Client.JsonApi;
using Patreon.Client.Models;

namespace Patreon.Client.Tests.JsonApi;

[TestClass]
public sealed class JsonApiDocumentTests
{
    [TestMethod]
    public void Deserialize_JsonApiDocument_ReadsMemberAttributes()
    {
        const string Json = """
            {
              "data": {
                "id": "mem-1",
                "type": "member",
                "attributes": {
                  "full_name": "Alice",
                  "patron_status": "active_patron",
                  "currently_entitled_amount_cents": 300,
                  "campaign_lifetime_support_cents": 900,
                  "will_pay_amount_cents": 300
                }
              },
              "meta": {
                "pagination": {
                  "total": 1,
                  "cursors": { "next": null }
                }
              }
            }
            """;

        JsonApiDocument<MemberAttributes>? doc = JsonSerializer.Deserialize(
            Json,
            PatreonJsonContext.Default.JsonApiDocumentMemberAttributes
        );

        Assert.IsNotNull(doc);
        Assert.IsNotNull(doc.Data);
        Assert.AreEqual("mem-1", doc.Data.Id);
        Assert.AreEqual("member", doc.Data.Type);
        Assert.IsNotNull(doc.Data.Attributes);
        Assert.AreEqual("Alice", doc.Data.Attributes.FullName);
        Assert.AreEqual(PatreonPatronStatus.ActivePatron, doc.Data.Attributes.PatronStatus);
        Assert.AreEqual(300, doc.Data.Attributes.CurrentlyEntitledAmountCents);
        Assert.AreEqual(900, doc.Data.Attributes.CampaignLifetimeSupportCents);
    }

    [TestMethod]
    public void Deserialize_JsonApiCollectionDocument_ReadsCampaignAttributes()
    {
        const string Json = """
            {
              "data": [
                {
                  "id": "camp-99",
                  "type": "campaign",
                  "attributes": {
                    "name": "My Art Campaign",
                    "patron_count": 42,
                    "currency": "USD",
                    "is_monthly": true,
                    "is_nsfw": false
                  }
                }
              ],
              "meta": {
                "pagination": {
                  "total": 1,
                  "cursors": { "next": null }
                }
              }
            }
            """;

        JsonApiCollectionDocument<CampaignAttributes>? doc = JsonSerializer.Deserialize(
            Json,
            PatreonJsonContext.Default.JsonApiCollectionDocumentCampaignAttributes
        );

        Assert.IsNotNull(doc);
        Assert.IsNotNull(doc.Data);
        Assert.HasCount(1, doc.Data);

        JsonApiResource<CampaignAttributes> resource = doc.Data[0];
        Assert.AreEqual("camp-99", resource.Id);
        Assert.AreEqual("campaign", resource.Type);
        Assert.IsNotNull(resource.Attributes);
        Assert.AreEqual("My Art Campaign", resource.Attributes.Name);
        Assert.AreEqual(42, resource.Attributes.PatronCount);
        Assert.AreEqual("USD", resource.Attributes.Currency);
        Assert.IsTrue(resource.Attributes.IsMonthly);
    }

    [TestMethod]
    public void Deserialize_JsonApiDocument_ReadsPaginationCursor()
    {
        const string Json = """
            {
              "data": [],
              "meta": {
                "pagination": {
                  "total": 200,
                  "cursors": { "next": "cursor-abc123" }
                }
              }
            }
            """;

        JsonApiCollectionDocument<MemberAttributes>? doc = JsonSerializer.Deserialize(
            Json,
            PatreonJsonContext.Default.JsonApiCollectionDocumentMemberAttributes
        );

        Assert.IsNotNull(doc);
        Assert.IsNotNull(doc.Meta);
        Assert.IsNotNull(doc.Meta.Pagination);
        Assert.AreEqual(200, doc.Meta.Pagination.Total);
        Assert.IsNotNull(doc.Meta.Pagination.Cursors);
        Assert.AreEqual("cursor-abc123", doc.Meta.Pagination.Cursors.Next);
    }

    [TestMethod]
    public void Deserialize_JsonApiDocument_ReadsErrors()
    {
        const string Json = """
            {
              "errors": [
                {
                  "code": 1,
                  "code_name": "UnauthorizedError",
                  "detail": "You do not have permission to view this.",
                  "status": "401",
                  "title": "Unauthorized"
                }
              ]
            }
            """;

        JsonApiDocument<MemberAttributes>? doc = JsonSerializer.Deserialize(
            Json,
            PatreonJsonContext.Default.JsonApiDocumentMemberAttributes
        );

        Assert.IsNotNull(doc);
        Assert.IsNull(doc.Data);
        Assert.IsNotNull(doc.Errors);
        Assert.HasCount(1, doc.Errors);
        Assert.AreEqual("UnauthorizedError", doc.Errors[0].CodeName);
        Assert.AreEqual("401", doc.Errors[0].Status);
    }

    [TestMethod]
    public void Included_KnownAndUnknownTypes_AreReadByType()
    {
        const string Json = """
            {
              "data": {
                "id": "m", "type": "member",
                "relationships": {
                  "user": { "data": { "id": "u", "type": "user" }, "links": { "related": "https://www.patreon.com/api/oauth2/v2/user/u" } },
                  "address": { "data": null },
                  "currently_entitled_tiers": { "data": [ { "id": "2", "type": "tier" }, { "id": "3", "type": "tier" } ] }
                }
              },
              "included": [
                { "attributes": { "full_name": "Ana", "social_connections": { "discord": { "user_id": "7", "url": null }, "twitch": null } }, "id": "u", "type": "user" },
                { "id": "2", "type": "tier", "attributes": { "title": "Gold", "amount_cents": "500" } },
                { "id": "9", "type": "tier", "attributes": { "amount_cents": { "broken": true } } },
                { "id": "x", "type": "gadget", "attributes": { "level": 3 } }
              ]
            }
            """;

        JsonApiDocument<MemberAttributes>? doc = JsonSerializer.Deserialize(
            Json,
            PatreonJsonContext.Default.JsonApiDocumentMemberAttributes
        );

        JsonApiIncludedIndex included = new(doc?.Included);
        JsonApiRelationships? links = doc?.Data?.Relationships;
        UserAttributes? user = included.Find<UserAttributes>(links?.User?.Data?.Id)?.Attributes;
        Assert.IsNotNull(user);
        Assert.AreEqual("Ana", user.FullName);
        string? discordId = user.SocialConnections?["discord"]?.UserId;
        Assert.AreEqual("7", discordId);
        Assert.IsNull(links?.Address?.Data);
        Assert.AreSequenceEqual(["2", "3"], links?.CurrentlyEntitledTiers?.Ids);
        JsonApiResource<TierAttributes> tier = Assert.ContainsSingle(
            included.FindAll<TierAttributes>(links?.CurrentlyEntitledTiers)
        );
        Assert.IsNotNull(tier.Attributes);
        Assert.AreEqual(500, tier.Attributes.AmountCents);
        Assert.AreSequenceEqual(
            ["9", "x"],
            [.. (doc?.Included ?? []).OfType<JsonApiUnknownResource>().Select(static r => r.Id)]
        );
    }

    [TestMethod]
    public void Included_WrittenAndReadAgain_IsTheSame()
    {
        JsonApiResource? tier = JsonSerializer
            .Deserialize(
                """{"included":[{"id":"2","type":"tier","attributes":{"title":"Gold"}}]}""",
                PatreonJsonContext.Default.JsonApiDocumentMemberAttributes
            )
            ?.Included?[0];

        string written = JsonSerializer.Serialize(
            new JsonApiDocument<MemberAttributes>
            {
                Included = [tier ?? throw new JsonException()],
            },
            PatreonJsonContext.Default.JsonApiDocumentMemberAttributes
        );
        JsonApiDocument<MemberAttributes>? again = JsonSerializer.Deserialize(
            written,
            PatreonJsonContext.Default.JsonApiDocumentMemberAttributes
        );

        TierAttributes? read = new JsonApiIncludedIndex(again?.Included)
            .Find<TierAttributes>("2")
            ?.Attributes;
        Assert.IsNotNull(read);
        Assert.AreEqual("Gold", read.Title);
    }
}
