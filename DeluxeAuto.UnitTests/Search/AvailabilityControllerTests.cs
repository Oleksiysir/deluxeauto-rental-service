using DeluxeAuto.Controllers;
using DeluxeAuto.Models;
using DeluxeAuto.Services;
using DeluxeAuto.UnitTests.Infrastructure;
using DeluxeAuto.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace DeluxeAuto.UnitTests.Search
{
    public class AvailabilityControllerTests
    {
        private const int EconomyFreeCarId = 1;
        private const int EconomyBookedCarId = 2;
        private const int EconomyOutOfServiceCarId = 3;
        private const int BusinessFreeCarId = 4;
        private const string DateError = "date error";

        private static readonly DateTime StartDate = TestDates.DaysFromToday(5);
        private static readonly DateTime EndDate = TestDates.DaysFromToday(8);

        private readonly Mock<ICarRepository> _carRepository = new();
        private readonly Mock<ICarClassRepository> _carClassRepository = new();
        private readonly Mock<IAvailabilityService> _availabilityService = new();
        private readonly Mock<IRentalService> _rentalService = new();
        private readonly Mock<IPricingService> _pricingService = new();

        public AvailabilityControllerTests()
        {
            _carRepository.SetupGet(r => r.AllCars).Returns(new List<Car>
            {
                new CarBuilder().WithId(EconomyFreeCarId).Build(),
                new CarBuilder().WithId(EconomyBookedCarId).Build(),
                new CarBuilder().WithId(EconomyOutOfServiceCarId).OutOfService().Build(),
                new CarBuilder().WithId(BusinessFreeCarId).InClass(TestCarClasses.BusinessId, TestCarClasses.Business).Build()
            });
            _carClassRepository.SetupGet(r => r.AllCarClasses).Returns(new[]
            {
                new CarClass { CarClassId = TestCarClasses.EconomyId, Name = TestCarClasses.Economy },
                new CarClass { CarClassId = TestCarClasses.BusinessId, Name = TestCarClasses.Business }
            });
            _availabilityService
                .Setup(a => a.IsCarAvailable(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int?>()))
                .Returns(true);
            _availabilityService
                .Setup(a => a.IsCarAvailable(EconomyBookedCarId, It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int?>()))
                .Returns(false);
            _rentalService
                .Setup(s => s.ValidateDates(It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .Returns(() => OperationResult.Success());
            _pricingService
                .Setup(p => p.Calculate(It.IsAny<Car>(), It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .Returns((Car car, DateTime _, DateTime _) => new PriceQuote(1, car.PricePerDay, car.PricePerDay, 0, 0m, car.PricePerDay, car.Deposit));
        }

        private AvailabilityController CreateController() =>
            new(_carRepository.Object, _carClassRepository.Object, _availabilityService.Object,
                _rentalService.Object, _pricingService.Object, ClockFactory.Create().Object);

        private static AvailabilityViewModel ModelOf(IActionResult result) =>
            (AvailabilityViewModel)((ViewResult)result).Model!;

        /// <summary>
        /// Позитивний сценарій: пошук за датами та класом Economy повертає лише вільне справне авто цього класу
        /// (заброньоване, несправне та авто іншого класу відсіюються).
        /// </summary>
        [Fact]
        public void Index_ValidDatesAndClass_ReturnsOnlyFreeCarsOfSelectedClass()
        {
            // Arrange
            var controller = CreateController();

            // Act
            var model = ModelOf(controller.Index(StartDate, EndDate, TestCarClasses.Economy));

            // Assert
            Assert.Equal(new[] { EconomyFreeCarId }, model.Available.Select(a => a.Car.CarId));
        }

        /// <summary>
        /// Негативний сценарій: некоректні дати, тож замість результатів показуються помилки.
        /// </summary>
        [Fact]
        public void Index_InvalidDates_ReturnsValidationErrors()
        {
            // Arrange
            _rentalService
                .Setup(s => s.ValidateDates(It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .Returns(() => OperationResult.Fail(DateError));
            var controller = CreateController();

            // Act
            var model = ModelOf(controller.Index(EndDate, StartDate));

            // Assert
            Assert.NotEmpty(model.Errors);
        }
    }
}
