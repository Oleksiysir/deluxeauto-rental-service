using DeluxeAuto.Models;

namespace DeluxeAuto.UnitTests.Infrastructure
{
    public class CarBuilder
    {
        public const int DefaultId = 1;
        public const string DefaultBrand = "Toyota";
        public const string DefaultModel = "Corolla";
        public const decimal DefaultPricePerDay = 1000m;
        public const decimal DefaultDeposit = 5000m;
        public const int DefaultMinDriverAge = 21;
        public const int DefaultMinExperienceYears = 2;

        private readonly Car _car = new()
        {
            CarId = DefaultId,
            Brand = DefaultBrand,
            Model = DefaultModel,
            PricePerDay = DefaultPricePerDay,
            Deposit = DefaultDeposit,
            MinDriverAge = DefaultMinDriverAge,
            MinExperienceYears = DefaultMinExperienceYears,
            IsAvailable = true,
            CarClassId = TestCarClasses.EconomyId,
            CarClass = new CarClass { CarClassId = TestCarClasses.EconomyId, Name = TestCarClasses.Economy }
        };

        public CarBuilder WithId(int carId)
        {
            _car.CarId = carId;
            return this;
        }

        public CarBuilder InClass(int carClassId, string carClassName)
        {
            _car.CarClassId = carClassId;
            _car.CarClass = new CarClass { CarClassId = carClassId, Name = carClassName };
            return this;
        }

        public CarBuilder OutOfService()
        {
            _car.IsAvailable = false;
            return this;
        }

        public Car Build() => _car;
    }
}
