using DeluxeAuto.Models;

namespace DeluxeAuto.Services
{
    public class AvailabilityService : IAvailabilityService
    {
        private static readonly RentalStatus[] BlockingStatuses =
            { RentalStatus.New, RentalStatus.Processing, RentalStatus.Confirmed, RentalStatus.Active };

        private readonly DeluxeAutoDbContext _carRentalDbContext;
        private readonly IDateTimeProvider _clock;

        public AvailabilityService(DeluxeAutoDbContext carRentalDbContext, IDateTimeProvider clock)
        {
            _carRentalDbContext = carRentalDbContext;
            _clock = clock;
        }

        public bool IsCarAvailable(int carId, DateTime startDate, DateTime endDate, int? excludeRentalId = null)
        {
            return !Overlapping(carId, startDate, endDate, excludeRentalId)
                .Any(d => BlockingStatuses.Contains(d.Rental.Status));
        }

        public bool IsCarAvailableForReview(int carId, DateTime startDate, DateTime endDate, int rentalId, DateTime placedAt)
        {
            return !Overlapping(carId, startDate, endDate, rentalId)
                .Any(d =>
                    d.Rental.Status == RentalStatus.Confirmed ||
                    d.Rental.Status == RentalStatus.Active ||
                    ((d.Rental.Status == RentalStatus.New || d.Rental.Status == RentalStatus.Processing) &&
                     (d.Rental.CreatedAt < placedAt || (d.Rental.CreatedAt == placedAt && d.RentalId < rentalId))));
        }

        public bool IsCarStillOut(int carId) =>
            _carRentalDbContext.RentalDetails.Any(d => d.CarId == carId && d.Rental.Status == RentalStatus.Active);

        public IReadOnlyList<BusyPeriod> GetBusyPeriods(int carId, DateTime fromDate)
        {
            fromDate = fromDate.Date;
            var tomorrow = _clock.Today.AddDays(1);

            return _carRentalDbContext.RentalDetails
                .Where(d => d.CarId == carId &&
                            BlockingStatuses.Contains(d.Rental.Status) &&
                            (d.EndDate > fromDate || d.Rental.Status == RentalStatus.Active))
                .OrderBy(d => d.StartDate)
                .Select(d => new { d.StartDate, d.EndDate, d.Rental.Status })
                .AsEnumerable()
                .Select(d => new BusyPeriod(d.StartDate, EffectiveEndDate(d.EndDate, d.Status, tomorrow)))
                .Where(p => p.EndDate > fromDate)
                .ToList();
        }

        private IQueryable<RentalDetail> Overlapping(int carId, DateTime startDate, DateTime endDate, int? excludeRentalId)
        {
            startDate = startDate.Date;
            endDate = endDate.Date;
            var tomorrow = _clock.Today.AddDays(1);

            return _carRentalDbContext.RentalDetails.Where(d =>
                d.CarId == carId &&
                (excludeRentalId == null || d.RentalId != excludeRentalId) &&
                d.StartDate < endDate &&
                (startDate < d.EndDate || (d.Rental.Status == RentalStatus.Active && startDate < tomorrow)));
        }

        private static DateTime EffectiveEndDate(DateTime endDate, RentalStatus status, DateTime tomorrow) =>
            status == RentalStatus.Active && endDate < tomorrow ? tomorrow : endDate;
    }
}
