namespace Khalti.PaymentSdk.Models.Lookup;

/// <summary>
/// Parameters for executing an authoritative server-side payment verification.
/// </summary>
public sealed class KhaltiVerifyPaymentRequest
{
    /// <summary>
    /// Gets or sets the Khalti payment identifier (pidx).
    /// </summary>
    public string Pidx { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the expected payment amount in Paisa to guard against price-tampering attacks.
    /// If provided, verification will fail if Khalti's reported total amount does not match.
    /// </summary>
    public long? ExpectedAmountInPaisa { get; set; }

    /// <summary>
    /// Gets or sets the expected merchant purchase order identifier to correlate against order records.
    /// </summary>
    public string? ExpectedPurchaseOrderId { get; set; }

    public KhaltiVerifyPaymentRequest() { }

    public KhaltiVerifyPaymentRequest(string pidx, long? expectedAmountInPaisa = null, string? expectedPurchaseOrderId = null)
    {
        Pidx = pidx;
        ExpectedAmountInPaisa = expectedAmountInPaisa;
        ExpectedPurchaseOrderId = expectedPurchaseOrderId;
    }
}
