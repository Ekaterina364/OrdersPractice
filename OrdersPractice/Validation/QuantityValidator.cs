namespace Orders.Validation;

public static class QuantityValidator
{
    public const int MinQuantity = 1;
    public const int MaxQuantity = 100;

    public static bool IsValidQty(int quantity) =>
        quantity is >= MinQuantity and <= MaxQuantity;
}
