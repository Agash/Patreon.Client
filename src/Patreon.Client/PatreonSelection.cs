namespace Patreon.Client;

/// <summary>Which related resources and attributes a request returns.</summary>
/// <remarks>
/// The attributes default to <see cref="PatreonFields"/> for the requested and every included resource. To read a
/// member's email address as well:
/// <code>
/// new PatreonSelection
/// {
///     Include = ["currently_entitled_tiers"],
///     Fields = new Dictionary&lt;string, IReadOnlyList&lt;string&gt;&gt; { ["member"] = ["full_name", "email"] },
/// }
/// </code>
/// </remarks>
public sealed record PatreonSelection
{
    /// <summary>
    /// Gets the relationships whose resources are returned too, for example <c>tiers</c> or, one step further,
    /// <c>memberships.currently_entitled_tiers</c>.
    /// </summary>
    public IReadOnlyList<string> Include { get; init; } = [];

    /// <summary>Gets the attributes to return by resource type, for the types that should differ from the default.</summary>
    public IReadOnlyDictionary<string, IReadOnlyList<string>> Fields { get; init; } =
        new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
}
