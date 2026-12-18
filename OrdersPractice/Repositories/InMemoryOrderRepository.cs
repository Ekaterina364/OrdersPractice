using System.Collections.Concurrent;
using Orders.Abstractions;
using Orders.Models;

namespace Orders.Repositories;

public sealed class InMemoryOrderRepository : IOrderRepository
{
    private readonly ConcurrentDictionary<Guid, Order> _storage = new();

    public Task SaveAsync(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);

        _storage[order.Id] = order;
        return Task.CompletedTask;
    }

    public Task<Order?> FindAsync(Guid id)
    {
        _storage.TryGetValue(id, out var order);
        return Task.FromResult(order);
    }
}
