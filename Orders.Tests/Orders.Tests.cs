using Orders.Models;

namespace Orders.Tests;

public class OrderTests
{
    [Fact]
    public void Total_TwoItems_ReturnsSum()
    {
        // Arrange
        var order = new Order();
        order.Add("Книга", 300m, 2);
        order.Add("Ручка", 50m, 1);

        // Act
        var total = order.Total();

        // Assert
        Assert.Equal(650m, total);
    }
    [Fact]
    public void Total_EmptyOrder_ReturnsZero()
    {
        var order = new Order();

        var total = order.Total();

        Assert.Equal(0m, total);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Add_InvalidName_Throws(string? invalidName)
    {
        var order = new Order();

        Assert.Throws<ArgumentException>(() => order.Add(invalidName!, 100m, 1));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Add_NonPositivePrice_Throws(decimal invalidPrice)
    {
        var order = new Order();

        Assert.Throws<ArgumentOutOfRangeException>(() => order.Add("Книга", invalidPrice, 1));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(101)]
    public void Add_InvalidQuantity_Throws(int invalidQty)
    {
        var order = new Order();

        Assert.Throws<ArgumentOutOfRangeException>(() => order.Add("Книга", 100m, invalidQty));
    }

    [Fact]
    public void Add_ValidItem_AddsToItems()
    {
        var order = new Order();

        order.Add("Тетрадь", 120m, 3);

        var item = Assert.Single(order.Items);
        Assert.Equal("Тетрадь", item.Name);
        Assert.Equal(120m, item.Price);
        Assert.Equal(3, item.Quantity);
    }

    [Fact]
    public void Constructor_WithItems_SameTotalAsAdd()
    {
        var items = new List<OrderItem>
        {
            new("Книга", 300m, 2),
            new("Ручка", 50m, 1)
        };

        var order = new Order(items);

        Assert.Equal(650m, order.Total());
    }
}