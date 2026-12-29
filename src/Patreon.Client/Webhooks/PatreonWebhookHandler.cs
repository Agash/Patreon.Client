using System.Net;
using System.Security.Cryptography;
using System.Text.Json;
using Agash.Webhook.Abstractions;
using Patreon.Client.Events;
using Patreon.Client.JsonApi;
using Patreon.Client.Models;

namespace Patreon.Client.Webhooks;

/// <summary>
/// Reads Patreon's webhook deliveries: checks the signature of the body and turns the payload into a typed event.
/// The handler keeps no state, so one instance serves every webhook.
/// </summary>
public sealed class PatreonWebhookHandler
    : WebhookHandler<PatreonWebhookEvent, PatreonWebhookOptions>
{
    private static readonly JsonDocumentOptions _strict = new()
    {
        AllowDuplicateProperties = false,
    };

    /// <inheritdoc/>
    protected override Task<WebhookHandleResult<PatreonWebhookEvent>> HandleDeliveryAsync(
        WebhookRequest request,
        PatreonWebhookOptions options,
        CancellationToken cancellationToken
    )
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(options);
        return Task.FromResult(
            WebhookSignature.IsHexHmac(
                HashAlgorithmName.MD5,
                options.WebhookSecret,
                request.GetFirstHeaderValue(PatreonWebhookHeaders.Signature),
                request.Body
            )
                ? Read(request)
                : WebhookHandleResult.Rejected<PatreonWebhookEvent>(
                    (int)HttpStatusCode.Unauthorized,
                    $"The signature in '{PatreonWebhookHeaders.Signature}' is missing or does not match."
                )
        );
    }

    private static WebhookHandleResult<PatreonWebhookEvent> Read(WebhookRequest request)
    {
        string eventType = request.GetFirstHeaderValue(PatreonWebhookHeaders.Event) ?? "unknown";
        try
        {
            PatreonWebhookEvent webhookEvent = EventOf(eventType, request.Body.Span);
            return WebhookHandleResult.Accepted(
                webhookEvent,
                isKnownEvent: webhookEvent is not PatreonUnknownWebhookEvent
            );
        }
        catch (JsonException ex)
        {
            return WebhookHandleResult.Unread<PatreonWebhookEvent>(
                $"The payload of '{eventType}' could not be read: {ex.Message}"
            );
        }
    }

    private static PatreonWebhookEvent EventOf(string eventType, ReadOnlySpan<byte> body)
    {
        switch (eventType)
        {
            case PatreonWebhookTriggers.MemberCreated
            or PatreonWebhookTriggers.MemberUpdated
            or PatreonWebhookTriggers.MemberDeleted:
            {
                var member = Membership.Read(body);
                return new PatreonMemberWebhookEvent
                {
                    EventType = eventType,
                    ResourceId = member.Resource?.Id ?? string.Empty,
                    ResourceType = member.Resource?.Type ?? "member",
                    Document = member.Document,
                    EntitledTierIds = member.TierIds,
                    EntitledTierTitles = member.TierTitles,
                    Campaign = member.Campaign,
                };
            }

            case PatreonWebhookTriggers.PledgeCreated
            or PatreonWebhookTriggers.PledgeUpdated
            or PatreonWebhookTriggers.PledgeDeleted:
            {
                var member = Membership.Read(body);
                return new PatreonPledgeWebhookEvent
                {
                    EventType = eventType,
                    ResourceId = member.Resource?.Id ?? string.Empty,
                    ResourceType = member.Resource?.Type ?? "member",
                    Document = member.Document,
                    EntitledTierIds = member.TierIds,
                    EntitledTierTitles = member.TierTitles,
                    Campaign = member.Campaign,
                };
            }

            case PatreonWebhookTriggers.PostPublished
            or PatreonWebhookTriggers.PostUpdated
            or PatreonWebhookTriggers.PostDeleted:
            {
                JsonApiDocument<PostAttributes>? post = JsonSerializer.Deserialize(
                    body,
                    PatreonJsonContext.Default.JsonApiDocumentPostAttributes
                );
                return new PatreonPostWebhookEvent
                {
                    EventType = eventType,
                    ResourceId = post?.Data?.Id ?? string.Empty,
                    ResourceType = post?.Data?.Type ?? "post",
                    Document = post,
                };
            }

            default:
            {
                var payload = JsonElement.Parse(body, _strict);
                return new PatreonUnknownWebhookEvent
                {
                    EventType = eventType,
                    ResourceId = TextOf(payload, "id"),
                    ResourceType = TextOf(payload, "type"),
                    Payload = payload,
                };
            }
        }
    }

    private static string TextOf(JsonElement payload, string property) =>
        payload.ValueKind == JsonValueKind.Object
        && payload.TryGetProperty("data", out JsonElement data)
        && data.ValueKind == JsonValueKind.Object
        && data.TryGetProperty(property, out JsonElement value)
        && value.ValueKind == JsonValueKind.String
            ? value.GetString() ?? string.Empty
            : string.Empty;

    private sealed class Membership
    {
        private Membership(JsonApiDocument<MemberAttributes>? document)
        {
            Document = document;
            JsonApiIncludedIndex included = new(document?.Included);
            JsonApiRelationships? links = Resource?.Relationships;
            TierIds = links?.CurrentlyEntitledTiers?.Ids ?? [];
            TierTitles =
            [
                .. included
                    .FindAll<TierAttributes>(links?.CurrentlyEntitledTiers)
                    .Select(static tier => tier.Attributes?.Title)
                    .OfType<string>()
                    .Where(static title => !string.IsNullOrWhiteSpace(title)),
            ];
            Campaign = included.Find<CampaignAttributes>(links?.Campaign?.Data?.Id)?.Attributes;
        }

        public JsonApiDocument<MemberAttributes>? Document { get; }

        public JsonApiResource<MemberAttributes>? Resource => Document?.Data;

        public IReadOnlyList<string> TierIds { get; }

        public IReadOnlyList<string> TierTitles { get; }

        public CampaignAttributes? Campaign { get; }

        public static Membership Read(ReadOnlySpan<byte> body) =>
            new(
                JsonSerializer.Deserialize(
                    body,
                    PatreonJsonContext.Default.JsonApiDocumentMemberAttributes
                )
            );
    }
}
