using System.Text.Json.Serialization;

namespace Khalti.PaymentSdk.Models.Initiate;

/// <summary>
/// Granular breakdown of the total payment amount (e.g. VAT, delivery fee, discounts).
/// The sum of all breakdown amounts must equal the total amount.
/// </summary>
public sealed class KhaltiAmountBreakdown
{
    /// <summary>
    /// Gets or sets the label for this breakdown item (e.g., "Mark Price", "VAT", "Delivery Charge").
    /// </summary>
    [JsonPropertyName("label")]
    public string Label { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the item amount in Paisa.
    /// </summary>
    [JsonPropertyName("amount")]
    public long AmountInPaisa { get; set; }
}
