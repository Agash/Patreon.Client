namespace Patreon.Client.Requests;

/// <summary>Patreon answers requests without a user agent with 403.</summary>
internal static class PatreonUserAgent
{
    /// <summary>Names this library as the user agent, unless the app names itself.</summary>
    /// <param name="request">The request.</param>
    /// <param name="httpClient">The client that sends it.</param>
    public static void AddTo(HttpRequestMessage request, HttpClient httpClient)
    {
        if (httpClient.DefaultRequestHeaders.UserAgent.Count == 0)
        {
            request.Headers.UserAgent.ParseAdd(
                "Patreon.Client (+https://github.com/Agash/Patreon.Client)"
            );
        }
    }
}
