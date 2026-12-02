using System.Text.Json.Serialization;

namespace Khalti.PaymentSdk.Legacy.Models;

/// <summary>
/// Response payload returned by legacy Khalti verification endpoint (/api/v2/payment/verify/).
/// </summary>
public sealed class KhaltiLegacyVerifyResponse
{
    [JsonPropertyName("idx")]
    public string Idx { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public KhaltiLegacyNamedEntity? Type { get; set; }

    [JsonPropertyName("state")]
    public KhaltiLegacyState? State { get; set; }

    [JsonPropertyName("amount")]
    public long AmountInPaisa { get; set; }

    [JsonPropertyName("fee_amount")]
    public long FeeAmountInPaisa { get; set; }

    [JsonPropertyName("refunded")]
    public bool Refunded { get; set; }

    [JsonPropertyName("created_on")]
    public string? CreatedOn { get; set; }

    [JsonPropertyName("ebanker")]
    public string? Ebanker { get; set; }

    [JsonPropertyName("user")]
    public KhaltiLegacyActor? User { get; set; }

    [JsonPropertyName("merchant")]
    public KhaltiLegacyActor? Merchant { get; set; }

    /// <summary>
    /// Gets whether this legacy payment state is completed.
    /// </summary>
    [JsonIgnore]
    public bool IsCompleted => string.Equals(State?.Name, "Completed", StringComparison.OrdinalIgnoreCase);
}

public sealed class KhaltiLegacyNamedEntity
{
    [JsonPropertyName("idx")]
    public string Idx { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

public sealed class KhaltiLegacyState
{
    [JsonPropertyName("idx")]
    public string Idx { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("template")]
    public string? Template { get; set; }
}

public sealed class KhaltiLegacyActor
{
    [JsonPropertyName("idx")]
    public string Idx { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("mobile")]
    public string? Mobile { get; set; }
}
