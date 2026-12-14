using DeluxeAuto.Models;

namespace DeluxeAuto.Services
{
    public class RentalProcessor : IRentalProcessor
    {
        private readonly IRentalRepository _rentalRepository;
        private readonly IAvailabilityService _availabilityService;
        private readonly IDateTimeProvider _dateTimeProvider;

        public RentalProcessor(IRentalRepository rentalRepository, IAvailabilityService availabilityService,
            IDateTimeProvider dateTimeProvider)
        {
            _rentalRepository = rentalRepository;
            _availabilityService = availabilityService;
            _dateTimeProvider = dateTimeProvider;
        }

        public int AdvancePending()
        {
            var now = _dateTimeProvider.Now;
            int changed = 0;

            foreach (var rental in _rentalRepository.GetRentalsByStatus(RentalStatus.New))
            {
                if (now - rental.CreatedAt < RentalRules.QueueDelay) continue;

                rental.Status = RentalStatus.Processing;

                if (_rentalRepository.UpdateRental(rental)) changed++;
            }

            foreach (var rental in _rentalRepository.GetRentalsByStatus(RentalStatus.Processing))
            {
                if (now - rental.CreatedAt < RentalRules.ProcessingDelay) continue;

                string? reason = FindRejectionReason(rental);
                rental.Status = reason is null ? RentalStatus.Confirmed : RentalStatus.Rejected;
                rental.RejectionReason = reason;
                if (_rentalRepository.UpdateRental(rental)) changed++;
            }

            var today = _dateTimeProvider.Today;
            foreach (var rental in _rentalRepository.GetRentalsByStatus(RentalStatus.Confirmed))
            {
                if (rental.EarliestEndDate is not { } lastPickupDay || today < lastPickupDay) continue;

                rental.Status = RentalStatus.Cancelled;
                bool heldByOthers = rental.RentalDetails!.Any(d => _availabilityService.IsCarStillOut(d.CarId));
                rental.RejectionReason = heldByOthers
                    ? "The previous customer did not return the car in time, so it could not be picked up."
                    : "The car was not picked up during the rental period.";
                if (_rentalRepository.UpdateRental(rental)) changed++;
            }

            return changed;
        }

        private string? FindRejectionReason(Rental rental)
        {
            if (RentalRules.BlacklistedLicenses.Contains(rental.DriverLicenseNumber.Trim()))
                return "The driver license is on our stop list and cannot be accepted.";

            foreach (var detail in rental.RentalDetails ?? new List<RentalDetail>())
            {
                if (!_availabilityService.IsCarAvailableForReview(detail.CarId, detail.StartDate, detail.EndDate,
                        rental.RentalId, rental.CreatedAt))
                    return $"{detail.Car.DisplayName} is no longer available for the selected dates.";
            }

            return null;
        }
    }
}
