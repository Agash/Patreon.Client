using System.Text.Json.Serialization;
using Patreon.Client.JsonApi;

namespace Patreon.Client.Requests;

/// <summary>A link to one resource.</summary>
/// <param name="Data">The resource it links to.</param>
internal sealed record RelatedResource(
    [property: JsonPropertyName("data")] ResourceIdentifier Data
);
