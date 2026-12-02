using System.Diagnostics;
using Khalti.PaymentSdk.Security;
using Microsoft.Extensions.Logging;

namespace Khalti.PaymentSdk.Http;

/// <summary>
/// HTTP delegating handler that safely logs outbound Khalti API calls with latency tracking and credential redaction.
/// </summary>
public sealed class KhaltiLoggingDelegatingHandler : DelegatingHandler
{
    private readonly ILogger<KhaltiLoggingDelegatingHandler> _logger;

    public KhaltiLoggingDelegatingHandler(ILogger<KhaltiLoggingDelegatingHandler> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, 
        CancellationToken cancellationToken)
    {
        var sanitizedUri = KhaltiSanitizer.SanitizeUri(request.RequestUri);
        var stopwatch = Stopwatch.StartNew();

        _logger.LogInformation("Start processing HTTP request {Method} {Uri}", request.Method, sanitizedUri);

        HttpResponseMessage response;
        try
        {
            response = await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(
                ex, 
                "HTTP {Method} to Khalti failed after {ElapsedMs}ms: {Uri}", 
                request.Method, 
                stopwatch.ElapsedMilliseconds, 
                sanitizedUri);
            throw;
        }

        stopwatch.Stop();
        _logger.LogInformation(
            "End processing HTTP request after {ElapsedMs}ms - {StatusCode}: {Uri}", 
            stopwatch.ElapsedMilliseconds, 
            (int)response.StatusCode, 
            sanitizedUri);

        return response;
    }
}
