using System.Text.Json;
using System.Text.Json.Serialization;

namespace Khalti.PaymentSdk.Models.Transactions;

/// <summary>
/// Detailed record of a merchant transaction in Khalti.
/// </summary>
public sealed class KhaltiMerchantTransaction
{
    /// <summary>
    /// Gets or sets the unique transaction identifier (idx).
    /// </summary>
    [JsonPropertyName("idx")]
    public string Idx { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the transaction amount in Paisa.
    /// </summary>
    [JsonPropertyName("amount")]
    public long AmountInPaisa { get; set; }

    /// <summary>
    /// Gets or sets the fee amount charged in Paisa.
    /// </summary>
    [JsonPropertyName("fee_amount")]
    public long FeeAmountInPaisa { get; set; }

    /// <summary>
    /// Gets or sets the creation timestamp string.
    /// </summary>
    [JsonPropertyName("created_on")]
    public string? CreatedOn { get; set; }

    /// <summary>
    /// Gets or sets whether this transaction has been refunded.
    /// </summary>
    [JsonPropertyName("refunded")]
    public bool Refunded { get; set; }

    /// <summary>
    /// Gets or sets whether this transaction can be refunded.
    /// </summary>
    [JsonPropertyName("can_refund")]
    public bool? CanRefund { get; set; }

    /// <summary>
    /// Gets or sets whether this transaction can be completed.
    /// </summary>
    [JsonPropertyName("can_complete")]
    public bool? CanComplete { get; set; }

    /// <summary>
    /// Gets or sets user details associated with the transaction.
    /// </summary>
    [JsonPropertyName("user")]
    public KhaltiTransactionActor? User { get; set; }

    /// <summary>
    /// Gets or sets merchant details associated with the transaction.
    /// </summary>
    [JsonPropertyName("merchant")]
    public KhaltiTransactionActor? Merchant { get; set; }

    /// <summary>
    /// Gets or sets any child transactions (e.g. commission splits).
    /// </summary>
    [JsonPropertyName("child_transactions")]
    public JsonElement? ChildTransactions { get; set; }

    /// <summary>
    /// Gets or sets any metadata associated with the transaction.
    /// </summary>
    [JsonPropertyName("meta")]
    public JsonElement? Meta { get; set; }
}

/// <summary>
/// User or Merchant actor information in transaction records.
/// </summary>
public sealed class KhaltiTransactionActor
{
    [JsonPropertyName("idx")]
    public string? Idx { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("mobile")]
    public string? Mobile { get; set; }
}
