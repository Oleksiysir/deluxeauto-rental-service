using DeluxeAuto.Models;
using DeluxeAuto.Services;

namespace DeluxeAuto.ViewModels
{
    public record BookingCartLine(BookingCartItem Item, PriceQuote Quote);

    public class BookingCartViewModel
    {
        public IReadOnlyList<BookingCartLine> Lines { get; }
        public decimal Total { get; }
        public decimal DepositTotal { get; }
        public int ItemCount => Lines.Count;

        public BookingCartViewModel(IReadOnlyList<BookingCartLine> lines)
        {
            Lines = lines;
            Total = lines.Sum(l => l.Quote.Total);
            DepositTotal = lines.Sum(l => l.Quote.Deposit);
        }

        public static BookingCartViewModel Create(IEnumerable<BookingCartItem> items, IPricingService pricingService)
        {
            var lines = items
                .Select(i => new BookingCartLine(i, pricingService.Calculate(i.Car, i.StartDate, i.EndDate)))
                .ToList();
            return new BookingCartViewModel(lines);
        }
    }
}
