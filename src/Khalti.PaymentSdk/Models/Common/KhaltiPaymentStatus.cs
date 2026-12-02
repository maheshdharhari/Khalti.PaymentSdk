namespace Khalti.PaymentSdk.Models.Common;

/// <summary>
/// Normalized payment statuses for Khalti transactions.
/// </summary>
public enum KhaltiPaymentStatus
{
    /// <summary>
    /// Unknown or unmapped transaction state.
    /// </summary>
    Unknown = 0,

    /// <summary>
    /// The payment session has been created and initiated by the user.
    /// </summary>
    Initiated,

    /// <summary>
    /// Transaction is pending confirmation or bank clearing.
    /// </summary>
    Pending,

    /// <summary>
    /// Transaction has been successfully paid and completed.
    /// </summary>
    Completed,

    /// <summary>
    /// The payment session timed out without being completed.
    /// </summary>
    Expired,

    /// <summary>
    /// The customer canceled the transaction on the payment portal.
    /// </summary>
    UserCanceled,

    /// <summary>
    /// The transaction has been fully refunded.
    /// </summary>
    Refunded,

    /// <summary>
    /// A partial refund has been issued for this transaction.
    /// </summary>
    PartiallyRefunded
}

/// <summary>
/// Extensions for mapping raw Khalti status strings to <see cref="KhaltiPaymentStatus"/>.
/// </summary>
public static class KhaltiPaymentStatusExtensions
{
    /// <summary>
    /// Maps a raw status string returned by Khalti to a strongly typed <see cref="KhaltiPaymentStatus"/>.
    /// </summary>
    public static KhaltiPaymentStatus ParseKhaltiStatus(string? status)
    {
        if (string.IsNullOrWhiteSpace(status))
        {
            return KhaltiPaymentStatus.Unknown;
        }

        return status.Trim().ToLowerInvariant() switch
        {
            "completed" => KhaltiPaymentStatus.Completed,
            "pending" => KhaltiPaymentStatus.Pending,
            "initiated" => KhaltiPaymentStatus.Initiated,
            "expired" => KhaltiPaymentStatus.Expired,
            "user canceled" or "user_canceled" or "canceled" or "cancelled" => KhaltiPaymentStatus.UserCanceled,
            "refunded" => KhaltiPaymentStatus.Refunded,
            "partially refunded" or "partially_refunded" => KhaltiPaymentStatus.PartiallyRefunded,
            _ => KhaltiPaymentStatus.Unknown
        };
    }
}
