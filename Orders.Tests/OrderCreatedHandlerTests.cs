using Moq;
using Orders.Abstractions;
using Orders.Handlers;
using Orders.Models;
using Xunit;

namespace Orders.Tests;

public class OrderCreatedHandlerTests
{
    private readonly Mock<INotificationSender> _sender = new();
    private readonly OrderCreatedHandler _sut;

    public OrderCreatedHandlerTests() => _sut = new(_sender.Object);

    [Fact]
    public async Task HandleAsync_ValidMessage_SendsNotification()
    {
        var orderId = Guid.NewGuid();
        var msg = new OrderCreated(orderId);

        await _sut.HandleAsync(msg);

        _sender.Verify(
            s => s.SendAsync(
                It.IsAny<string>(),
                It.Is<string>(text => text.Contains(orderId.ToString()))),
            Times.Once());
    }

    [Fact]
    public async Task HandleAsync_EmptyOrderId_Throws()
    {
        var msg = new OrderCreated(Guid.Empty);

        var ex = await Assert.ThrowsAsync<ArgumentException>(() => _sut.HandleAsync(msg));

        Assert.Contains("OrderId", ex.Message);
        _sender.Verify(
            s => s.SendAsync(It.IsAny<string>(), It.IsAny<string>()),
            Times.Never());
    }

    [Fact]
    public async Task HandleAsync_NullMessage_Throws()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => _sut.HandleAsync(null!));
    }
}
