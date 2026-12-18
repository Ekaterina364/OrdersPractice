using Orders.Validation;

namespace Orders.Models;

public sealed class OrderItem
{
    public OrderItem(string name, decimal price, int quantity)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Название позиции не может быть пустым.", nameof(name));

        if (price <= 0m)
            throw new ArgumentOutOfRangeException(nameof(price), "Цена должна быть больше нуля.");

        if (!QuantityValidator.IsValidQty(quantity))
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                $"Количество должно быть в диапазоне от {QuantityValidator.MinQuantity} до {QuantityValidator.MaxQuantity}.");

        Name = name;
        Price = price;
        Quantity = quantity;
    }

    public string Name { get; }
    public decimal Price { get; }
    public int Quantity { get; }
    public decimal Subtotal => Price * Quantity;
}
