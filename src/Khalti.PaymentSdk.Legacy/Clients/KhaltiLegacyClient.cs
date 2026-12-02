using System.Net;
using System.Text;
using Khalti.PaymentSdk.Configuration;
using Khalti.PaymentSdk.Exceptions;
using Khalti.PaymentSdk.Http;
using Khalti.PaymentSdk.Legacy.Abstractions;
using Khalti.PaymentSdk.Legacy.Models;
using Khalti.PaymentSdk.Models.Common;
using Khalti.PaymentSdk.Serialization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace Khalti.PaymentSdk.Legacy.Clients;

/// <summary>
/// Client for legacy Khalti v2 token verification.
/// </summary>
public sealed class KhaltiLegacyClient : IKhaltiLegacyClient
{
    private readonly HttpClient _httpClient;
    private readonly IOptions<KhaltiOptions> _options;
    private readonly ILogger<KhaltiLegacyClient> _logger;

    public KhaltiLegacyClient(
        HttpClient httpClient,
        IOptions<KhaltiOptions> options,
        ILogger<KhaltiLegacyClient>? logger = null)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _options = options ?? throw new ArgumentNullException(nameof(options));
        _logger = logger ?? NullLogger<KhaltiLegacyClient>.Instance;
    }

    /// <inheritdoc />
    public async Task<KhaltiLegacyVerifyResponse> VerifyTokenAsync(
        KhaltiLegacyVerifyRequest request, 
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        request.Validate();

        _logger.LogInformation("Verifying legacy Khalti token for amount: {AmountInPaisa} paisa", request.AmountInPaisa);

        var json = KhaltiJsonSerializer.Serialize(request);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");

        HttpResponseMessage response;
        try
        {
            response = await _httpClient.PostAsync(KhaltiApiEndpoints.LegacyVerify, content, cancellationToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new KhaltiTimeoutException("Timeout while verifying legacy payment token.", ex);
        }
        catch (HttpRequestException ex)
        {
            throw new KhaltiNetworkException($"Network failure communicating with Khalti during legacy verify: {ex.Message}", ex);
        }

        var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);

        if (!response.IsSuccessStatusCode)
        {
            var error = KhaltiErrorResponse.Parse(body);
            var msg = error.Detail ?? $"Legacy verification failed with HTTP {(int)response.StatusCode}";

            if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
            {
                throw new KhaltiAuthenticationException(msg, response.StatusCode);
            }

            throw new KhaltiApiException(msg, response.StatusCode, body, error.FieldErrors);
        }

        var result = KhaltiJsonSerializer.Deserialize<KhaltiLegacyVerifyResponse>(body);
        if (result == null || string.IsNullOrWhiteSpace(result.Idx))
        {
            throw new KhaltiApiException("Invalid or empty response received from legacy verify endpoint.", HttpStatusCode.OK, body);
        }

        return result;
    }
}
