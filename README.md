# Patreon.Client

[![NuGet](https://img.shields.io/nuget/v/Patreon.Client.svg?include_prereleases)](https://www.nuget.org/packages/Patreon.Client/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE.txt)

The [Patreon API v2](https://docs.patreon.com/) and its webhooks for .NET, with typed resources and relationships.

| Package | Holds |
| --- | --- |
| `Patreon.Client` | The API client, sign-in, the webhook handler and the models. |
| `Patreon.Client.AspNetCore` | `MapPatreonWebhook` for ASP.NET Core. |
| `Patreon.Client.DependencyInjection` | `AddPatreonClient` for the service collection. |

All run on .NET 11 and .NET 10 and are ready for Native AOT.

## Call the API

```csharp
builder.Services.AddPatreonClient(options => options.AccessToken = builder.Configuration["Patreon:AccessToken"]);

IPatreonApiClient patreon = app.Services.GetRequiredService<IPatreonApiClient>();
PatreonSelection selection = new() { Include = ["currently_entitled_tiers"] };
await foreach (var page in patreon.GetCampaignMembersAsync(campaignId, selection))
{
    JsonApiIncludedIndex included = new(page.Included);
    foreach (var member in page.Data)
    {
        var tiers = included.FindAll<TierAttributes>(member.Relationships?.CurrentlyEntitledTiers);
        Console.WriteLine($"{member.Attributes?.FullName}: {string.Join(", ", tiers.Select(tier => tier.Attributes?.Title))}");
    }
}
```

- Patreon returns only the attributes a request names. The client asks for all of them except email addresses; name those
  yourself through `PatreonSelection.Fields`.
- `Include` brings related resources along, and `JsonApiIncludedIndex` finds them by relationship.
- A refusal throws `PatreonApiException` with Patreon's errors.

It covers the identity, campaigns, tiers, benefits, members, posts, lives and webhooks.

## Sign in

```csharp
PatreonOAuthClient signIn = new(httpClient, new PatreonOAuthOptions
{
    ClientId = "client-id",
    ClientSecret = "client-secret",
    RedirectUri = new Uri("https://example.com/patreon/callback"),
});
Uri address = signIn.BuildAuthorizationUrl([PatreonScopes.Identity, PatreonScopes.Campaigns], state);
PatreonToken token = await signIn.ExchangeCodeAsync(code);
```

A refresh token works once: store the token `RefreshAsync` returns.

## Receive webhooks

```csharp
PatreonWebhookOptions options = new() { WebhookSecret = builder.Configuration["Patreon:WebhookSecret"]! };
app.MapPatreonWebhook("/webhooks/patreon", options, (received, context, ct) =>
{
    if (received is PatreonMembershipWebhookEvent membership)
    {
        Console.WriteLine($"{membership.EventType}: {membership.Attributes?.FullName}");
    }

    return Task.CompletedTask;
});
```

| Triggers | Event |
| --- | --- |
| `members:create`, `members:update`, `members:delete` | `PatreonMemberWebhookEvent` |
| `members:pledge:create`, `members:pledge:update`, `members:pledge:delete` | `PatreonPledgeWebhookEvent` |
| `posts:publish`, `posts:update`, `posts:delete` | `PatreonPostWebhookEvent` |
| anything else | `PatreonUnknownWebhookEvent` with the payload |

A membership event also names the tiers the member is entitled to and the campaign, whose currency its amounts are in.
Email addresses are only there when the webhook's scopes allow them.

Register the address through the API and keep the secret it returns:

```csharp
var webhook = await patreon.CreateWebhookAsync(
    campaignId, new Uri("https://example.com/webhooks/patreon"), PatreonWebhookTriggers.All);
string? secret = webhook.Data.Attributes?.Secret;
```

Patreon retries a failed delivery after 30 seconds, 5 minutes, 15 minutes, 1 hour, 3 hours, 1 day and 1 week, and pauses
the webhook when it keeps failing. `UpdateWebhookAsync(id, paused: false)` resumes it and sends what is waiting.

Outside ASP.NET Core, read the request into a `WebhookRequest` and call `PatreonWebhookHandler.HandleAsync`.

## Development

```bash
dotnet test --solution Patreon.Client.slnx
```

[The sample](samples/Patreon.Client.Sample) prints every webhook.
