using System.Collections.Concurrent;
using Khalti.PaymentSdk.Abstractions;

namespace Khalti.PaymentSdk.Common;

/// <summary>
/// Thread-safe in-memory store for validating transaction idempotency (suitable for single-instance apps or testing).
/// Distributed deployments should supply an implementation backed by Redis or a relational database with unique constraints.
/// </summary>
public sealed class InMemoryKhaltiIdempotencyStore : IKhaltiIdempotencyStore
{
    private readonly ConcurrentDictionary<string, string> _processedTransactions = new(StringComparer.OrdinalIgnoreCase);

    /// <inheritdoc />
    public Task<bool> HasBeenProcessedAsync(string transactionIdentifier, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(transactionIdentifier))
        {
            return Task.FromResult(false);
        }

        var exists = _processedTransactions.ContainsKey(transactionIdentifier);
        return Task.FromResult(exists);
    }

    /// <inheritdoc />
    public Task MarkAsProcessedAsync(string transactionIdentifier, string providerReference, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(transactionIdentifier))
        {
            throw new ArgumentException("Transaction identifier cannot be empty.", nameof(transactionIdentifier));
        }

        _processedTransactions[transactionIdentifier] = providerReference ?? string.Empty;
        return Task.CompletedTask;
    }
}

