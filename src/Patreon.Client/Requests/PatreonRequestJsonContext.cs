using System.Text.Json.Serialization;
using Patreon.Client.Authentication;
using Patreon.Client.Internal;
using Patreon.Client.JsonApi;
using Patreon.Client.Models;

namespace Patreon.Client.Requests;

/// <summary>How requests are written and failed answers read.</summary>
[JsonSourceGenerationOptions(
    Converters = [typeof(LenientEnumConverter<PatreonLiveState>), typeof(SecondsConverter)],
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    NumberHandling = JsonNumberHandling.AllowReadingFromString,
    RespectNullableAnnotations = true,
    RespectRequiredConstructorParameters = true
)]
[JsonSerializable(typeof(PatreonTokenAnswer))]
[JsonSerializable(typeof(RequestDocument<PatreonLiveChange>))]
[JsonSerializable(typeof(RequestDocument<WebhookRequestAttributes>))]
[JsonSerializable(typeof(JsonApiErrors))]
internal sealed partial class PatreonRequestJsonContext : JsonSerializerContext;
