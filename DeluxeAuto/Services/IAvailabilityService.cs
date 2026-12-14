namespace DeluxeAuto.Services
{
    public record BusyPeriod(DateTime StartDate, DateTime EndDate);

    public interface IAvailabilityService
    {
        bool IsCarAvailable(int carId, DateTime startDate, DateTime endDate, int? excludeRentalId = null);

        bool IsCarAvailableForReview(int carId, DateTime startDate, DateTime endDate, int rentalId, DateTime placedAt);

        bool IsCarStillOut(int carId);

        IReadOnlyList<BusyPeriod> GetBusyPeriods(int carId, DateTime fromDate);
    }
}
