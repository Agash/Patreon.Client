using System.Text.Json.Serialization;

namespace Patreon.Client.JsonApi;

/// <summary>A resource with its attributes.</summary>
/// <typeparam name="TAttributes">The attributes, for example <see cref="Models.MemberAttributes"/>.</typeparam>
public sealed class JsonApiResource<TAttributes> : JsonApiResource
    where TAttributes : class
{
    /// <summary>Gets the attributes.</summary>
    [JsonPropertyName("attributes")]
    public TAttributes? Attributes { get; init; }
}
