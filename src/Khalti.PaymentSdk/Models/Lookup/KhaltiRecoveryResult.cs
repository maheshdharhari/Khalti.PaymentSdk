using Khalti.PaymentSdk.Models.Common;

namespace Khalti.PaymentSdk.Models.Lookup;

/// <summary>
/// Result and actionable guidance from recovering an ambiguous transaction after a network timeout or error.
/// </summary>
public sealed class KhaltiRecoveryResult
{
    /// <summary>
    /// Gets the payment process identifier.
    /// </summary>
    public string Pidx { get; init; } = string.Empty;

    /// <summary>
    /// Gets the authoritative transaction ID if completed.
    /// </summary>
    public string? TransactionId { get; init; }

    /// <summary>
    /// Gets the resolved status of the transaction.
    /// </summary>
    public KhaltiPaymentStatus Status { get; init; }

    /// <summary>
    /// Indicates whether the transaction has authoritatively succeeded and matched expected amount.
    /// </summary>
    public bool IsPaid { get; init; }

    /// <summary>
    /// Indicates whether it is safe for the merchant to initiate a brand-new payment session without double-charging.
    /// </summary>
    public bool CanRetrySafely { get; init; }

    /// <summary>
    /// Indicates whether the transaction is in an ambiguous state (e.g. Pending, Initiated), requiring continued polling.
    /// </summary>
    public bool IsAmbiguous { get; init; }

    /// <summary>
    /// Actionable recommendation for the application.
    /// </summary>
    public string ActionRecommendation { get; init; } = string.Empty;

    /// <summary>
    /// Underlying verification result, if lookup succeeded.
    /// </summary>
    public KhaltiVerificationResult? VerificationResult { get; init; }
}

