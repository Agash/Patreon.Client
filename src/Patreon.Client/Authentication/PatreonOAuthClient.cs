using System.Text.Json;
using Patreon.Client.Requests;

namespace Patreon.Client.Authentication;

/// <summary>Signs users in to an app and refreshes their tokens.</summary>
/// <param name="httpClient">Sends the requests. The caller owns it.</param>
/// <param name="options">The app.</param>
/// <param name="timeProvider">The clock token lifetimes are measured with; null is the system's.</param>
public sealed class PatreonOAuthClient(
    HttpClient httpClient,
    PatreonOAuthOptions options,
    TimeProvider? timeProvider = null
)
{
    private static readonly Uri _tokenEndpoint = new("https://www.patreon.com/api/oauth2/token");

    private readonly HttpClient _httpClient = httpClient
        ?? throw new ArgumentNullException(nameof(httpClient));

    private readonly PatreonOAuthOptions _options = options
        ?? throw new ArgumentNullException(nameof(options));

    private readonly TimeProvider _time = timeProvider ?? TimeProvider.System;

    /// <summary>The address that asks the user to sign in.</summary>
    /// <param name="scopes">What the app may do, from <see cref="PatreonScopes"/>.</param>
    /// <param name="state">Comes back with the code, to tell the answer belongs to this request.</param>
    /// <returns>The address to open in the user's browser.</returns>
    public Uri BuildAuthorizationUrl(IEnumerable<string> scopes, string state)
    {
        ArgumentNullException.ThrowIfNull(scopes);
        ArgumentException.ThrowIfNullOrWhiteSpace(state);
        (string Name, string Value)[] query =
        [
            ("response_type", "code"),
            ("client_id", _options.ClientId),
            ("redirect_uri", _options.RedirectUri.OriginalString),
            ("scope", string.Join(' ', scopes)),
            ("state", state),
        ];
        return new Uri(
            "https://www.patreon.com/oauth2/authorize?"
                + string.Join(
                    '&',
                    query.Select(static part => $"{part.Name}={Uri.EscapeDataString(part.Value)}")
                )
        );
    }

    /// <summary>Exchanges the code Patreon returned the user with for tokens.</summary>
    /// <param name="code">The code.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The tokens.</returns>
    /// <exception cref="HttpRequestException">Patreon refused the code.</exception>
    public Task<PatreonToken> ExchangeCodeAsync(
        string code,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        return RequestAsync(
            [
                new("grant_type", "authorization_code"),
                new("code", code),
                new("redirect_uri", _options.RedirectUri.OriginalString),
            ],
            cancellationToken
        );
    }

    /// <summary>Gets new tokens for an expired or expiring access token.</summary>
    /// <param name="refreshToken">The refresh token, which stops working.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The new tokens.</returns>
    /// <exception cref="HttpRequestException">Patreon refused the refresh token; the user must sign in again.</exception>
    public Task<PatreonToken> RefreshAsync(
        string refreshToken,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(refreshToken);
        return RequestAsync(
            [new("grant_type", "refresh_token"), new("refresh_token", refreshToken)],
            cancellationToken
        );
    }

    private async Task<PatreonToken> RequestAsync(
        IEnumerable<KeyValuePair<string, string>> form,
        CancellationToken cancellationToken
    )
    {
        using HttpRequestMessage request = new(HttpMethod.Post, _tokenEndpoint)
        {
            Content = new FormUrlEncodedContent([
                .. form,
                new("client_id", _options.ClientId),
                new("client_secret", _options.ClientSecret),
            ]),
        };
        PatreonUserAgent.AddTo(request, _httpClient);
        using HttpResponseMessage response = await _httpClient
            .SendAsync(request, cancellationToken)
            .ConfigureAwait(false);
        _ = response.EnsureSuccessStatusCode();
        PatreonToken token = await response
            .Content.ReadFromJsonAsync(
                PatreonRequestJsonContext.Default.PatreonToken,
                cancellationToken
            )
            .ConfigureAwait(false)
            ?? throw new JsonException("Patreon answered the token request with null.");
        return token with { ExpiresAt = _time.GetUtcNow().AddSeconds(token.ExpiresInSeconds) };
    }
}
