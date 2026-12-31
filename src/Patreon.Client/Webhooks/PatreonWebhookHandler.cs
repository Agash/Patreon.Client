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
        string? eventType = request.GetFirstHeaderValue(PatreonWebhookHeaders.Event);
        if (string.IsNullOrEmpty(eventType))
        {
            return Unread($"The header '{PatreonWebhookHeaders.Event}' is missing.");
        }

        try
        {
            PatreonWebhookEvent? webhookEvent = EventOf(eventType, request.Body.Span);
            return webhookEvent is null
                ? Unread($"The payload of '{eventType}' is null.")
                : WebhookHandleResult.Accepted(
                    webhookEvent,
                    isKnownEvent: webhookEvent is not PatreonUnknownWebhookEvent
                );
        }
        catch (JsonException ex)
        {
            return Unread($"The payload of '{eventType}' could not be read: {ex.Message}");
        }
    }

    private static WebhookHandleResult<PatreonWebhookEvent> Unread(string reason) =>
        WebhookHandleResult.Unread<PatreonWebhookEvent>(reason);

    private static PatreonWebhookEvent? EventOf(string eventType, ReadOnlySpan<byte> body) =>
        eventType switch
        {
            PatreonWebhookTriggers.MemberCreated
            or PatreonWebhookTriggers.MemberUpdated
            or PatreonWebhookTriggers.MemberDeleted => MemberOf(body) is { } member
                ? new PatreonMemberWebhookEvent { EventType = eventType, Document = member }
                : null,
            PatreonWebhookTriggers.PledgeCreated
            or PatreonWebhookTriggers.PledgeUpdated
            or PatreonWebhookTriggers.PledgeDeleted => MemberOf(body) is { } member
                ? new PatreonPledgeWebhookEvent { EventType = eventType, Document = member }
                : null,
            PatreonWebhookTriggers.PostPublished
            or PatreonWebhookTriggers.PostUpdated
            or PatreonWebhookTriggers.PostDeleted => PostOf(body) is { } post
                ? new PatreonPostWebhookEvent { EventType = eventType, Document = post }
                : null,
            _ => new PatreonUnknownWebhookEvent
            {
                EventType = eventType,
                Payload = JsonElement.Parse(body, _strict),
            },
        };

    private static JsonApiDocument<PostAttributes>? PostOf(ReadOnlySpan<byte> body) =>
        JsonSerializer.Deserialize(body, PatreonJsonContext.Default.JsonApiDocumentPostAttributes);

    private static JsonApiDocument<MemberAttributes>? MemberOf(ReadOnlySpan<byte> body) =>
        JsonSerializer.Deserialize(
            body,
            PatreonJsonContext.Default.JsonApiDocumentMemberAttributes
        );
}
