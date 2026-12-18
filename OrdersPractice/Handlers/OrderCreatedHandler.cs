using Orders.Abstractions;
using Orders.Models;

namespace Orders.Handlers;

public sealed class OrderCreatedHandler
{
    private readonly INotificationSender _notificationSender;

    public OrderCreatedHandler(INotificationSender notificationSender)
    {
        _notificationSender = notificationSender ?? throw new ArgumentNullException(nameof(notificationSender));
    }

    public async Task HandleAsync(OrderCreated message)
    {
        ArgumentNullException.ThrowIfNull(message);

        if (message.OrderId == Guid.Empty)
            throw new ArgumentException("OrderId не может быть пустым.", nameof(message));

        await _notificationSender.SendAsync(
            recipient: "orders-ops",
            message: $"Создан заказ {message.OrderId}");
    }
}
