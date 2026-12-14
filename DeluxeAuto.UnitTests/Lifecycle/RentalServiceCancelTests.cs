using DeluxeAuto.Models;
using DeluxeAuto.UnitTests.Infrastructure;

namespace DeluxeAuto.UnitTests.Lifecycle
{
    public class RentalServiceCancelTests : RentalServiceTestBase
    {
        private const int RentalDays = 3;

        private readonly Car _car = new CarBuilder().Build();

        private Rental StoredRental(RentalStatus status, DateTime startDate)
        {
            var rental = new RentalBuilder()
                .WithStatus(status)
                .WithLine(_car, startDate, startDate.AddDays(RentalDays))
                .Build();
            SetupStoredRental(rental);
            return rental;
        }

        /// <summary>
        /// Позитивний сценарій: підтверджену оренду можна скасувати до дня отримання.
        /// </summary>
        [Fact]
        public void CancelByUser_ConfirmedRentalBeforePickupDay_Succeeds()
        {
            // Arrange
            var rental = StoredRental(RentalStatus.Confirmed, TestDates.DaysFromToday(5));
            var service = CreateService();

            // Act
            var result = service.CancelByUser(rental.RentalId, TestUsers.OwnerId);

            // Assert
            Assert.True(result.Succeeded);
        }

        /// <summary>
        /// Негативний сценарій: оренду, за якою авто вже видано (Active), скасувати онлайн не можна.
        /// </summary>
        [Fact]
        public void CancelByUser_ActiveRental_Fails()
        {
            // Arrange
            var rental = StoredRental(RentalStatus.Active, TestDates.Yesterday);
            var service = CreateService();

            // Act
            var result = service.CancelByUser(rental.RentalId, TestUsers.OwnerId);

            // Assert
            Assert.False(result.Succeeded);
        }

        /// <summary>
        /// Граничні значення: за добу до отримання скасування дозволене, у день отримання вже ні.
        /// </summary>
        [Theory]
        [InlineData(1, true)]
        [InlineData(0, false)]
        public void CancelByUser_DaysBeforePickup_ReturnsExpected(int daysBeforePickup, bool expected)
        {
            // Arrange
            var rental = StoredRental(RentalStatus.Confirmed, TestDates.DaysFromToday(daysBeforePickup));
            var service = CreateService();

            // Act
            var result = service.CancelByUser(rental.RentalId, TestUsers.OwnerId);

            // Assert
            Assert.Equal(expected, result.Succeeded);
        }
    }
}
