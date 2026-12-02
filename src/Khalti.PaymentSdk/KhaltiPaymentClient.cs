using System.Net;
using System.Net.Http.Headers;
using System.Text;
using Khalti.PaymentSdk.Abstractions;
using Khalti.PaymentSdk.Configuration;
using Khalti.PaymentSdk.Exceptions;
using Khalti.PaymentSdk.Http;
using Khalti.PaymentSdk.Models.Banks;
using Khalti.PaymentSdk.Models.Common;
using Khalti.PaymentSdk.Models.Initiate;
using Khalti.PaymentSdk.Models.Lookup;
using Khalti.PaymentSdk.Models.Refund;
using Khalti.PaymentSdk.Models.Transactions;
using Khalti.PaymentSdk.Serialization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace Khalti.PaymentSdk;

/// <summary>
/// Authoritative HTTP client implementation for Khalti Payment Gateway (KPG-2).
/// </summary>
public sealed class KhaltiPaymentClient : IKhaltiPaymentClient
{
    private readonly HttpClient _httpClient;
    private readonly IOptions<KhaltiOptions> _options;
    private readonly ILogger<KhaltiPaymentClient> _logger;

    public KhaltiPaymentClient(
        HttpClient httpClient,
        IOptions<KhaltiOptions> options,
        ILogger<KhaltiPaymentClient>? logger = null)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _options = options ?? throw new ArgumentNullException(nameof(options));
        _logger = logger ?? NullLogger<KhaltiPaymentClient>.Instance;
    }

    /// <inheritdoc />
    public async Task<KhaltiInitiatePaymentResponse> InitiatePaymentAsync(
        KhaltiInitiatePaymentRequest request, 
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        request.Validate();

        _logger.LogInformation(
            "Initiating Khalti payment for PurchaseOrderId: {PurchaseOrderId}, Amount: {AmountInPaisa} paisa",
            request.PurchaseOrderId,
            request.AmountInPaisa);

        var json = KhaltiJsonSerializer.Serialize(request);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await SendRequestAsync(
            () => _httpClient.PostAsync(KhaltiApiEndpoints.Initiate, content, cancellationToken),
            "InitiatePayment",
            cancellationToken).ConfigureAwait(false);

        var result = KhaltiJsonSerializer.Deserialize<KhaltiInitiatePaymentResponse>(response);
        if (result == null || string.IsNullOrWhiteSpace(result.Pidx) || string.IsNullOrWhiteSpace(result.PaymentUrl))
        {
            throw new KhaltiApiException("Khalti returned an invalid or empty payment initiation response.", HttpStatusCode.OK, response);
        }

        _logger.LogInformation(
            "Khalti payment initiated successfully. Pidx: {Pidx}, PaymentUrl: {PaymentUrl}",
            result.Pidx,
            result.PaymentUrl);

        return result;
    }

    /// <inheritdoc />
    public async Task<KhaltiLookupResponse> LookupPaymentAsync(
        string pidx, 
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(pidx))
        {
            throw new KhaltiValidationException("Pidx is required to perform payment lookup.");
        }

        _logger.LogInformation("Querying Khalti transaction status for Pidx: {Pidx}", pidx);

        var payload = new KhaltiLookupRequest(pidx);
        var json = KhaltiJsonSerializer.Serialize(payload);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await SendRequestAsync(
            () => _httpClient.PostAsync(KhaltiApiEndpoints.Lookup, content, cancellationToken),
            "LookupPayment",
            cancellationToken,
            pidx).ConfigureAwait(false);

        var result = KhaltiJsonSerializer.Deserialize<KhaltiLookupResponse>(response);
        if (result == null || string.IsNullOrWhiteSpace(result.Pidx))
        {
            throw new KhaltiApiException($"Khalti returned an invalid lookup response for Pidx '{pidx}'.", HttpStatusCode.OK, response);
        }

        _logger.LogInformation(
            "Khalti lookup completed for Pidx: {Pidx}. Status: {Status}, TotalAmount: {TotalAmount} paisa",
            result.Pidx,
            result.Status,
            result.TotalAmountInPaisa);

        return result;
    }

    /// <inheritdoc />
    public async Task<KhaltiVerificationResult> VerifyPaymentAsync(
        KhaltiVerifyPaymentRequest request, 
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.Pidx))
        {
            throw new KhaltiValidationException("Pidx is required for payment verification.");
        }

        KhaltiLookupResponse lookup;
        try
        {
            lookup = await LookupPaymentAsync(request.Pidx, cancellationToken).ConfigureAwait(false);
        }
        catch (KhaltiTransactionNotFoundException)
        {
            _logger.LogWarning("Verification failed: Pidx {Pidx} was not found on Khalti gateway.", request.Pidx);
            return KhaltiVerificationResult.Failure(request.Pidx, "Transaction was not found on Khalti gateway.");
        }
        catch (KhaltiApiException ex)
        {
            _logger.LogWarning(ex, "Verification failed due to Khalti API error for Pidx {Pidx}", request.Pidx);
            return KhaltiVerificationResult.Failure(request.Pidx, $"Verification lookup failed: {ex.Message}");
        }

        // Check authoritative completion status
        if (!lookup.IsCompleted)
        {
            _logger.LogWarning(
                "Payment verification incomplete for Pidx: {Pidx}. Reported Status: {Status}",
                request.Pidx,
                lookup.Status);

            return KhaltiVerificationResult.Failure(
                request.Pidx, 
                $"Payment is not completed. Current status is '{lookup.Status}'.",
                lookup);
        }

        // Check amount match if expected amount is provided
        bool? amountMatches = null;
        if (request.ExpectedAmountInPaisa.HasValue)
        {
            amountMatches = lookup.TotalAmountInPaisa == request.ExpectedAmountInPaisa.Value;
            if (!amountMatches.Value)
            {
                _logger.LogCritical(
                    "Amount mismatch detected for Pidx: {Pidx}! Expected: {Expected} paisa, Verified: {Actual} paisa",
                    request.Pidx,
                    request.ExpectedAmountInPaisa.Value,
                    lookup.TotalAmountInPaisa);

                return KhaltiVerificationResult.Failure(
                    request.Pidx,
                    $"Payment amount mismatch! Expected {request.ExpectedAmountInPaisa.Value} paisa, but Khalti reported {lookup.TotalAmountInPaisa} paisa.",
                    lookup,
                    amountMatches: false);
            }
        }

        _logger.LogInformation(
            "Payment verification succeeded for Pidx: {Pidx}, TxnId: {TransactionId}, Amount: {Amount} paisa",
            lookup.Pidx,
            lookup.TransactionId,
            lookup.TotalAmountInPaisa);

        return KhaltiVerificationResult.Success(lookup, amountMatches);
    }

    /// <inheritdoc />
    public async Task<KhaltiRefundResponse> RefundPaymentAsync(
        KhaltiRefundRequest request, 
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        request.Validate();

        _logger.LogInformation(
            "Initiating refund for TransactionId: {TransactionId}, Amount: {AmountInPaisa} paisa",
            request.TransactionId,
            request.AmountInPaisa);

        var endpoint = KhaltiApiEndpoints.Refund(request.TransactionId);
        var json = KhaltiJsonSerializer.Serialize(request);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await SendRequestAsync(
            () => _httpClient.PostAsync(endpoint, content, cancellationToken),
            "RefundPayment",
            cancellationToken,
            request.TransactionId).ConfigureAwait(false);

        var result = KhaltiJsonSerializer.Deserialize<KhaltiRefundResponse>(response) ?? new KhaltiRefundResponse { Detail = response };

        _logger.LogInformation("Refund processed for TransactionId: {TransactionId}. Detail: {Detail}", request.TransactionId, result.Detail);
        return result;
    }

    /// <inheritdoc />
    public async Task<KhaltiTransactionListResponse> GetTransactionsAsync(
        KhaltiTransactionQuery? query = null, 
        CancellationToken cancellationToken = default)
    {
        query ??= new KhaltiTransactionQuery();
        var url = KhaltiApiEndpoints.MerchantTransactions + query.ToQueryString();

        var response = await SendRequestAsync(
            () => _httpClient.GetAsync(url, cancellationToken),
            "GetTransactions",
            cancellationToken).ConfigureAwait(false);

        return KhaltiJsonSerializer.Deserialize<KhaltiTransactionListResponse>(response) ?? new KhaltiTransactionListResponse();
    }

    /// <inheritdoc />
    public async Task<KhaltiMerchantTransaction> GetTransactionDetailAsync(
        string idx, 
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(idx))
        {
            throw new KhaltiValidationException("Transaction idx is required.");
        }

        var url = KhaltiApiEndpoints.TransactionDetail(idx);

        var response = await SendRequestAsync(
            () => _httpClient.GetAsync(url, cancellationToken),
            "GetTransactionDetail",
            cancellationToken,
            idx).ConfigureAwait(false);

        var result = KhaltiJsonSerializer.Deserialize<KhaltiMerchantTransaction>(response);
        if (result == null || string.IsNullOrWhiteSpace(result.Idx))
        {
            throw new KhaltiApiException($"Khalti returned an invalid transaction detail response for idx '{idx}'.", HttpStatusCode.OK, response);
        }

        return result;
    }

    /// <inheritdoc />
    public async Task<KhaltiBankListResponse> GetBanksAsync(
        KhaltiPaymentType paymentType = KhaltiPaymentType.Ebanking, 
        CancellationToken cancellationToken = default)
    {
        var url = KhaltiApiEndpoints.Banks(paymentType);

        var response = await SendRequestAsync(
            () => _httpClient.GetAsync(url, cancellationToken),
            "GetBanks",
            cancellationToken).ConfigureAwait(false);

        return KhaltiJsonSerializer.Deserialize<KhaltiBankListResponse>(response) ?? new KhaltiBankListResponse();
    }

    /// <inheritdoc />
    public async Task<KhaltiRecoveryResult> RecoverTransactionAsync(
        string pidx,
        long expectedAmountInPaisa,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(pidx))
        {
            throw new KhaltiValidationException("Pidx is required to perform transaction recovery.");
        }

        _logger.LogInformation("Attempting safe transaction recovery for Pidx: {Pidx}, ExpectedAmount: {Amount} paisa", pidx, expectedAmountInPaisa);

        KhaltiVerificationResult verification;
        try
        {
            verification = await VerifyPaymentAsync(
                new KhaltiVerifyPaymentRequest
                {
                    Pidx = pidx,
                    ExpectedAmountInPaisa = expectedAmountInPaisa
                },
                cancellationToken).ConfigureAwait(false);
        }
        catch (KhaltiTransactionNotFoundException)
        {
            return new KhaltiRecoveryResult
            {
                Pidx = pidx,
                Status = KhaltiPaymentStatus.Unknown,
                IsPaid = false,
                CanRetrySafely = true,
                IsAmbiguous = false,
                ActionRecommendation = "Transaction not found on gateway. Safe to initiate a new payment session."
            };
        }

        if (verification.IsSuccess)
        {
            return new KhaltiRecoveryResult
            {
                Pidx = pidx,
                TransactionId = verification.TransactionId,
                Status = KhaltiPaymentStatus.Completed,
                IsPaid = true,
                CanRetrySafely = false,
                IsAmbiguous = false,
                ActionRecommendation = "Payment authoritatively verified as completed. Safe to fulfill order.",
                VerificationResult = verification
            };
        }

        if (verification.Status is KhaltiPaymentStatus.Pending or KhaltiPaymentStatus.Initiated)
        {
            return new KhaltiRecoveryResult
            {
                Pidx = pidx,
                Status = verification.Status,
                IsPaid = false,
                CanRetrySafely = false,
                IsAmbiguous = true,
                ActionRecommendation = $"Payment is currently '{verification.Status}'. Do NOT initiate a duplicate payment; retry verification later.",
                VerificationResult = verification
            };
        }

        // Session ended (Expired, UserCanceled, Refunded)
        return new KhaltiRecoveryResult
        {
            Pidx = pidx,
            Status = verification.Status,
            IsPaid = false,
            CanRetrySafely = true,
            IsAmbiguous = false,
            ActionRecommendation = $"Payment session terminated ({verification.Status}). Safe to initiate a new payment session.",
            VerificationResult = verification
        };
    }

    private async Task<string> SendRequestAsync(
        Func<Task<HttpResponseMessage>> sendFunc,
        string operationName,
        CancellationToken cancellationToken,
        string? identifier = null)
    {
        HttpResponseMessage response;
        try
        {
            response = await sendFunc().ConfigureAwait(false);
        }
        catch (OperationCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogError(ex, "Timeout occurred during Khalti operation '{Operation}'", operationName);
            throw new KhaltiTimeoutException($"Request timed out while executing '{operationName}'.", ex);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Network transport failure during Khalti operation '{Operation}'", operationName);
            throw new KhaltiNetworkException($"Network failure communicating with Khalti during '{operationName}': {ex.Message}", ex);
        }

        var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);

        if (response.IsSuccessStatusCode)
        {
            return body;
        }

        // Error handling
        var error = KhaltiErrorResponse.Parse(body);
        var errorMessage = !string.IsNullOrWhiteSpace(error.Detail)
            ? error.Detail
            : $"Khalti API request failed with status code {(int)response.StatusCode} ({response.StatusCode}).";

        _logger.LogWarning(
            "Khalti operation '{Operation}' failed with HTTP {StatusCode}: {ErrorMessage}",
            operationName,
            (int)response.StatusCode,
            errorMessage);

        if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
        {
            throw new KhaltiAuthenticationException(
                $"Khalti authentication failed ({(int)response.StatusCode} {response.StatusCode}): {errorMessage}",
                response.StatusCode);
        }

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            throw new KhaltiTransactionNotFoundException(
                $"Requested transaction or resource was not found on Khalti ({(int)response.StatusCode}): {errorMessage}",
                identifier,
                body);
        }

        throw new KhaltiApiException(errorMessage, response.StatusCode, body, error.FieldErrors);
    }
}
