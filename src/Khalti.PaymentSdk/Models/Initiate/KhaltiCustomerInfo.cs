using System.Text.Json.Serialization;

namespace Khalti.PaymentSdk.Models.Initiate;

/// <summary>
/// Customer information provided during Khalti payment initiation.
/// </summary>
public sealed class KhaltiCustomerInfo
{
    /// <summary>
    /// Gets or sets the customer's full name.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// Gets or sets the customer's email address.
    /// </summary>
    [JsonPropertyName("email")]
    public string? Email { get; set; }

    /// <summary>
    /// Gets or sets the customer's 10-digit mobile phone number.
    /// </summary>
    [JsonPropertyName("phone")]
    public string? Phone { get; set; }
}
