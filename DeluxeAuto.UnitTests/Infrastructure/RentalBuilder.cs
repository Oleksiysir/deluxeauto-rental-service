using DeluxeAuto.Models;

namespace DeluxeAuto.UnitTests.Infrastructure
{
    public class RentalBuilder
    {
        public const int DefaultId = 1;

        private readonly Rental _rental = new()
        {
            RentalId = DefaultId,
            UserId = TestUsers.OwnerId,
            FirstName = TestDrivers.FirstName,
            LastName = TestDrivers.LastName,
            PhoneNumber = TestDrivers.Phone,
            Email = TestDrivers.Email,
            DriverLicenseNumber = TestLicenses.Valid,
            BirthDate = TestDates.Today.AddYears(-TestDrivers.AdultAgeYears),
            LicenseIssueDate = TestDates.Today.AddYears(-TestDrivers.ExperiencedYears),
            Status = RentalStatus.Confirmed,
            CreatedAt = TestDates.Now,
            RentalDetails = new List<RentalDetail>()
        };

        public RentalBuilder WithId(int rentalId)
        {
            _rental.RentalId = rentalId;
            return this;
        }

        public RentalBuilder WithStatus(RentalStatus status)
        {
            _rental.Status = status;
            return this;
        }

        public RentalBuilder CreatedAt(DateTime createdAt)
        {
            _rental.CreatedAt = createdAt;
            return this;
        }

        public RentalBuilder WithLicense(string licenseNumber)
        {
            _rental.DriverLicenseNumber = licenseNumber;
            return this;
        }

        public RentalBuilder WithDriver(DateTime? birthDate, DateTime? licenseIssueDate)
        {
            _rental.BirthDate = birthDate;
            _rental.LicenseIssueDate = licenseIssueDate;
            return this;
        }

        public RentalBuilder WithLine(Car car, DateTime startDate, DateTime endDate)
        {
            _rental.RentalDetails!.Add(new RentalDetail
            {
                CarId = car.CarId,
                Car = car,
                StartDate = startDate,
                EndDate = endDate,
                Days = (endDate - startDate).Days,
                PricePerDay = car.PricePerDay,
                Deposit = car.Deposit
            });
            return this;
        }

        public RentalBuilder WithLine(int carId, DateTime startDate, DateTime endDate)
        {
            _rental.RentalDetails!.Add(new RentalDetail
            {
                CarId = carId,
                StartDate = startDate,
                EndDate = endDate,
                Days = (endDate - startDate).Days
            });
            return this;
        }

        public Rental Build() => _rental;
    }
}
