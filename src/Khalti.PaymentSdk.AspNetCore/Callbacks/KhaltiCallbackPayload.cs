using Khalti.PaymentSdk.Models.Common;

namespace Khalti.PaymentSdk.AspNetCore.Callbacks;

/// <summary>
/// Structured representation of query parameters delivered by Khalti to the merchant's return_url.
/// </summary>
public sealed class KhaltiCallbackPayload
{
    /// <summary>
    /// Gets the unique payment process identifier.
    /// </summary>
    public string Pidx { get; init; } = string.Empty;

    /// <summary>
    /// Gets the tentative transaction status reported in the redirect query string.
    /// Warning: Do not trust this value as definitive proof of payment; call lookup API.
    /// </summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>
    /// Gets the Khalti transaction identifier, if provided.
    /// </summary>
    public string? TransactionId { get; init; }

    /// <summary>
    /// Gets the payment amount in Paisa reported in the query string.
    /// </summary>
    public long? AmountInPaisa { get; init; }

    /// <summary>
    /// Gets the total payment amount in Paisa reported in the query string.
    /// </summary>
    public long? TotalAmountInPaisa { get; init; }

    /// <summary>
    /// Gets the customer's Khalti mobile number, if provided.
    /// </summary>
    public string? Mobile { get; init; }

    /// <summary>
    /// Gets the merchant's purchase order identifier, if provided.
    /// </summary>
    public string? PurchaseOrderId { get; init; }

    /// <summary>
    /// Gets the purchase order name, if provided.
    /// </summary>
    public string? PurchaseOrderName { get; init; }

    /// <summary>
    /// Gets the normalized typed status of the callback.
    /// </summary>
    public KhaltiPaymentStatus StatusEnum => KhaltiPaymentStatusExtensions.ParseKhaltiStatus(Status);

    /// <summary>
    /// Indicates whether the reported status is Completed.
    /// Authoritative server verification is still required.
    /// </summary>
    public bool IsReportedCompleted => StatusEnum == KhaltiPaymentStatus.Completed;
}
