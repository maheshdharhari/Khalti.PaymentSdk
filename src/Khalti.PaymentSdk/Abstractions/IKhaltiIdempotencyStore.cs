namespace Khalti.PaymentSdk.Abstractions;

/// <summary>
/// Abstraction for tracking processed transactions to guarantee idempotency and prevent duplicate order fulfillment.
/// </summary>
public interface IKhaltiIdempotencyStore
{
    /// <summary>
    /// Checks whether the specified transaction or process identifier (pidx / transaction_id) has already been processed.
    /// </summary>
    /// <param name="transactionIdentifier">Unique payment or order identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if already fulfilled; otherwise false.</returns>
    Task<bool> HasBeenProcessedAsync(string transactionIdentifier, CancellationToken cancellationToken = default);

    /// <summary>
    /// Records a transaction identifier and its corresponding Khalti provider reference as successfully processed.
    /// </summary>
    /// <param name="transactionIdentifier">Merchant order ID or payment pidx.</param>
    /// <param name="providerReference">Authoritative Khalti transaction identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task MarkAsProcessedAsync(string transactionIdentifier, string providerReference, CancellationToken cancellationToken = default);
}

