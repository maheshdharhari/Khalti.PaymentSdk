using Khalti.PaymentSdk.Abstractions;
using Khalti.PaymentSdk.Common;
using Khalti.PaymentSdk.Configuration;
using Khalti.PaymentSdk.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace Khalti.PaymentSdk.DependencyInjection;

/// <summary>
/// Extension methods for configuring and registering Khalti Payment SDK services in the .NET Dependency Injection container.
/// </summary>
public static class KhaltiServiceCollectionExtensions
{
    /// <summary>
    /// Adds Khalti Payment SDK services using a configuration action.
    /// </summary>
    public static IServiceCollection AddKhaltiPaymentSdk(
        this IServiceCollection services, 
        Action<KhaltiOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configure);

        services.Configure(configure);
        return RegisterCoreServices(services);
    }

    /// <summary>
    /// Adds Khalti Payment SDK services bound to an <see cref="IConfiguration"/> section.
    /// </summary>
    public static IServiceCollection AddKhaltiPaymentSdk(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var section = configuration.GetSection(KhaltiOptions.SectionName);
        services.Configure<KhaltiOptions>(section);
        return RegisterCoreServices(services);
    }

    private static IServiceCollection RegisterCoreServices(IServiceCollection services)
    {
        // Startup option validation
        services.TryAddSingleton<IValidateOptions<KhaltiOptions>, KhaltiOptionsValidator>();

        // Default thread-safe idempotency store
        services.TryAddSingleton<IKhaltiIdempotencyStore, InMemoryKhaltiIdempotencyStore>();

        // Delegating handlers for auth & diagnostic logging
        services.TryAddTransient<KhaltiAuthHandler>();
        services.TryAddTransient<KhaltiLoggingDelegatingHandler>();

        // Register typed HTTP client with logging and authentication pipeline
        services.AddHttpClient<IKhaltiPaymentClient, KhaltiPaymentClient>((serviceProvider, client) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<KhaltiOptions>>().Value;
            client.BaseAddress = options.GetBaseUri();
            client.Timeout = options.Timeout;
        })
        .AddHttpMessageHandler<KhaltiLoggingDelegatingHandler>()
        .AddHttpMessageHandler<KhaltiAuthHandler>();

        return services;
    }
}
