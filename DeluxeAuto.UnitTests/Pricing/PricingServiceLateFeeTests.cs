using DeluxeAuto.Models;
using DeluxeAuto.Services;
using DeluxeAuto.UnitTests.Infrastructure;

namespace DeluxeAuto.UnitTests.Pricing
{
    public class PricingServiceLateFeeTests
    {
        private const int RentalDays = 3;

        private readonly PricingService _pricingService = new();

        private static RentalDetail[] LineEndingOn(DateTime endDate) => new[]
        {
            new RentalDetail
            {
                StartDate = endDate.AddDays(-RentalDays),
                EndDate = endDate,
                PricePerDay = CarBuilder.DefaultPricePerDay
            }
        };

        private static decimal ExpectedFee(int overdueDays) =>
            overdueDays * CarBuilder.DefaultPricePerDay * RentalRules.LateFeeMultiplier;

        /// <summary>
        /// Позитивний сценарій: за кожну прострочену добу нараховується 150% добової ціни.
        /// </summary>
        [Fact]
        public void CalculateLateFee_ReturnedTwoDaysLate_ChargesFeeForEachOverdueDay()
        {
            // Arrange
            const int overdueDays = 2;
            var details = LineEndingOn(TestDates.DaysFromToday(-overdueDays));

            // Act
            decimal fee = _pricingService.CalculateLateFee(details, TestDates.Today);

            // Assert
            Assert.Equal(ExpectedFee(overdueDays), fee);
        }

        /// <summary>
        /// Негативний сценарій: дострокове повернення не дає від'ємного штрафу.
        /// </summary>
        [Fact]
        public void CalculateLateFee_ReturnedBeforeReturnDate_ReturnsZero()
        {
            // Arrange
            var details = LineEndingOn(TestDates.DaysFromToday(RentalDays));

            // Act
            decimal fee = _pricingService.CalculateLateFee(details, TestDates.Today);

            // Assert
            Assert.Equal(0m, fee);
        }

        /// <summary>
        /// Граничні значення: повернення точно в дату повернення без штрафу, на 1 добу пізніше вже зі штрафом.
        /// </summary>
        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        public void CalculateLateFee_ReturnOnOrRightAfterReturnDate_ChargesExpectedFee(int overdueDays)
        {
            // Arrange
            var details = LineEndingOn(TestDates.DaysFromToday(-overdueDays));

            // Act
            decimal fee = _pricingService.CalculateLateFee(details, TestDates.Today);

            // Assert
            Assert.Equal(ExpectedFee(overdueDays), fee);
        }
    }
}
