using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using Patreon.Client.Internal;
using Patreon.Client.JsonApi;
using Patreon.Client.Models;

namespace Patreon.Client;

/// <summary>How Patreon's resources are read and written, without reflection.</summary>
// A repeated key fails: another reader of the same signed body could take the other value.
[JsonSourceGenerationOptions(
    AllowDuplicateProperties = false,
    Converters = [
        typeof(AddressConverter),
        typeof(LenientEnumConverter<PatreonDeliveryStatus>),
        typeof(LenientEnumConverter<PatreonLiveState>),
        typeof(LenientEnumConverter<PatreonPatronStatus>),
        typeof(LenientEnumConverter<PatreonPaymentStatus>),
        typeof(LenientEnumConverter<PatreonPledgeEventType>),
        typeof(LenientEnumConverter<PatreonPledgePaymentStatus>),
    ],
    NumberHandling = JsonNumberHandling.AllowReadingFromString,
    RespectNullableAnnotations = true,
    RespectRequiredConstructorParameters = true
)]
[JsonSerializable(typeof(JsonApiDocument<MemberAttributes>))]
[JsonSerializable(typeof(JsonApiDocument<CampaignAttributes>))]
[JsonSerializable(typeof(JsonApiDocument<PostAttributes>))]
[JsonSerializable(typeof(JsonApiDocument<UserAttributes>))]
[JsonSerializable(typeof(JsonApiDocument<WebhookAttributes>))]
[JsonSerializable(typeof(JsonApiCollectionDocument<MemberAttributes>))]
[JsonSerializable(typeof(JsonApiCollectionDocument<CampaignAttributes>))]
[JsonSerializable(typeof(JsonApiCollectionDocument<PostAttributes>))]
[JsonSerializable(typeof(JsonApiCollectionDocument<WebhookAttributes>))]
[JsonSerializable(typeof(JsonApiDocument<LiveAttributes>))]
[JsonSerializable(typeof(JsonApiUnknownResource))]
[JsonSerializable(typeof(ResourceIdentifier))]
[JsonSerializable(typeof(JsonApiResource<AccessRuleAttributes>))]
[JsonSerializable(typeof(JsonApiResource<AddressAttributes>))]
[JsonSerializable(typeof(JsonApiResource<BenefitAttributes>))]
[JsonSerializable(typeof(JsonApiResource<CampaignAttributes>))]
[JsonSerializable(typeof(JsonApiResource<DeliverableAttributes>))]
[JsonSerializable(typeof(JsonApiResource<LiveAttributes>))]
[JsonSerializable(typeof(JsonApiResource<MediaAttributes>))]
[JsonSerializable(typeof(JsonApiResource<MemberAttributes>))]
[JsonSerializable(typeof(JsonApiResource<PledgeEventAttributes>))]
[JsonSerializable(typeof(JsonApiResource<PostAttributes>))]
[JsonSerializable(typeof(JsonApiResource<TierAttributes>))]
[JsonSerializable(typeof(JsonApiResource<UserAttributes>))]
[JsonSerializable(typeof(JsonApiResource<WebhookAttributes>))]
[SuppressMessage(
    "Maintainability",
    "CA1506:Avoid excessive class coupling",
    Justification = "A JSON context names every type it reads."
)]
public sealed partial class PatreonJsonContext : JsonSerializerContext;
