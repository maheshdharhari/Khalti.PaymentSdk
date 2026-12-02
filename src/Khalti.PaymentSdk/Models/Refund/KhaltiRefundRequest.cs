using System.Text.Json.Serialization;
using Khalti.PaymentSdk.Exceptions;

namespace Khalti.PaymentSdk.Models.Refund;

/// <summary>
/// Request model for initiating full or partial refunds for wallet or banking transactions.
/// </summary>
public sealed class KhaltiRefundRequest
{
    /// <summary>
    /// Gets or sets the Khalti transaction identifier to refund (from <see cref="Lookup.KhaltiLookupResponse.TransactionId"/>).
    /// </summary>
    [JsonIgnore]
    public string TransactionId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the partial refund amount in Paisa.
    /// Leave null or omit for a full transaction refund.
    /// </summary>
    [JsonPropertyName("amount")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? AmountInPaisa { get; set; }

    /// <summary>
    /// Gets or sets the customer's mobile number.
    /// Required when refunding banking transactions.
    /// </summary>
    [JsonPropertyName("mobile")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Mobile { get; set; }

    /// <summary>
    /// Validates refund request parameters.
    /// </summary>
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(TransactionId))
        {
            throw new KhaltiValidationException("TransactionId is required to issue a refund.");
        }

        if (AmountInPaisa.HasValue && AmountInPaisa.Value <= 0)
        {
            throw new KhaltiValidationException("Partial refund AmountInPaisa must be strictly positive (greater than 0).");
        }
    }
}
