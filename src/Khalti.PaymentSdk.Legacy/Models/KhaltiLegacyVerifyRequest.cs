using System.Text.Json.Serialization;
using Khalti.PaymentSdk.Exceptions;

namespace Khalti.PaymentSdk.Legacy.Models;

/// <summary>
/// Request payload for legacy Khalti v2 token-based payment verification (/api/v2/payment/verify/).
/// </summary>
public sealed class KhaltiLegacyVerifyRequest
{
    /// <summary>
    /// Gets or sets the payment token returned by the legacy Khalti client widget.
    /// </summary>
    [JsonPropertyName("token")]
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the expected payment amount in Paisa.
    /// </summary>
    [JsonPropertyName("amount")]
    public long AmountInPaisa { get; set; }

    /// <summary>
    /// Validates request parameters.
    /// </summary>
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Token))
        {
            throw new KhaltiValidationException("Token is required for legacy payment verification.");
        }

        if (AmountInPaisa <= 0)
        {
            throw new KhaltiValidationException("AmountInPaisa must be strictly positive (greater than 0).");
        }
    }
}
