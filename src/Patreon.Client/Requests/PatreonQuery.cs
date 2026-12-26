using System.Globalization;

namespace Patreon.Client.Requests;

/// <summary>Builds the addresses of API v2, below <c>/api/oauth2/v2/</c>.</summary>
internal static class PatreonQuery
{
    /// <summary>The address of a resource or a list of them.</summary>
    /// <param name="path">The path.</param>
    /// <param name="type">The requested resource's type.</param>
    /// <param name="selection">What to return; null returns every documented attribute and nothing related.</param>
    /// <param name="pageSize">How many resources a page has; null leaves it to Patreon.</param>
    /// <param name="cursor">Where the page starts; null for the first.</param>
    /// <returns>The address.</returns>
    public static Uri Of(
        string path,
        string type,
        PatreonSelection? selection = null,
        int? pageSize = null,
        string? cursor = null
    )
    {
        selection ??= new PatreonSelection();
        IEnumerable<string> types = selection
            .Include.SelectMany(static include => include.Split('.'))
            .Select(PatreonFields.TypeOf)
            .OfType<string>()
            .Prepend(type)
            .Concat(selection.Fields.Keys)
            .Distinct(StringComparer.Ordinal);

        List<string> query = [];
        foreach (string returned in types)
        {
            Add(
                $"fields[{returned}]",
                string.Join(
                    ',',
                    selection.Fields.TryGetValue(returned, out IReadOnlyList<string>? names)
                        ? names
                        : PatreonFields.Of(returned)
                )
            );
        }

        Add("include", string.Join(',', selection.Include));
        Add("page[count]", pageSize?.ToString(CultureInfo.InvariantCulture));
        Add("page[cursor]", cursor);
        return new Uri(
            query.Count == 0 ? path : $"{path}?{string.Join('&', query)}",
            UriKind.Relative
        );

        void Add(string name, string? value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                query.Add($"{Uri.EscapeDataString(name)}={Uri.EscapeDataString(value)}");
            }
        }
    }
}
