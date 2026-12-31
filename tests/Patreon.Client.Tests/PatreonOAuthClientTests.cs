using System.Net;
using System.Text;
using Patreon.Client.Authentication;

namespace Patreon.Client.Tests;

/// <summary>Signing in and refreshing.</summary>
[TestClass]
public sealed class PatreonOAuthClientTests(TestContext testContext)
{
    private static readonly PatreonOAuthOptions _app = new()
    {
        ClientId = "app",
        ClientSecret = "secret",
        RedirectUri = new Uri("https://example.com/callback"),
    };

    [TestMethod]
    public void BuildAuthorizationUrl_NamesTheAppScopesAndState()
    {
        using HttpClient http = new();

        Uri address = new PatreonOAuthClient(http, _app).BuildAuthorizationUrl(
            [PatreonScopes.Campaigns, PatreonScopes.MembersEmail],
            "state"
        );

        Assert.AreEqual(
            "https://www.patreon.com/oauth2/authorize?response_type=code&client_id=app&redirect_uri=https%3A%2F%2Fexample.com%2Fcallback&scope=campaigns%20campaigns.members%5Bemail%5D&state=state",
            address.AbsoluteUri
        );
    }

    [TestMethod]
    public async Task ExchangeCodeAsync_SendsTheCodeAndTheRedirectAddress()
    {
        using TokenHandler handler = new();
        using HttpClient http = new(handler, disposeHandler: false);

        PatreonToken token = await new PatreonOAuthClient(http, _app).ExchangeCodeAsync(
            "code",
            testContext.CancellationToken
        );

        Assert.AreEqual(
            "grant_type=authorization_code&code=code&redirect_uri=https%3A%2F%2Fexample.com%2Fcallback&client_id=app&client_secret=secret",
            handler.Body
        );
        Assert.AreEqual("access", token.AccessToken);
        Assert.AreSequenceEqual([PatreonScopes.Campaigns, PatreonScopes.Identity], token.Scopes);
    }

    [TestMethod]
    public async Task RefreshAsync_MeasuresTheLifetimeFromTheClock()
    {
        using TokenHandler handler = new();
        using HttpClient http = new(handler, disposeHandler: false);

        PatreonToken token = await new PatreonOAuthClient(
            http,
            _app,
            new StoppedClock()
        ).RefreshAsync("old", testContext.CancellationToken);

        Assert.AreEqual(
            "grant_type=refresh_token&refresh_token=old&client_id=app&client_secret=secret",
            handler.Body
        );
        Assert.AreEqual(StoppedClock.Now.AddDays(31), token.ExpiresAt);
        Assert.AreEqual("next", token.RefreshToken);
    }

    private sealed class StoppedClock : TimeProvider
    {
        public static DateTimeOffset Now { get; } = new(2026, 12, 1, 0, 0, 0, TimeSpan.Zero);

        public override DateTimeOffset GetUtcNow() => Now;
    }

    private sealed class TokenHandler : HttpMessageHandler
    {
        public string? Body { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            Body = request.Content is null
                ? null
                : await request.Content.ReadAsStringAsync(cancellationToken);
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    """{"access_token":"access","refresh_token":"next","expires_in":"2678400","scope":"campaigns identity","token_type":"Bearer"}""",
                    Encoding.UTF8,
                    "application/json"
                ),
            };
        }
    }
}
