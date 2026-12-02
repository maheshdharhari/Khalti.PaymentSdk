using System.Text.Json.Serialization;
using Khalti.PaymentSdk.Models.Common;

namespace Khalti.PaymentSdk.Models.Lookup;

/// <summary>
/// Response payload returned by Khalti's payment lookup verification API (/api/v2/epayment/lookup/).
/// </summary>
public sealed class KhaltiLookupResponse
{
    /// <summary>
    /// Gets or sets the unique payment process identifier.
    /// </summary>
    [JsonPropertyName("pidx")]
    public string Pidx { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the total verified transaction amount in Paisa.
    /// </summary>
    [JsonPropertyName("total_amount")]
    public long TotalAmountInPaisa { get; set; }

    /// <summary>
    /// Gets or sets the raw status string returned by Khalti (e.g. "Completed", "Pending", "User canceled").
    /// </summary>
    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the authoritative Khalti transaction identifier for successful payments.
    /// </summary>
    [JsonPropertyName("transaction_id")]
    public string? TransactionId { get; set; }

    /// <summary>
    /// Gets or sets the fee amount charged in Paisa.
    /// </summary>
    [JsonPropertyName("fee")]
    public long? FeeInPaisa { get; set; }

    /// <summary>
    /// Gets or sets whether this transaction has been refunded.
    /// </summary>
    [JsonPropertyName("refunded")]
    public bool Refunded { get; set; }

    /// <summary>
    /// Gets the normalized typed payment status.
    /// </summary>
    [JsonIgnore]
    public KhaltiPaymentStatus StatusEnum => KhaltiPaymentStatusExtensions.ParseKhaltiStatus(Status);

    /// <summary>
    /// Gets whether the transaction has authoritatively succeeded (Status is "Completed").
    /// </summary>
    [JsonIgnore]
    public bool IsCompleted => StatusEnum == KhaltiPaymentStatus.Completed;

    /// <summary>
    /// Gets the verified total amount as <see cref="KhaltiMoney"/>.
    /// </summary>
    [JsonIgnore]
    public KhaltiMoney TotalAmount => KhaltiMoney.FromPaisa(TotalAmountInPaisa);
}
