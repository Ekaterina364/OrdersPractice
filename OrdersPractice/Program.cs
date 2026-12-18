using Orders.Abstractions;
using Orders.Handlers;
using Orders.Models;
using Orders.Repositories;
using Orders.Services;

var repository = new InMemoryOrderRepository();
var publisher = new ConsoleMessagePublisher();
var notifier = new ConsoleNotificationSender();
var discountCalculator = new DiscountCalculator();

var orderService = new OrderService(repository, publisher, discountCalculator);
var handler = new OrderCreatedHandler(notifier);

var command = new NewOrder(
[
    new OrderItem("Книга", 300m, 2),
    new OrderItem("Ручка", 50m, 1)
]);

var orderId = await orderService.CreateAsync(command);
await handler.HandleAsync(new OrderCreated(orderId));

var payable = await orderService.GetPayableAsync(orderId);
Console.WriteLine($"Заказ {orderId}, к оплате: {payable}");

sealed class ConsoleMessagePublisher : IMessagePublisher
{
    public Task PublishAsync(OrderCreated message)
    {
        Console.WriteLine($"[Broker] Опубликовано событие OrderCreated: {message.OrderId}");
        return Task.CompletedTask;
    }
}

sealed class ConsoleNotificationSender : INotificationSender
{
    public Task SendAsync(string recipient, string message)
    {
        Console.WriteLine($"[Notify -> {recipient}] {message}");
        return Task.CompletedTask;
    }
}
