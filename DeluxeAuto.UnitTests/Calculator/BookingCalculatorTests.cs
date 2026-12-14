using Bunit;
using DeluxeAuto.App.Pages;
using DeluxeAuto.Models;
using DeluxeAuto.Services;
using DeluxeAuto.UnitTests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace DeluxeAuto.UnitTests.Calculator
{
    public class BookingCalculatorTests : TestContext
    {
        private const int CarId = CarBuilder.DefaultId;
        private const string DateInputFormat = "yyyy-MM-dd";
        private const string BookingError = "booking error";

        private readonly Car _car = new CarBuilder().WithId(CarId).Build();
        private readonly Mock<ICarRepository> _carRepository = new();
        private readonly Mock<IRentalService> _rentalService = new();

        public BookingCalculatorTests()
        {
            _carRepository.Setup(r => r.GetCarById(CarId)).Returns(_car);
            _rentalService
                .Setup(s => s.ValidateBooking(It.IsAny<Car>(), It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .Returns(() => OperationResult.Success());

            Services.AddSingleton(_carRepository.Object);
            Services.AddSingleton(_rentalService.Object);
            Services.AddSingleton<IPricingService>(new PricingService());
            Services.AddSingleton(ClockFactory.Create().Object);
        }

        private IRenderedComponent<BookingCalculator> RenderCalculator() =>
            RenderComponent<BookingCalculator>(parameters => parameters.Add(p => p.CarId, CarId));

        private static void ChangeReturnDate(IRenderedComponent<BookingCalculator> calculator, int rentalDays) =>
            calculator.Find(CalculatorSelectors.ReturnDate).Change(TestDates.Tomorrow.AddDays(rentalDays).ToString(DateInputFormat));

        /// <summary>
        /// Позитивний сценарій: після зміни дати повернення на 10 діб підсумок перераховується зі знижкою 10%.
        /// </summary>
        [Fact]
        public void ChangeReturnDate_TenDayRental_RecalculatesTotalWithTenPercentDiscount()
        {
            // Arrange
            const int days = 10;
            const int discountPercent = 10;
            var calculator = RenderCalculator();
            string expectedTotal = (CarBuilder.DefaultPricePerDay * days * (100 - discountPercent) / 100m).ToMoney();

            // Act
            ChangeReturnDate(calculator, days);

            // Assert
            Assert.Equal(expectedTotal, calculator.Find(CalculatorSelectors.Total).TextContent.Trim());
        }

        /// <summary>
        /// Негативний сценарій: бронювання не проходить перевірку, тож показується список помилок.
        /// </summary>
        [Fact]
        public void Render_BookingValidationFails_ShowsErrors()
        {
            // Arrange
            _rentalService
                .Setup(s => s.ValidateBooking(It.IsAny<Car>(), It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .Returns(() => OperationResult.Fail(BookingError));

            // Act
            var calculator = RenderCalculator();

            // Assert
            Assert.Single(calculator.FindAll(CalculatorSelectors.ErrorItem));
        }

        /// <summary>
        /// Граничні значення першого порогу знижки: на 2 доби рядка знижки немає, на 3 доби він з'являється.
        /// </summary>
        [Theory]
        [InlineData(2, 0)]
        [InlineData(3, 1)]
        public void ChangeReturnDate_AroundFirstDiscountTier_ShowsDiscountLineAsExpected(int days, int expectedDiscountLines)
        {
            // Arrange
            var calculator = RenderCalculator();

            // Act
            ChangeReturnDate(calculator, days);

            // Assert
            Assert.Equal(expectedDiscountLines, calculator.FindAll(CalculatorSelectors.DiscountLine).Count);
        }
    }
}
