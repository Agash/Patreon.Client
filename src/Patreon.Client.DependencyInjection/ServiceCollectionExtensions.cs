using System.Net.Http.Headers;
using Agash.Webhook.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Patreon.Client.Abstractions;
using Patreon.Client.Events;
using Patreon.Client.Options;
using Patreon.Client.Webhooks;

namespace Patreon.Client.DependencyInjection;

/// <summary>Registers Patreon.Client's services.</summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds <see cref="IPatreonApiClient"/>, signed in with the options' current access token, and the webhook handler.
    /// </summary>
    /// <param name="services">The services.</param>
    /// <param name="configure">Sets the access token; null when only webhooks are received or the options are configured elsewhere.</param>
    /// <returns><paramref name="services"/>, for chaining.</returns>
    public static IServiceCollection AddPatreonClient(
        this IServiceCollection services,
        Action<PatreonClientOptions>? configure = null
    )
    {
        ArgumentNullException.ThrowIfNull(services);
        OptionsBuilder<PatreonClientOptions> options = services.AddOptions<PatreonClientOptions>();
        if (configure is not null)
        {
            _ = options.Configure(configure);
        }

        _ = services.AddHttpClient<IPatreonApiClient, PatreonApiClient>(
            static (provider, client) =>
            {
                string? token = provider
                    .GetRequiredService<IOptionsMonitor<PatreonClientOptions>>()
                    .CurrentValue.AccessToken;
                if (!string.IsNullOrEmpty(token))
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                        "Bearer",
                        token
                    );
                }
            }
        );
        services.TryAddSingleton<
            IWebhookHandler<PatreonWebhookEvent, PatreonWebhookOptions>,
            PatreonWebhookHandler
        >();
        return services;
    }
}
