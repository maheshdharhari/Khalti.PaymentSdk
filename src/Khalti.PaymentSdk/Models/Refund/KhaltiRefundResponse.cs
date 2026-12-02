using System.Text.Json.Serialization;

namespace Khalti.PaymentSdk.Models.Refund;

/// <summary>
/// Response payload returned by Khalti upon issuing a transaction refund.
/// </summary>
public sealed class KhaltiRefundResponse
{
    /// <summary>
    /// Gets or sets the response detail message returned by Khalti.
    /// (e.g. "Transaction refund successful.")
    /// </summary>
    [JsonPropertyName("detail")]
    public string Detail { get; set; } = string.Empty;

    /// <summary>
    /// Gets whether the refund request succeeded.
    /// </summary>
    [JsonIgnore]
    public bool IsSuccess => !string.IsNullOrWhiteSpace(Detail) && Detail.Contains("successful", StringComparison.OrdinalIgnoreCase);
}
