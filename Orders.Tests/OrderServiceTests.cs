using Moq;
using Orders.Abstractions;
using Orders.Models;
using Orders.Services;
using Xunit;

namespace Orders.Tests;

public class OrderServiceTests
{
    private readonly Mock<IOrderRepository> _repo = new();
    private readonly Mock<IMessagePublisher> _pub = new();
    private readonly OrderService _sut;

    public OrderServiceTests() =>
        _sut = new(_repo.Object, _pub.Object, new DiscountCalculator());

    private static NewOrder Cmd() =>
        new(new List<OrderItem> { new("Книга", 300m, 2) });

    [Fact]
    public async Task CreateAsync_ValidOrder_SavesOrder()
    {
        await _sut.CreateAsync(Cmd());

        _repo.Verify(r => r.SaveAsync(It.IsAny<Order>()), Times.Once());
    }

    [Fact]
    public async Task CreateAsync_ValidOrder_PublishesEventWithSameId()
    {
        var id = await _sut.CreateAsync(Cmd());

        _pub.Verify(
            p => p.PublishAsync(It.Is<OrderCreated>(e => e.OrderId == id)),
            Times.Once());
    }

    [Fact]
    public async Task CreateAsync_SaveFails_DoesNotPublish()
    {
        _repo.Setup(r => r.SaveAsync(It.IsAny<Order>()))
             .ThrowsAsync(new TimeoutException());

        await Assert.ThrowsAsync<TimeoutException>(() => _sut.CreateAsync(Cmd()));

        _pub.Verify(p => p.PublishAsync(It.IsAny<OrderCreated>()), Times.Never());
    }

    [Fact]
    public async Task CreateAsync_NullCommand_Throws()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => _sut.CreateAsync(null!));
    }

    [Fact]
    public async Task CreateAsync_EmptyItems_ThrowsAndDoesNotSave()
    {
        var emptyCmd = new NewOrder(new List<OrderItem>());

        await Assert.ThrowsAsync<ArgumentException>(() => _sut.CreateAsync(emptyCmd));

        _repo.Verify(r => r.SaveAsync(It.IsAny<Order>()), Times.Never());
    }

    [Fact]
    public async Task CreateAsync_PublishFails_ExceptionPropagates()
    {
        _pub.Setup(p => p.PublishAsync(It.IsAny<OrderCreated>()))
            .ThrowsAsync(new InvalidOperationException("Broker down"));

        await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.CreateAsync(Cmd()));
    }

    [Fact]
    public async Task GetPayableAsync_TotalBelowThreshold_NoDiscount()
    {
        var order = new Order();
        order.Add("Товар", 500m, 1);
        _repo.Setup(r => r.FindAsync(order.Id)).ReturnsAsync(order);

        var payable = await _sut.GetPayableAsync(order.Id);

        Assert.Equal(500m, payable);
    }

    [Fact]
    public async Task GetPayableAsync_TotalAboveThreshold_AppliesDiscount()
    {
        var order = new Order();
        order.Add("Товар", 1500m, 1);
        _repo.Setup(r => r.FindAsync(order.Id)).ReturnsAsync(order);

        var payable = await _sut.GetPayableAsync(order.Id);

        Assert.Equal(1350m, payable);
    }

    [Fact]
    public async Task GetPayableAsync_OrderNotFound_Throws()
    {
        var unknownId = Guid.NewGuid();
        _repo.Setup(r => r.FindAsync(unknownId)).ReturnsAsync((Order?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _sut.GetPayableAsync(unknownId));
    }
}
