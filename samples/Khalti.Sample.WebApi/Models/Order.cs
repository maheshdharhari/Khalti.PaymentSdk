namespace Khalti.Sample.WebApi.Models;

/// <summary>
/// Status of an order within the merchant store.
/// </summary>
public enum OrderStatus
{
    Created,
    PaymentInitiated,
    Paid,
    PaymentFailed,
    PaymentCanceled,
    Refunded
}

/// <summary>
/// Sample merchant order model.
/// </summary>
public sealed class Order
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string OrderName { get; set; } = string.Empty;
    public long AmountInPaisa { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public OrderStatus Status { get; set; } = OrderStatus.Created;
    public string? KhaltiPidx { get; set; }
    public string? KhaltiTransactionId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PaidAt { get; set; }
}
