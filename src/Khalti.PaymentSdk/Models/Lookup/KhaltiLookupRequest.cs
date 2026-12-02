using System.Text.Json.Serialization;

namespace Khalti.PaymentSdk.Models.Lookup;

/// <summary>
/// Request model for querying payment transaction status via Khalti's Lookup API.
/// </summary>
public sealed class KhaltiLookupRequest
{
    /// <summary>
    /// Gets or sets the payment identifier (pidx) to lookup.
    /// </summary>
    [JsonPropertyName("pidx")]
    public string Pidx { get; set; } = string.Empty;

    public KhaltiLookupRequest() { }

    public KhaltiLookupRequest(string pidx)
    {
        Pidx = pidx;
    }
}
