using System.Text.Json;
using System.Text.Json.Serialization;
using Patreon.Client.Models;

namespace Patreon.Client.JsonApi;

/// <summary>Reads a resource as the type its <c>type</c> member names.</summary>
internal sealed class JsonApiResourceConverter : JsonConverter<JsonApiResource>
{
    /// <inheritdoc/>
    public override JsonApiResource? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        // The reader is a value: the copies read the same resource from its start.
        Utf8JsonReader head = reader;
        Utf8JsonReader known = reader;
        string? type = JsonSerializer
            .Deserialize(ref head, PatreonJsonContext.Default.ResourceIdentifier)
            ?.Type;
        try
        {
            if (ReadKnown(ref known, type) is { } resource)
            {
                reader = known;
                return resource;
            }
        }
        catch (JsonException)
        {
            // An included resource is an extra: the document stays readable, and this one keeps its raw attributes.
        }

        return JsonSerializer.Deserialize(
            ref reader,
            PatreonJsonContext.Default.JsonApiUnknownResource
        );
    }

    /// <inheritdoc/>
    public override void Write(
        Utf8JsonWriter writer,
        JsonApiResource value,
        JsonSerializerOptions options
    )
    {
        switch (value)
        {
            case JsonApiResource<AccessRuleAttributes> resource:
                JsonSerializer.Serialize(
                    writer,
                    resource,
                    PatreonJsonContext.Default.JsonApiResourceAccessRuleAttributes
                );
                break;
            case JsonApiResource<AddressAttributes> resource:
                JsonSerializer.Serialize(
                    writer,
                    resource,
                    PatreonJsonContext.Default.JsonApiResourceAddressAttributes
                );
                break;
            case JsonApiResource<BenefitAttributes> resource:
                JsonSerializer.Serialize(
                    writer,
                    resource,
                    PatreonJsonContext.Default.JsonApiResourceBenefitAttributes
                );
                break;
            case JsonApiResource<CampaignAttributes> resource:
                JsonSerializer.Serialize(
                    writer,
                    resource,
                    PatreonJsonContext.Default.JsonApiResourceCampaignAttributes
                );
                break;
            case JsonApiResource<DeliverableAttributes> resource:
                JsonSerializer.Serialize(
                    writer,
                    resource,
                    PatreonJsonContext.Default.JsonApiResourceDeliverableAttributes
                );
                break;
            case JsonApiResource<LiveAttributes> resource:
                JsonSerializer.Serialize(
                    writer,
                    resource,
                    PatreonJsonContext.Default.JsonApiResourceLiveAttributes
                );
                break;
            case JsonApiResource<MediaAttributes> resource:
                JsonSerializer.Serialize(
                    writer,
                    resource,
                    PatreonJsonContext.Default.JsonApiResourceMediaAttributes
                );
                break;
            case JsonApiResource<MemberAttributes> resource:
                JsonSerializer.Serialize(
                    writer,
                    resource,
                    PatreonJsonContext.Default.JsonApiResourceMemberAttributes
                );
                break;
            case JsonApiResource<PledgeEventAttributes> resource:
                JsonSerializer.Serialize(
                    writer,
                    resource,
                    PatreonJsonContext.Default.JsonApiResourcePledgeEventAttributes
                );
                break;
            case JsonApiResource<PostAttributes> resource:
                JsonSerializer.Serialize(
                    writer,
                    resource,
                    PatreonJsonContext.Default.JsonApiResourcePostAttributes
                );
                break;
            case JsonApiResource<TierAttributes> resource:
                JsonSerializer.Serialize(
                    writer,
                    resource,
                    PatreonJsonContext.Default.JsonApiResourceTierAttributes
                );
                break;
            case JsonApiResource<UserAttributes> resource:
                JsonSerializer.Serialize(
                    writer,
                    resource,
                    PatreonJsonContext.Default.JsonApiResourceUserAttributes
                );
                break;
            case JsonApiResource<WebhookAttributes> resource:
                JsonSerializer.Serialize(
                    writer,
                    resource,
                    PatreonJsonContext.Default.JsonApiResourceWebhookAttributes
                );
                break;
            case JsonApiUnknownResource resource:
                JsonSerializer.Serialize(
                    writer,
                    resource,
                    PatreonJsonContext.Default.JsonApiUnknownResource
                );
                break;
            default:
                throw new JsonException($"A '{value.GetType()}' cannot be written.");
        }
    }

    // Patreon's documentation writes the types of two words with a space and shows no sample of them.
    private static JsonApiResource? ReadKnown(ref Utf8JsonReader reader, string? type) =>
        type switch
        {
            "access-rule" or "access_rule" => JsonSerializer.Deserialize(
                ref reader,
                PatreonJsonContext.Default.JsonApiResourceAccessRuleAttributes
            ),
            "address" => JsonSerializer.Deserialize(
                ref reader,
                PatreonJsonContext.Default.JsonApiResourceAddressAttributes
            ),
            "benefit" => JsonSerializer.Deserialize(
                ref reader,
                PatreonJsonContext.Default.JsonApiResourceBenefitAttributes
            ),
            "campaign" => JsonSerializer.Deserialize(
                ref reader,
                PatreonJsonContext.Default.JsonApiResourceCampaignAttributes
            ),
            "deliverable" => JsonSerializer.Deserialize(
                ref reader,
                PatreonJsonContext.Default.JsonApiResourceDeliverableAttributes
            ),
            "live" => JsonSerializer.Deserialize(
                ref reader,
                PatreonJsonContext.Default.JsonApiResourceLiveAttributes
            ),
            "media" => JsonSerializer.Deserialize(
                ref reader,
                PatreonJsonContext.Default.JsonApiResourceMediaAttributes
            ),
            "member" => JsonSerializer.Deserialize(
                ref reader,
                PatreonJsonContext.Default.JsonApiResourceMemberAttributes
            ),
            "pledge-event" or "pledge_event" => JsonSerializer.Deserialize(
                ref reader,
                PatreonJsonContext.Default.JsonApiResourcePledgeEventAttributes
            ),
            "post" => JsonSerializer.Deserialize(
                ref reader,
                PatreonJsonContext.Default.JsonApiResourcePostAttributes
            ),
            "tier" => JsonSerializer.Deserialize(
                ref reader,
                PatreonJsonContext.Default.JsonApiResourceTierAttributes
            ),
            "user" => JsonSerializer.Deserialize(
                ref reader,
                PatreonJsonContext.Default.JsonApiResourceUserAttributes
            ),
            "webhook" => JsonSerializer.Deserialize(
                ref reader,
                PatreonJsonContext.Default.JsonApiResourceWebhookAttributes
            ),
            _ => null,
        };
}
