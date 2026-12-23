using System.Text.Json;
using Agash.Webhook.Abstractions;
using Patreon.Client.Events;
using Patreon.Client.JsonApi;
using Patreon.Client.Models;

namespace Patreon.Client.Webhooks;

/// <summary>
/// Transport-neutral Patreon webhook handler. Verifies the HMAC-MD5 signature
/// and deserializes the JSON:API payload into a typed <see cref="PatreonWebhookEvent"/>.
/// </summary>
public sealed class PatreonWebhookHandler
{
    private readonly PatreonWebhookSignatureVerifier _verifier;

    /// <summary>Initializes a new instance of <see cref="PatreonWebhookHandler"/>.</summary>
    public PatreonWebhookHandler(PatreonWebhookSignatureVerifier verifier)
    {
        _verifier = verifier ?? throw new ArgumentNullException(nameof(verifier));
    }

    /// <summary>Handles an incoming Patreon webhook request.</summary>
    public Task<WebhookHandleResult<PatreonWebhookEvent>> HandleAsync(
        WebhookRequest request,
        PatreonWebhookOptions options,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(options);
        ArgumentException.ThrowIfNullOrEmpty(options.WebhookSecret);

        cancellationToken.ThrowIfCancellationRequested();

        if (!string.Equals(request.Method, "POST", StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult(Failure(405, false, false, "Patreon webhooks must use POST."));
        }

        if (!request.HasContentType("application/json"))
        {
            return Task.FromResult(
                Failure(400, false, false, "Expected application/json content type.")
            );
        }

        byte[] body = request.Body ?? [];

        if (!_verifier.Verify(body, request.Headers, options.WebhookSecret))
        {
            return Task.FromResult(
                Failure(
                    401,
                    false,
                    false,
                    $"Invalid or missing Patreon webhook signature (header: {PatreonWebhookSignatureVerifier.SignatureHeaderName})."
                )
            );
        }

        string eventType = "unknown";
        if (
            request.Headers.TryGetValue(
                PatreonWebhookSignatureVerifier.EventHeaderName,
                out string[]? evtValues
            )
            && evtValues.Length > 0
            && !string.IsNullOrWhiteSpace(evtValues[0])
        )
        {
            eventType = evtValues[0];
        }

        try
        {
            PatreonWebhookEvent evt = eventType switch
            {
                "members:create" or "members:update" or "members:delete" => BuildMemberEvent(
                    eventType,
                    body
                ),

                "members:pledge:create" or "members:pledge:update" or "members:pledge:delete" =>
                    BuildPledgeEvent(eventType, body),

                "posts:publish" or "posts:update" or "posts:delete" => BuildPostEvent(
                    eventType,
                    body
                ),

                _ => BuildUnknownEvent(eventType, body),
            };

            bool isKnown = evt is not PatreonUnknownWebhookEvent;
            return Task.FromResult(
                new WebhookHandleResult<PatreonWebhookEvent>
                {
                    Response = WebhookResponse.Empty(200),
                    IsAuthenticated = true,
                    IsKnownEvent = isKnown,
                    Event = evt,
                    FailureReason = null,
                }
            );
        }
        catch (JsonException ex)
        {
            return Task.FromResult(
                Failure(400, true, false, $"Failed to parse Patreon webhook JSON: {ex.Message}")
            );
        }
    }

    private static PatreonMemberWebhookEvent BuildMemberEvent(string eventType, byte[] body)
    {
        JsonApiDocument<MemberAttributes>? doc = JsonSerializer.Deserialize(
            body,
            PatreonJsonContext.Default.JsonApiDocumentMemberAttributes
        );

        List<string> tierIds = ExtractEntitledTierIds(doc?.Data?.Relationships);
        return new PatreonMemberWebhookEvent
        {
            EventType = eventType,
            ResourceId = doc?.Data?.Id ?? string.Empty,
            ResourceType = doc?.Data?.Type ?? "member",
            Document = doc,
            EntitledTierIds = tierIds,
            EntitledTierTitles = ExtractTierTitles(doc, tierIds),
            Campaign = ExtractCampaign(doc),
        };
    }

    private static PatreonPledgeWebhookEvent BuildPledgeEvent(string eventType, byte[] body)
    {
        JsonApiDocument<MemberAttributes>? doc = JsonSerializer.Deserialize(
            body,
            PatreonJsonContext.Default.JsonApiDocumentMemberAttributes
        );

        List<string> tierIds = ExtractEntitledTierIds(doc?.Data?.Relationships);
        return new PatreonPledgeWebhookEvent
        {
            EventType = eventType,
            ResourceId = doc?.Data?.Id ?? string.Empty,
            ResourceType = doc?.Data?.Type ?? "member",
            Document = doc,
            EntitledTierIds = tierIds,
            EntitledTierTitles = ExtractTierTitles(doc, tierIds),
            Campaign = ExtractCampaign(doc),
        };
    }

    /// <summary>
    /// Resolves the member's campaign from <c>included</c> through the <c>campaign</c> relationship.
    /// </summary>
    private static CampaignAttributes? ExtractCampaign(JsonApiDocument<MemberAttributes>? doc)
    {
        if (
            doc?.Included is not { Count: > 0 } included
            || doc.Data?.Relationships is not { } relationships
            || !relationships.TryGetProperty("campaign", out JsonElement campaign)
            || !campaign.TryGetProperty("data", out JsonElement data)
            || data.ValueKind != JsonValueKind.Object
            || !data.TryGetProperty("id", out JsonElement id)
            || id.GetString() is not { Length: > 0 } campaignId
        )
        {
            return null;
        }

        return new JsonApiIncludedIndex(included).TryGetAttributesAs(
            "campaign",
            campaignId,
            PatreonJsonContext.Default.CampaignAttributes
        );
    }

    /// <summary>
    /// Resolves the titles of the entitled tiers from <c>included</c>.
    /// </summary>
    private static List<string> ExtractTierTitles(
        JsonApiDocument<MemberAttributes>? doc,
        List<string> tierIds
    )
    {
        List<string> titles = [];
        if (doc?.Included is not { Count: > 0 } included)
        {
            return titles;
        }

        JsonApiIncludedIndex index = new(included);
        foreach (string id in tierIds)
        {
            TierAttributes? tier = index.TryGetAttributesAs(
                "tier",
                id,
                PatreonJsonContext.Default.TierAttributes
            );
            if (!string.IsNullOrWhiteSpace(tier?.Title))
            {
                titles.Add(tier.Title);
            }
        }

        return titles;
    }

    /// <summary>
    /// Extracts the <c>currently_entitled_tiers</c> IDs from a member resource's relationships element.
    /// </summary>
    private static List<string> ExtractEntitledTierIds(JsonElement? relationships)
    {
        if (relationships is null)
        {
            return [];
        }

        if (
            !relationships.Value.TryGetProperty(
                "currently_entitled_tiers",
                out JsonElement tiersRel
            )
        )
        {
            return [];
        }

        if (
            !tiersRel.TryGetProperty("data", out JsonElement tierData)
            || tierData.ValueKind != JsonValueKind.Array
        )
        {
            return [];
        }

        List<string> ids = [];
        foreach (JsonElement item in tierData.EnumerateArray())
        {
            if (
                item.TryGetProperty("id", out JsonElement idElem)
                && idElem.ValueKind == JsonValueKind.String
            )
            {
                string? id = idElem.GetString();
                if (!string.IsNullOrEmpty(id))
                {
                    ids.Add(id);
                }
            }
        }

        return ids;
    }

    private static PatreonPostWebhookEvent BuildPostEvent(string eventType, byte[] body)
    {
        JsonApiDocument<PostAttributes>? doc = JsonSerializer.Deserialize(
            body,
            PatreonJsonContext.Default.JsonApiDocumentPostAttributes
        );

        return new PatreonPostWebhookEvent
        {
            EventType = eventType,
            ResourceId = doc?.Data?.Id ?? string.Empty,
            ResourceType = doc?.Data?.Type ?? "post",
            Document = doc,
        };
    }

    private static PatreonUnknownWebhookEvent BuildUnknownEvent(string eventType, byte[] body)
    {
        // Capture id/type from the raw JSON without forcing full deserialization
        string resourceId = string.Empty;
        string resourceType = string.Empty;

        try
        {
            using var doc = JsonDocument.Parse(body);
            if (doc.RootElement.TryGetProperty("data", out JsonElement dataElem))
            {
                if (dataElem.TryGetProperty("id", out JsonElement idElem))
                {
                    resourceId = idElem.GetString() ?? string.Empty;
                }

                if (dataElem.TryGetProperty("type", out JsonElement typeElem))
                {
                    resourceType = typeElem.GetString() ?? string.Empty;
                }
            }
        }
        catch (JsonException) { }

        return new PatreonUnknownWebhookEvent
        {
            EventType = eventType,
            ResourceId = resourceId,
            ResourceType = resourceType,
        };
    }

    private static WebhookHandleResult<PatreonWebhookEvent> Failure(
        int statusCode,
        bool isAuthenticated,
        bool isKnownEvent,
        string reason
    ) =>
        new()
        {
            Response = WebhookResponse.Empty(statusCode),
            IsAuthenticated = isAuthenticated,
            IsKnownEvent = isKnownEvent,
            Event = null,
            FailureReason = reason,
        };
}
