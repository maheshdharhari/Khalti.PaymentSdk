using System.Net.Http.Headers;
using Khalti.PaymentSdk.Configuration;
using Khalti.PaymentSdk.Exceptions;
using Microsoft.Extensions.Options;

namespace Khalti.PaymentSdk.Http;

/// <summary>
/// HTTP message handler that injects Khalti authentication headers and enforces security constraints.
/// </summary>
public sealed class KhaltiAuthHandler : DelegatingHandler
{
    private readonly IOptions<KhaltiOptions> _options;

    public KhaltiAuthHandler(IOptions<KhaltiOptions> options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, 
        CancellationToken cancellationToken)
    {
        var options = _options.Value;

        // Security check: Production must use HTTPS
        if (options.Environment == KhaltiEnvironment.Production && request.RequestUri != null && request.RequestUri.Scheme != Uri.UriSchemeHttps)
        {
            throw new KhaltiConfigurationException($"Insecure HTTP request to '{request.RequestUri}' is forbidden in Production.");
        }

        // Set User-Agent
        if (!request.Headers.UserAgent.Any())
        {
            request.Headers.UserAgent.Add(new ProductInfoHeaderValue("KhaltiPaymentSdk-DotNet", "1.0.0"));
        }

        // Attach Authorization header if not already present and not a public bank query
        var isBankQuery = request.RequestUri?.AbsolutePath.Contains("api/v5/bank", StringComparison.OrdinalIgnoreCase) == true;
        if (!isBankQuery && request.Headers.Authorization == null && !string.IsNullOrWhiteSpace(options.SecretKey))
        {
            request.Headers.TryAddWithoutValidation("Authorization", $"Key {options.SecretKey}");
        }

        return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
    }
}
