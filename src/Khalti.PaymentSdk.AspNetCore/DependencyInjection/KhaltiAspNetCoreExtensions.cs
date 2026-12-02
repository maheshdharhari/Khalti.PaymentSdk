using Khalti.PaymentSdk.AspNetCore.Callbacks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Khalti.PaymentSdk.AspNetCore.DependencyInjection;

/// <summary>
/// Service registration extensions for ASP.NET Core Khalti integration.
/// </summary>
public static class KhaltiAspNetCoreExtensions
{
    /// <summary>
    /// Registers a custom implementation of <see cref="IKhaltiCallbackHandler"/> in the DI container.
    /// </summary>
    public static IServiceCollection AddKhaltiCallbackHandler<THandler>(this IServiceCollection services)
        where THandler : class, IKhaltiCallbackHandler
    {
        ArgumentNullException.ThrowIfNull(services);
        services.TryAddScoped<IKhaltiCallbackHandler, THandler>();
        return services;
    }
}
