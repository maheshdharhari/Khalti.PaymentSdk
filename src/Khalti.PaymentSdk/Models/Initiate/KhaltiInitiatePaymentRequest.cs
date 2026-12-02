using System.Text.Json.Serialization;
using Khalti.PaymentSdk.Exceptions;

namespace Khalti.PaymentSdk.Models.Initiate;

/// <summary>
/// Request model for initiating a payment session via Khalti Payment Gateway v2 (KPG-2).
/// </summary>
public sealed class KhaltiInitiatePaymentRequest
{
    /// <summary>
    /// Gets or sets the merchant redirect URL where customer is sent upon completing/canceling payment.
    /// </summary>
    [JsonPropertyName("return_url")]
    public string ReturnUrl { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the merchant's home website URL.
    /// </summary>
    [JsonPropertyName("website_url")]
    public string WebsiteUrl { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the total payment amount in Paisa (Rs 1 = 100 Paisa).
    /// </summary>
    [JsonPropertyName("amount")]
    public long AmountInPaisa { get; set; }

    /// <summary>
    /// Gets or sets the merchant's unique order identifier (e.g. "ORDER-10023").
    /// </summary>
    [JsonPropertyName("purchase_order_id")]
    public string PurchaseOrderId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the order or product display name (e.g. "Monthly Subscription").
    /// </summary>
    [JsonPropertyName("purchase_order_name")]
    public string PurchaseOrderName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets customer information (name, email, phone).
    /// </summary>
    [JsonPropertyName("customer_info")]
    public KhaltiCustomerInfo? CustomerInfo { get; set; }

    /// <summary>
    /// Gets or sets an optional amount breakdown. The sum of all items must equal <see cref="AmountInPaisa"/>.
    /// </summary>
    [JsonPropertyName("amount_breakdown")]
    public IList<KhaltiAmountBreakdown>? AmountBreakdown { get; set; }

    /// <summary>
    /// Gets or sets optional line items/products associated with the transaction.
    /// </summary>
    [JsonPropertyName("product_details")]
    public IList<KhaltiProductDetail>? ProductDetails { get; set; }

    /// <summary>
    /// Validates the request fields according to official Khalti requirements.
    /// </summary>
    /// <exception cref="KhaltiValidationException">Thrown when validation fails.</exception>
    public void Validate()
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(ReturnUrl))
        {
            errors.Add("ReturnUrl is required.");
        }
        else if (!Uri.TryCreate(ReturnUrl, UriKind.Absolute, out _))
        {
            errors.Add("ReturnUrl must be a valid absolute URL.");
        }

        if (string.IsNullOrWhiteSpace(WebsiteUrl))
        {
            errors.Add("WebsiteUrl is required.");
        }
        else if (!Uri.TryCreate(WebsiteUrl, UriKind.Absolute, out _))
        {
            errors.Add("WebsiteUrl must be a valid absolute URL.");
        }

        if (AmountInPaisa <= 0)
        {
            errors.Add("AmountInPaisa must be strictly positive (greater than 0).");
        }

        if (string.IsNullOrWhiteSpace(PurchaseOrderId))
        {
            errors.Add("PurchaseOrderId is required.");
        }

        if (string.IsNullOrWhiteSpace(PurchaseOrderName))
        {
            errors.Add("PurchaseOrderName is required.");
        }

        if (AmountBreakdown != null && AmountBreakdown.Count > 0)
        {
            var sum = AmountBreakdown.Sum(b => b.AmountInPaisa);
            if (sum != AmountInPaisa)
            {
                errors.Add($"The sum of AmountBreakdown ({sum} Paisa) does not match total AmountInPaisa ({AmountInPaisa} Paisa).");
            }
        }

        if (errors.Count > 0)
        {
            throw new KhaltiValidationException("Khalti payment initiation request validation failed.", errors);
        }
    }
}
