namespace Orders.Services;

public sealed class DiscountCalculator
{
    public const decimal Threshold = 1000m;
    public const decimal DiscountRate = 0.10m;

    public decimal Calculate(decimal total)
    {
        if (total < 0m)
            throw new ArgumentOutOfRangeException(nameof(total), "Сумма заказа не может быть отрицательной.");

        if (total >= Threshold)
            return total * DiscountRate;

        return 0m;
    }
}
