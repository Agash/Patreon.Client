using System.Collections.Frozen;

namespace Patreon.Client.JsonApi;

/// <summary>Finds the resources a document includes by their attributes' type and id.</summary>
/// <param name="included">The document's <c>Included</c>.</param>
public sealed class JsonApiIncludedIndex(IReadOnlyList<JsonApiResource> included)
{
    private readonly FrozenDictionary<(Type Kind, string Id), JsonApiResource> _resources = (
        included ?? throw new ArgumentNullException(nameof(included))
    )
        .GroupBy(static resource => (resource.GetType(), resource.Id))
        .ToFrozenDictionary(static same => same.Key, static same => same.Last());

    /// <summary>Gets how many resources the document includes.</summary>
    public int Count => _resources.Count;

    /// <summary>Finds a resource.</summary>
    /// <typeparam name="TAttributes">Its attributes, for example <see cref="Models.TierAttributes"/>.</typeparam>
    /// <param name="id">Its id.</param>
    /// <returns>The resource; null when the document does not include it.</returns>
    public JsonApiResource<TAttributes>? Find<TAttributes>(string? id)
        where TAttributes : class =>
        id is null
            ? null
            : _resources.GetValueOrDefault((typeof(JsonApiResource<TAttributes>), id))
                as JsonApiResource<TAttributes>;

    /// <summary>The included resources a relationship links to.</summary>
    /// <typeparam name="TAttributes">Their attributes.</typeparam>
    /// <param name="relationship">The relationship, for example a member's <c>CurrentlyEntitledTiers</c>.</param>
    /// <returns>The resources, in the relationship's order; those the document does not include are left out.</returns>
    public IReadOnlyList<JsonApiResource<TAttributes>> FindAll<TAttributes>(
        JsonApiToMany? relationship
    )
        where TAttributes : class =>
        [
            .. (relationship?.Data ?? [])
                .Select(linked => Find<TAttributes>(linked.Id))
                .OfType<JsonApiResource<TAttributes>>(),
        ];

    /// <summary>The included resources of one type.</summary>
    /// <typeparam name="TAttributes">Their attributes.</typeparam>
    /// <returns>The resources, ordered by id.</returns>
    public IReadOnlyList<JsonApiResource<TAttributes>> All<TAttributes>()
        where TAttributes : class =>
        [
            .. _resources
                .Values.OfType<JsonApiResource<TAttributes>>()
                .OrderBy(static resource => resource.Id, StringComparer.Ordinal),
        ];
}
