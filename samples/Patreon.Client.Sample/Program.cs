// Prints every Patreon webhook. README.md beside this file says how to run it.
using Patreon.Client.AspNetCore;
using Patreon.Client.DependencyInjection;
using Patreon.Client.Events;
using Patreon.Client.Webhooks;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.Services.AddPatreonClient();
await using WebApplication app = builder.Build();

string Setting(string key) =>
    app.Configuration[key]
    ?? throw new InvalidOperationException(
        $"Set {key} first: dotnet user-secrets set \"{key}\" \"<value>\""
    );

PatreonWebhookOptions options = new() { WebhookSecret = Setting("Patreon:WebhookSecret") };
app.MapPatreonWebhook("/webhooks/patreon", options, (received, context, cancellationToken) =>
    Console.Out.WriteLineAsync(Describe(received).AsMemory(), cancellationToken)
);
await app.RunAsync();

static string Describe(PatreonWebhookEvent received) =>
    received switch
    {
        PatreonMembershipWebhookEvent membership =>
            $"{membership.EventType}: {membership.Attributes?.FullName}, tiers {string.Join(", ", membership.EntitledTierTitles)}",
        PatreonPostWebhookEvent post => $"{post.EventType}: {post.Attributes?.Title}",
        _ => $"{received.EventType} for {received.ResourceType} {received.ResourceId}",
    };
