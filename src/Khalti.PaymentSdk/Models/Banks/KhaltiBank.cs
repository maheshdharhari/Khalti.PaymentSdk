using System.Text.Json.Serialization;

namespace Khalti.PaymentSdk.Models.Banks;

/// <summary>
/// Specifies the banking payment method type for querying supported partner banks.
/// </summary>
public enum KhaltiPaymentType
{
    /// <summary>
    /// Internet / Electronic banking payment flow.
    /// </summary>
    Ebanking,

    /// <summary>
    /// Mobile banking checkout flow.
    /// </summary>
    MobileCheckout
}

/// <summary>
/// Partner bank record supported by Khalti.
/// </summary>
public sealed class KhaltiBank
{
    [JsonPropertyName("idx")]
    public string Idx { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("short_name")]
    public string ShortName { get; set; } = string.Empty;

    [JsonPropertyName("logo")]
    public string? Logo { get; set; }

    [JsonPropertyName("swift_code")]
    public string? SwiftCode { get; set; }

    [JsonPropertyName("address")]
    public string? Address { get; set; }

    [JsonPropertyName("has_ebanking")]
    public bool HasEbanking { get; set; }

    [JsonPropertyName("has_mobile_checkout")]
    public bool HasMobileCheckout { get; set; }

    [JsonPropertyName("has_cardpayment")]
    public bool HasCardPayment { get; set; }

    [JsonPropertyName("has_direct_withdraw")]
    public bool HasDirectWithdraw { get; set; }
}

/// <summary>
/// Paginated partner bank response returned by /api/v5/bank/.
/// </summary>
public sealed class KhaltiBankListResponse
{
    [JsonPropertyName("total_pages")]
    public int TotalPages { get; set; }

    [JsonPropertyName("total_records")]
    public int TotalRecords { get; set; }

    [JsonPropertyName("next")]
    public string? Next { get; set; }

    [JsonPropertyName("previous")]
    public string? Previous { get; set; }

    [JsonPropertyName("record_range")]
    public int[]? RecordRange { get; set; }

    [JsonPropertyName("current_page")]
    public int CurrentPage { get; set; }

    [JsonPropertyName("records")]
    public List<KhaltiBank> Records { get; set; } = [];
}
