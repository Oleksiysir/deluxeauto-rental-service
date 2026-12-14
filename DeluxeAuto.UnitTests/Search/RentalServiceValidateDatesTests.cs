using DeluxeAuto.Services;
using DeluxeAuto.UnitTests.Infrastructure;

namespace DeluxeAuto.UnitTests.Search
{
    public class RentalServiceValidateDatesTests : RentalServiceTestBase
    {
        private const int DefaultRentalDays = 3;

        /// <summary>
        /// Позитивний сценарій: оренда на 3 доби з отриманням через 10 днів проходить перевірку дат.
        /// </summary>
        [Fact]
        public void ValidateDates_ValidFuturePeriod_Succeeds()
        {
            // Arrange
            var service = CreateService();
            var startDate = TestDates.DaysFromToday(10);

            // Act
            var result = service.ValidateDates(startDate, startDate.AddDays(DefaultRentalDays));

            // Assert
            Assert.True(result.Succeeded);
        }

        /// <summary>
        /// Негативний сценарій: дата повернення на 3 доби раніше за дату отримання, тож перевірка дат не проходить.
        /// </summary>
        [Fact]
        public void ValidateDates_ReturnDateBeforePickupDate_Fails()
        {
            // Arrange
            var service = CreateService();
            var startDate = TestDates.DaysFromToday(10);

            // Act
            var result = service.ValidateDates(startDate, startDate.AddDays(-DefaultRentalDays));

            // Assert
            Assert.False(result.Succeeded);
        }

        /// <summary>
        /// Граничні значення правил дат: отримання сьогодні/вчора, 180/181 день наперед,
        /// тривалість 0/1 та 30/31 доба.
        /// </summary>
        [Theory]
        [InlineData(0, RentalRules.MinRentalDays, true)]
        [InlineData(-1, RentalRules.MinRentalDays, false)]
        [InlineData(RentalRules.MaxDaysInAdvance, RentalRules.MinRentalDays, true)]
        [InlineData(RentalRules.MaxDaysInAdvance + 1, RentalRules.MinRentalDays, false)]
        [InlineData(1, RentalRules.MinRentalDays - 1, false)]
        [InlineData(1, RentalRules.MaxRentalDays, true)]
        [InlineData(1, RentalRules.MaxRentalDays + 1, false)]
        public void ValidateDates_BoundaryValues_ReturnsExpected(int daysFromToday, int rentalDays, bool expected)
        {
            // Arrange
            var service = CreateService();
            var startDate = TestDates.DaysFromToday(daysFromToday);

            // Act
            var result = service.ValidateDates(startDate, startDate.AddDays(rentalDays));

            // Assert
            Assert.Equal(expected, result.Succeeded);
        }
    }
}
