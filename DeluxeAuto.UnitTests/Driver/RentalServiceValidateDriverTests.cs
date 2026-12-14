using DeluxeAuto.Models;
using DeluxeAuto.UnitTests.Infrastructure;

namespace DeluxeAuto.UnitTests.Driver
{
    public class RentalServiceValidateDriverTests : RentalServiceTestBase
    {
        private const int LicenseMinAge = 16;
        private const int RentalDays = 3;

        private static readonly DateTime PickupDate = TestDates.DaysFromToday(10);

        private static IEnumerable<BookingCartItem> ItemsFor(Car car) =>
            new[] { CartItemFactory.Create(car, PickupDate, PickupDate.AddDays(RentalDays)) };

        private static Rental DriverRental(DateTime? birthDate, DateTime? licenseIssueDate) =>
            new RentalBuilder().WithDriver(birthDate, licenseIssueDate).Build();

        /// <summary>
        /// Позитивний сценарій: водій 30 років зі стажем 10 років відповідає вимогам авто.
        /// </summary>
        [Fact]
        public void ValidateDriver_DriverMeetsCarRequirements_Succeeds()
        {
            // Arrange
            var service = CreateService();
            var rental = DriverRental(PickupDate.AddYears(-TestDrivers.AdultAgeYears), PickupDate.AddYears(-TestDrivers.ExperiencedYears));

            // Act
            var result = service.ValidateDriver(rental, ItemsFor(new CarBuilder().Build()));

            // Assert
            Assert.True(result.Succeeded);
        }

        /// <summary>
        /// Негативний сценарій: не вказана дата народження водія, тож перевірка водія не проходить.
        /// </summary>
        [Fact]
        public void ValidateDriver_MissingBirthDate_Fails()
        {
            // Arrange
            var service = CreateService();
            var rental = DriverRental(null, PickupDate.AddYears(-TestDrivers.ExperiencedYears));

            // Act
            var result = service.ValidateDriver(rental, ItemsFor(new CarBuilder().Build()));

            // Assert
            Assert.False(result.Succeeded);
        }

        /// <summary>
        /// Граничні значення мінімального віку: виповнюється за день до отримання або в день отримання (дозволено),
        /// чи наступного дня після отримання (заборонено).
        /// </summary>
        [Theory]
        [InlineData(-1, true)]
        [InlineData(0, true)]
        [InlineData(1, false)]
        public void ValidateDriver_MinAgeReachedAroundPickupDate_ReturnsExpected(int birthdayShiftDays, bool expected)
        {
            // Arrange
            var service = CreateService();
            var birthDate = PickupDate.AddYears(-CarBuilder.DefaultMinDriverAge).AddDays(birthdayShiftDays);
            var rental = DriverRental(birthDate, birthDate.AddYears(LicenseMinAge));

            // Act
            var result = service.ValidateDriver(rental, ItemsFor(new CarBuilder().Build()));

            // Assert
            Assert.Equal(expected, result.Succeeded);
        }
    }
}
