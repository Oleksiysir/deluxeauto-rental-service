using DeluxeAuto.Models;

namespace DeluxeAuto.Services
{
    public class PricingService : IPricingService
    {
        public PriceQuote Calculate(Car car, DateTime startDate, DateTime endDate)
        {
            int days = Math.Max(RentalRules.GetDays(startDate, endDate), RentalRules.MinRentalDays);
            int discountPercent = RentalRules.GetDiscountPercent(days);

            decimal subtotal = car.PricePerDay * days;
            decimal discountAmount = Math.Round(subtotal * discountPercent / 100m, 2, MidpointRounding.AwayFromZero);

            return new PriceQuote(
                Days: days,
                PricePerDay: car.PricePerDay,
                Subtotal: subtotal,
                DiscountPercent: discountPercent,
                DiscountAmount: discountAmount,
                Total: subtotal - discountAmount,
                Deposit: car.Deposit);
        }

        public decimal CalculateLateFee(IEnumerable<RentalDetail> details, DateTime actualReturnDate)
        {
            decimal fee = 0;
            foreach (var detail in details)
            {
                int overdueDays = (actualReturnDate.Date - detail.EndDate.Date).Days;
                if (overdueDays > 0)
                {
                    fee += overdueDays * detail.PricePerDay * RentalRules.LateFeeMultiplier;
                }
            }
            return Math.Round(fee, 2, MidpointRounding.AwayFromZero);
        }
    }
}
