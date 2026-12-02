using Khalti.PaymentSdk.Models.Banks;
using Khalti.PaymentSdk.Models.Initiate;
using Khalti.PaymentSdk.Models.Lookup;
using Khalti.PaymentSdk.Models.Refund;
using Khalti.PaymentSdk.Models.Transactions;

namespace Khalti.PaymentSdk.Abstractions;

/// <summary>
/// Primary client contract for interacting with Khalti Payment Gateway APIs.
/// </summary>
public interface IKhaltiPaymentClient
{
    /// <summary>
    /// Initiates a payment session via KPG-2 Web Checkout and returns the redirect payment URL and pidx.
    /// </summary>
    /// <param name="request">The initiation request details.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A response containing the pidx, payment_url, and expiration details.</returns>
    Task<KhaltiInitiatePaymentResponse> InitiatePaymentAsync(
        KhaltiInitiatePaymentRequest request, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Executes a direct lookup of a payment session using its unique process identifier (pidx).
    /// </summary>
    /// <param name="pidx">The Khalti payment identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The raw lookup response returned by Khalti.</returns>
    Task<KhaltiLookupResponse> LookupPaymentAsync(
        string pidx, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Performs an authoritative server-to-server verification of a payment, validating completion status and expected amount.
    /// </summary>
    /// <param name="request">Verification criteria including pidx and optional expected amount/order.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A structured verification result indicating whether fulfillment may proceed.</returns>
    Task<KhaltiVerificationResult> VerifyPaymentAsync(
        KhaltiVerifyPaymentRequest request, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Processes a full or partial refund for a completed wallet or banking transaction.
    /// </summary>
    /// <param name="request">Refund parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The refund confirmation response.</returns>
    Task<KhaltiRefundResponse> RefundPaymentAsync(
        KhaltiRefundRequest request, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a paginated list of merchant transactions.
    /// </summary>
    /// <param name="query">Optional pagination parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Paginated transaction records.</returns>
    Task<KhaltiTransactionListResponse> GetTransactionsAsync(
        KhaltiTransactionQuery? query = null, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves details for a specific merchant transaction by its unique identifier (idx).
    /// </summary>
    /// <param name="idx">The transaction unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Transaction detail record.</returns>
    Task<KhaltiMerchantTransaction> GetTransactionDetailAsync(
        string idx, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves the list of partner banks supported for eBanking or Mobile Banking.
    /// </summary>
    /// <param name="paymentType">The banking payment method type.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of partner banks.</returns>
    Task<KhaltiBankListResponse> GetBanksAsync(
        KhaltiPaymentType paymentType = KhaltiPaymentType.Ebanking, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Safely reconciles and recovers an ambiguous transaction after a network timeout or unexpected error.
    /// Evaluates whether the payment actually succeeded, is still pending, or can be safely reinitiated.
    /// </summary>
    /// <param name="pidx">The payment process identifier to reconcile.</param>
    /// <param name="expectedAmountInPaisa">The expected payment amount in Paisa.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A recovery result containing status and recommended action.</returns>
    Task<KhaltiRecoveryResult> RecoverTransactionAsync(
        string pidx,
        long expectedAmountInPaisa,
        CancellationToken cancellationToken = default);
}
