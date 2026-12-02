using Khalti.PaymentSdk.Models.Common;

namespace Khalti.PaymentSdk.Models.Lookup;

/// <summary>
/// Authoritative outcome of a Khalti payment verification workflow.
/// </summary>
public sealed class KhaltiVerificationResult
{
    /// <summary>
    /// Gets whether the payment was authoritatively completed and all validation constraints passed.
    /// Only fulfill orders when this property is true.
    /// </summary>
    public bool IsSuccess { get; init; }

    /// <summary>
    /// Gets the unique payment process identifier (pidx).
    /// </summary>
    public string Pidx { get; init; } = string.Empty;

    /// <summary>
    /// Gets the Khalti provider transaction ID for completed payments.
    /// </summary>
    public string? TransactionId { get; init; }

    /// <summary>
    /// Gets the normalized typed status of the transaction.
    /// </summary>
    public KhaltiPaymentStatus Status { get; init; }

    /// <summary>
    /// Gets the raw status string from the provider.
    /// </summary>
    public string RawStatus { get; init; } = string.Empty;

    /// <summary>
    /// Gets the verified payment amount in Paisa reported by Khalti.
    /// </summary>
    public long VerifiedAmountInPaisa { get; init; }

    /// <summary>
    /// Indicates whether the expected amount matched Khalti's reported amount, if an expected amount was provided.
    /// </summary>
    public bool? AmountMatches { get; init; }

    /// <summary>
    /// Gets a human-readable diagnostic message explaining the verification result.
    /// </summary>
    public string Message { get; init; } = string.Empty;

    /// <summary>
    /// Gets the underlying raw lookup response payload.
    /// </summary>
    public KhaltiLookupResponse? RawLookupResponse { get; init; }

    /// <summary>
    /// Helper to create a successful verification result.
    /// </summary>
    public static KhaltiVerificationResult Success(KhaltiLookupResponse lookup, bool? amountMatches = true) => new()
    {
        IsSuccess = true,
        Pidx = lookup.Pidx,
        TransactionId = lookup.TransactionId,
        Status = KhaltiPaymentStatus.Completed,
        RawStatus = lookup.Status,
        VerifiedAmountInPaisa = lookup.TotalAmountInPaisa,
        AmountMatches = amountMatches,
        Message = "Payment authoritatively verified as completed.",
        RawLookupResponse = lookup
    };

    /// <summary>
    /// Helper to create a failed or incomplete verification result.
    /// </summary>
    public static KhaltiVerificationResult Failure(
        string pidx, 
        string message, 
        KhaltiLookupResponse? lookup = null, 
        bool? amountMatches = null) => new()
    {
        IsSuccess = false,
        Pidx = pidx,
        TransactionId = lookup?.TransactionId,
        Status = lookup?.StatusEnum ?? KhaltiPaymentStatus.Unknown,
        RawStatus = lookup?.Status ?? string.Empty,
        VerifiedAmountInPaisa = lookup?.TotalAmountInPaisa ?? 0,
        AmountMatches = amountMatches,
        Message = message,
        RawLookupResponse = lookup
    };
}
