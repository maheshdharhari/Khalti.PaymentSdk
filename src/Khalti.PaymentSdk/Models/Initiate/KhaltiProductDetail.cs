using System.Text.Json.Serialization;

namespace Khalti.PaymentSdk.Models.Initiate;

/// <summary>
/// Information regarding a specific product or item included in the payment order.
/// </summary>
public sealed class KhaltiProductDetail
{
    /// <summary>
    /// Gets or sets the merchant's unique SKU or product identifier.
    /// </summary>
    [JsonPropertyName("identity")]
    public string Identity { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the human-readable product name.
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the total price for this line item in Paisa (quantity * unit_price).
    /// </summary>
    [JsonPropertyName("total_price")]
    public long TotalPriceInPaisa { get; set; }

    /// <summary>
    /// Gets or sets the quantity ordered.
    /// </summary>
    [JsonPropertyName("quantity")]
    public int Quantity { get; set; } = 1;

    /// <summary>
    /// Gets or sets the unit price per item in Paisa.
    /// </summary>
    [JsonPropertyName("unit_price")]
    public long UnitPriceInPaisa { get; set; }
}
