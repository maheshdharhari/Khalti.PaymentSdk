using Khalti.PaymentSdk.Configuration;
using Khalti.PaymentSdk.Http;
using Khalti.PaymentSdk.Legacy.Abstractions;
using Khalti.PaymentSdk.Legacy.Clients;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Khalti.PaymentSdk.Legacy.DependencyInjection;

/// <summary>
/// Service collection registration extensions for Khalti legacy v2 support.
/// </summary>
public static class KhaltiLegacyServiceCollectionExtensions
{
    /// <summary>
    /// Adds legacy Khalti v2 token verification client support to the DI container.
    /// </summary>
    public static IServiceCollection AddKhaltiLegacySupport(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddHttpClient<IKhaltiLegacyClient, KhaltiLegacyClient>((serviceProvider, client) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<KhaltiOptions>>().Value;
            client.BaseAddress = options.GetBaseUri();
            client.Timeout = options.Timeout;
        })
        .AddHttpMessageHandler<KhaltiAuthHandler>();

        return services;
    }
}
