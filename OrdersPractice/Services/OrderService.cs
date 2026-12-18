using Orders.Abstractions;
using Orders.Models;

namespace Orders.Services;

public sealed class OrderService
{
    private readonly IOrderRepository _repository;
    private readonly IMessagePublisher _publisher;
    private readonly DiscountCalculator _discountCalculator;

    public OrderService(
        IOrderRepository repository,
        IMessagePublisher publisher,
        DiscountCalculator discountCalculator)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _publisher = publisher ?? throw new ArgumentNullException(nameof(publisher));
        _discountCalculator = discountCalculator ?? throw new ArgumentNullException(nameof(discountCalculator));
    }

    public async Task<Guid> CreateAsync(NewOrder command)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (command.Items is null || command.Items.Count == 0)
            throw new ArgumentException("Заказ должен содержать хотя бы одну позицию.", nameof(command));

        var order = new Order(command.Items);

        await _repository.SaveAsync(order);
        await _publisher.PublishAsync(new OrderCreated(order.Id));

        return order.Id;
    }

    public async Task<decimal> GetPayableAsync(Guid orderId)
    {
        if (orderId == Guid.Empty)
            throw new ArgumentException("OrderId не может быть пустым.", nameof(orderId));

        var order = await _repository.FindAsync(orderId)
            ?? throw new KeyNotFoundException($"Заказ {orderId} не найден.");

        var total = order.Total();
        var discount = _discountCalculator.Calculate(total);
        return total - discount;
    }
}
