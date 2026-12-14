using DeluxeAuto.Models;

namespace DeluxeAuto.Services
{
    public class RentalService : IRentalService
    {
        private readonly IRentalRepository _rentalRepository;
        private readonly IPricingService _pricingService;
        private readonly IAvailabilityService _availabilityService;
        private readonly IDateTimeProvider _dateTimeProvider;

        public RentalService(
            IRentalRepository rentalRepository,
            IPricingService pricingService,
            IAvailabilityService availabilityService,
            IDateTimeProvider dateTimeProvider)
        {
            _rentalRepository = rentalRepository;
            _pricingService = pricingService;
            _availabilityService = availabilityService;
            _dateTimeProvider = dateTimeProvider;
        }

        private DateTime Today => _dateTimeProvider.Today;

        public OperationResult ValidateDates(DateTime startDate, DateTime endDate)
        {
            var result = new OperationResult();
            startDate = startDate.Date;
            endDate = endDate.Date;

            if (startDate < Today)
                result.Errors.Add("The pickup date cannot be in the past.");

            if (startDate > Today.AddDays(RentalRules.MaxDaysInAdvance))
                result.Errors.Add($"Bookings can be made at most {RentalRules.MaxDaysInAdvance} days ahead.");

            int days = RentalRules.GetDays(startDate, endDate);
            if (days < RentalRules.MinRentalDays)
                result.Errors.Add("The return date must be after the pickup date.");
            else if (days > RentalRules.MaxRentalDays)
                result.Errors.Add($"The maximum rental period is {RentalRules.MaxRentalDays} days.");

            return result;
        }

        public OperationResult ValidateBooking(Car car, DateTime startDate, DateTime endDate)
        {
            var result = ValidateDates(startDate, endDate);
            if (!result.Succeeded) return result;

            if (!car.IsAvailable)
                return OperationResult.Fail($"{car.DisplayName} is temporarily unavailable for rent.");

            if (!_availabilityService.IsCarAvailable(car.CarId, startDate, endDate))
                result.Errors.Add($"{car.DisplayName} is already booked for part of the selected dates.");

            return result;
        }

        public OperationResult ValidateDriver(Rental rental, IEnumerable<BookingCartItem> items)
        {
            var result = new OperationResult();

            if (rental.BirthDate is null || rental.LicenseIssueDate is null)
                return OperationResult.Fail("Please enter your date of birth and license issue date.");

            DateTime birthDate = rental.BirthDate.Value.Date;
            DateTime licenseDate = rental.LicenseIssueDate.Value.Date;

            if (birthDate >= Today)
                result.Errors.Add("The date of birth is not valid.");

            if (licenseDate > Today)
                result.Errors.Add("The license issue date cannot be in the future.");

            if (licenseDate < birthDate.AddYears(16))
                result.Errors.Add("A license cannot be issued before the age of 16.");

            if (!result.Succeeded) return result;

            foreach (var item in items)
            {
                int age = RentalRules.FullYearsBetween(birthDate, item.StartDate);
                int experience = RentalRules.FullYearsBetween(licenseDate, item.StartDate);
                int minAge = Math.Max(item.Car.MinDriverAge, RentalRules.MinDriverAgeAbsolute);

                if (age < minAge || experience < item.Car.MinExperienceYears)
                {
                    result.Errors.Add(
                        $"{item.Car.DisplayName}: driver must be at least {minAge} years old with at least {item.Car.MinExperienceYears} years of experience " +
                        $"(on {item.StartDate.ToDisplayDate()} you will have: age {age}, experience {Math.Max(experience, 0)}).");
                }
            }

            return result;
        }

        public PlacementResult PlaceRental(Rental form, IReadOnlyCollection<BookingCartItem> items, string? userId)
        {
            var result = new PlacementResult();

            if (items.Count == 0)
                result.Errors.Add("Your cart is empty. Choose a car and dates first.");
            else if (items.Count > RentalRules.MaxCarsPerRental)
                result.Errors.Add($"A single rental can include at most {RentalRules.MaxCarsPerRental} cars.");

            if (!result.Succeeded) return result;

            result.Merge(ValidateDriver(form, items));

            foreach (var item in items)
            {
                result.Merge(ValidateBooking(item.Car, item.StartDate, item.EndDate));
            }

            if (!result.Succeeded) return result;

            var createdAt = _dateTimeProvider.Now;

            var rentals = items
                .GroupBy(i => (Start: i.StartDate.Date, End: i.EndDate.Date))
                .OrderBy(g => g.Key.Start).ThenBy(g => g.Key.End)
                .Select(period => BuildRental(form, period, userId, createdAt))
                .ToList();

            if (rentals.Count == 1)
                _rentalRepository.CreateRental(rentals[0]);
            else
                _rentalRepository.CreateRentals(rentals);

            result.Rentals = rentals;
            return result;
        }

        private Rental BuildRental(Rental form, IEnumerable<BookingCartItem> items, string? userId, DateTime createdAt)
        {
            var rental = form.CopyDriverDetails();
            rental.UserId = userId;
            rental.CreatedAt = createdAt;
            rental.Status = RentalStatus.New;
            rental.RentalDetails = new List<RentalDetail>();

            foreach (var item in items)
            {
                var quote = _pricingService.Calculate(item.Car, item.StartDate, item.EndDate);
                rental.RentalDetails.Add(new RentalDetail
                {
                    CarId = item.CarId,
                    StartDate = item.StartDate.Date,
                    EndDate = item.EndDate.Date,
                    Days = quote.Days,
                    PricePerDay = quote.PricePerDay,
                    DiscountPercent = quote.DiscountPercent,
                    Total = quote.Total,
                    Deposit = quote.Deposit
                });
            }

            rental.RentalTotal = rental.RentalDetails.Sum(d => d.Total);
            rental.DepositTotal = rental.RentalDetails.Sum(d => d.Deposit);
            return rental;
        }

        public bool CanUserCancel(Rental rental) =>
            (rental.Status is RentalStatus.New or RentalStatus.Processing or RentalStatus.Confirmed) &&
            rental.EarliestStartDate > Today;

        public bool CanPickUp(Rental rental) =>
            rental.Status == RentalStatus.Confirmed &&
            rental.EarliestStartDate <= Today &&
            Today < rental.EarliestEndDate;

        public bool CanReturn(Rental rental) => rental.Status == RentalStatus.Active;

        public OverdueInfo? GetOverdue(Rental rental)
        {
            if (rental.Status != RentalStatus.Active || rental.EarliestEndDate is not { } endDate || endDate >= Today)
                return null;

            return new OverdueInfo((Today - endDate).Days, _pricingService.CalculateLateFee(rental.RentalDetails!, Today));
        }

        public OperationResult CancelByUser(int rentalId, string userId)
        {
            var rental = FindUserRental(rentalId, userId);
            if (rental is null)
                return OperationResult.Fail("Rental not found.");

            if (!CanUserCancel(rental))
                return OperationResult.Fail("This rental can no longer be cancelled online. Please contact us by phone.");

            rental.Status = RentalStatus.Cancelled;
            return Save(rental);
        }

        public OperationResult PickUp(int rentalId, string userId)
        {
            var rental = FindUserRental(rentalId, userId);
            if (rental is null)
                return OperationResult.Fail("Rental not found.");

            if (!CanPickUp(rental))
            {
                if (rental.Status != RentalStatus.Confirmed)
                    return OperationResult.Fail("Only a confirmed rental can be picked up.");

                return OperationResult.Fail(rental.EarliestStartDate > Today
                    ? $"The car can be picked up no earlier than {rental.EarliestStartDate!.Value.ToDisplayDate()}."
                    : "The pickup period of this rental is over. Please contact us by phone.");
            }

            var stillOut = rental.RentalDetails!.Where(d => _availabilityService.IsCarStillOut(d.CarId)).ToList();
            if (stillOut.Count > 0)
                return OperationResult.Fail(
                    $"{string.Join(", ", stillOut.Select(d => d.Car.DisplayName))} has not been returned by the previous customer yet. Please contact us by phone.");

            rental.Status = RentalStatus.Active;
            return Save(rental);
        }

        public OperationResult Return(int rentalId, string userId)
        {
            var rental = FindUserRental(rentalId, userId);
            if (rental is null)
                return OperationResult.Fail("Rental not found.");

            if (!CanReturn(rental))
                return OperationResult.Fail("Only an active rental can be returned.");

            rental.ActualReturnDate = Today;
            rental.LateFee = _pricingService.CalculateLateFee(rental.RentalDetails!, Today);
            rental.Status = RentalStatus.Completed;
            return Save(rental);
        }

        private OperationResult Save(Rental rental) =>
            _rentalRepository.UpdateRental(rental)
                ? OperationResult.Success()
                : OperationResult.Fail("The status of this rental has just changed. Please check it and try again.");

        private Rental? FindUserRental(int rentalId, string userId)
        {
            var rental = _rentalRepository.GetRentalById(rentalId);
            return rental is not null && rental.UserId == userId ? rental : null;
        }
    }
}
