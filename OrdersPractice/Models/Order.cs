namespace Orders.Models;

public sealed class Order
{
    private readonly List<OrderItem> _items = [];

    public Order()
    {
        Id = Guid.NewGuid();
    }

    public Order(IEnumerable<OrderItem> items) : this()
    {
        ArgumentNullException.ThrowIfNull(items);

        foreach (var item in items)
        {
            ArgumentNullException.ThrowIfNull(item);
            Add(item.Name, item.Price, item.Quantity);
        }
    }

    public Guid Id { get; }
    public IReadOnlyList<OrderItem> Items => _items.AsReadOnly();

    public void Add(string name, decimal price, int quantity)
    {
        var item = new OrderItem(name, price, quantity);
        _items.Add(item);
    }

    public decimal Total() => _items.Sum(i => i.Subtotal);
}
