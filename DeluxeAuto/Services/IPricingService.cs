using DeluxeAuto.Models;

namespace DeluxeAuto.Services
{
    public interface IPricingService
    {
        PriceQuote Calculate(Car car, DateTime startDate, DateTime endDate);
        decimal CalculateLateFee(IEnumerable<RentalDetail> details, DateTime actualReturnDate);
    }
}
