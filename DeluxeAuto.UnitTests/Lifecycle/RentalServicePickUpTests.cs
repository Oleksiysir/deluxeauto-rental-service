using DeluxeAuto.Models;
using DeluxeAuto.UnitTests.Infrastructure;

namespace DeluxeAuto.UnitTests.Lifecycle
{
    public class RentalServicePickUpTests : RentalServiceTestBase
    {
        private readonly Car _car = new CarBuilder().Build();

        private Rental StoredRental(RentalStatus status, DateTime startDate, DateTime endDate)
        {
            var rental = new RentalBuilder()
                .WithStatus(status)
                .WithLine(_car, startDate, endDate)
                .Build();
            SetupStoredRental(rental);
            return rental;
        }

        /// <summary>
        /// Позитивний сценарій: підтверджену оренду в межах періоду видають клієнту, і вона стає активною.
        /// </summary>
        [Fact]
        public void PickUp_ConfirmedRentalWithinPeriod_SetsStatusActive()
        {
            // Arrange
            var rental = StoredRental(RentalStatus.Confirmed, TestDates.Yesterday, TestDates.DaysFromToday(3));
            var service = CreateService();

            // Act
            service.PickUp(rental.RentalId, TestUsers.OwnerId);

            // Assert
            Assert.Equal(RentalStatus.Active, rental.Status);
        }

        /// <summary>
        /// Негативний сценарій: авто за непідтвердженою заявкою (New) не видається.
        /// </summary>
        [Fact]
        public void PickUp_RentalNotConfirmed_Fails()
        {
            // Arrange
            var rental = StoredRental(RentalStatus.New, TestDates.Today, TestDates.DaysFromToday(3));
            var service = CreateService();

            // Act
            var result = service.PickUp(rental.RentalId, TestUsers.OwnerId);

            // Assert
            Assert.False(result.Succeeded);
        }

        /// <summary>
        /// Граничні значення вікна видачі: за день до початку (ні), у день початку (так),
        /// за день до повернення (так), у день повернення (ні).
        /// </summary>
        [Theory]
        [InlineData(1, 4, false)]
        [InlineData(0, 3, true)]
        [InlineData(-3, 1, true)]
        [InlineData(-3, 0, false)]
        public void PickUp_TodayRelativeToRentalPeriod_ReturnsExpected(int startFromToday, int endFromToday, bool expected)
        {
            // Arrange
            var rental = StoredRental(RentalStatus.Confirmed, TestDates.DaysFromToday(startFromToday), TestDates.DaysFromToday(endFromToday));
            var service = CreateService();

            // Act
            var result = service.PickUp(rental.RentalId, TestUsers.OwnerId);

            // Assert
            Assert.Equal(expected, result.Succeeded);
        }
    }
}
