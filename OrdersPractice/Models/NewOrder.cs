namespace Orders.Models;

public sealed record NewOrder(IReadOnlyList<OrderItem> Items);
