using DeluxeAuto.Models;
using DeluxeAuto.Services;
using DeluxeAuto.UnitTests.Infrastructure;

namespace DeluxeAuto.UnitTests.Pricing
{
    public class PricingServiceCalculateTests
    {
        private readonly PricingService _pricingService = new();
        private readonly Car _car = new CarBuilder().Build();

        /// <summary>
        /// Позитивний сценарій: оренда на 10 діб коштує ціна за добу × 10 мінус знижка 10%.
        /// </summary>
        [Fact]
        public void Calculate_TenDayRental_TotalIncludesTenPercentDiscount()
        {
            // Arrange
            const int days = 10;
            const int expectedPercent = 10;
            var startDate = TestDates.Tomorrow;
            decimal expectedTotal = CarBuilder.DefaultPricePerDay * days * (100 - expectedPercent) / 100m;

            // Act
            var quote = _pricingService.Calculate(_car, startDate, startDate.AddDays(days));

            // Assert
            Assert.Equal(expectedTotal, quote.Total);
        }

        /// <summary>
        /// Негативний сценарій: дата повернення раніше за дату отримання, тож рахується мінімальний строк (1 доба).
        /// </summary>
        [Fact]
        public void Calculate_ReturnDateBeforePickupDate_ChargesMinimumRentalDays()
        {
            // Arrange
            var startDate = TestDates.DaysFromToday(5);
            var endDate = startDate.AddDays(-2);

            // Act
            var quote = _pricingService.Calculate(_car, startDate, endDate);

            // Assert
            Assert.Equal(RentalRules.MinRentalDays, quote.Days);
        }

        /// <summary>
        /// Граничні значення прогресивної знижки: 2/3 доби — 0/5 %, 6/7 діб — 5/10 %, 13/14 діб — 10/15 %.
        /// </summary>
        [Theory]
        [InlineData(2, 0)]
        [InlineData(3, 5)]
        [InlineData(6, 5)]
        [InlineData(7, 10)]
        [InlineData(13, 10)]
        [InlineData(14, 15)]
        public void Calculate_DiscountThresholdBoundaries_AppliesExpectedPercent(int days, int expectedPercent)
        {
            // Arrange
            var startDate = TestDates.Tomorrow;

            // Act
            var quote = _pricingService.Calculate(_car, startDate, startDate.AddDays(days));

            // Assert
            Assert.Equal(expectedPercent, quote.DiscountPercent);
        }
    }
}
