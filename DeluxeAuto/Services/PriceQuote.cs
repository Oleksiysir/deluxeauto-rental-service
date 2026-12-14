namespace DeluxeAuto.Services
{
    public record PriceQuote(
        int Days,
        decimal PricePerDay,
        decimal Subtotal,
        int DiscountPercent,
        decimal DiscountAmount,
        decimal Total,
        decimal Deposit);
}
