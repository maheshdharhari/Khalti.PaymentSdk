using System.Text.Json.Serialization;

namespace Khalti.PaymentSdk.Models.Transactions;

/// <summary>
/// Paginated list of merchant transactions returned by Khalti.
/// </summary>
public sealed class KhaltiTransactionListResponse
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
    public List<KhaltiMerchantTransaction> Records { get; set; } = [];
}

/// <summary>
/// Query filters for retrieving merchant transactions.
/// </summary>
public sealed class KhaltiTransactionQuery
{
    /// <summary>
    /// Gets or sets the 1-based page number (defaults to 1).
    /// </summary>
    public int Page { get; set; } = 1;

    /// <summary>
    /// Gets or sets the page size (defaults to 20).
    /// </summary>
    public int PageSize { get; set; } = 20;

    /// <summary>
    /// Formats this query as a query string (e.g., "?page=1&amp;page_size=20").
    /// </summary>
    public string ToQueryString()
    {
        return $"?page={Math.Max(1, Page)}&page_size={Math.Max(1, PageSize)}";
    }
}
