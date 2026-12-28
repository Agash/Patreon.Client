using System.Text.Json.Serialization;

namespace Patreon.Client.Requests;

/// <summary>The body of a request that creates or changes a resource.</summary>
/// <typeparam name="TAttributes">What it sets.</typeparam>
/// <param name="Data">The resource.</param>
internal sealed record RequestDocument<TAttributes>(
    [property: JsonPropertyName("data")] RequestResource<TAttributes> Data
);
