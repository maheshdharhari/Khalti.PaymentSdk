using System.Collections.Concurrent;
using Khalti.Sample.WebApi.Models;

namespace Khalti.Sample.WebApi.Services;

/// <summary>
/// Persistence abstraction for merchant orders.
/// </summary>
public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(string id);
    Task<Order?> GetByPidxAsync(string pidx);
    Task SaveAsync(Order order);
}

/// <summary>
/// Sample in-memory order repository for demonstrating SDK workflows.
/// NOTE: In production environments, this must be replaced with durable transactional storage
/// (e.g. PostgreSQL, SQL Server, Redis) with unique database constraints to prevent duplicate fulfillment.
/// </summary>
public sealed class InMemoryOrderRepository : IOrderRepository
{
    private readonly ConcurrentDictionary<string, Order> _orders = new();

    public Task<Order?> GetByIdAsync(string id)
    {
        _orders.TryGetValue(id, out var order);
        return Task.FromResult(order);
    }

    public Task<Order?> GetByPidxAsync(string pidx)
    {
        var order = _orders.Values.FirstOrDefault(o => string.Equals(o.KhaltiPidx, pidx, StringComparison.Ordinal));
        return Task.FromResult(order);
    }

    public Task SaveAsync(Order order)
    {
        _orders[order.Id] = order;
        return Task.CompletedTask;
    }
}
