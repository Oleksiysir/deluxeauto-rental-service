using DeluxeAuto.Models;
using DeluxeAuto.UnitTests.Infrastructure;

namespace DeluxeAuto.UnitTests.Lifecycle
{
    public class RentalServiceReturnTests : RentalServiceTestBase
    {
        private const decimal LateFee = 4500m;

        private readonly Car _car = new CarBuilder().Build();

        public RentalServiceReturnTests()
        {
            PricingService
                .Setup(p => p.CalculateLateFee(It.IsAny<IEnumerable<RentalDetail>>(), It.IsAny<DateTime>()))
                .Returns(LateFee);
        }

        private Rental StoredRental(RentalStatus status)
        {
            var rental = new RentalBuilder()
                .WithStatus(status)
                .WithLine(_car, TestDates.DaysFromToday(-5), TestDates.DaysFromToday(-2))
                .Build();
            SetupStoredRental(rental);
            return rental;
        }

        /// <summary>
        /// Позитивний сценарій: при поверненні активної оренди зберігається штраф, розрахований сервісом цін
        /// (оренда стає завершеною).
        /// </summary>
        [Fact]
        public void Return_ActiveRental_StoresLateFeeFromPricingService()
        {
            // Arrange
            var rental = StoredRental(RentalStatus.Active);
            var service = CreateService();

            // Act
            service.Return(rental.RentalId, TestUsers.OwnerId);

            // Assert
            Assert.Equal(LateFee, rental.LateFee);
        }

        /// <summary>
        /// Негативний сценарій: повернути можна лише видане авто; підтверджену, але не видану оренду повернути не можна.
        /// </summary>
        [Fact]
        public void Return_ConfirmedRental_Fails()
        {
            // Arrange
            var rental = StoredRental(RentalStatus.Confirmed);
            var service = CreateService();

            // Act
            var result = service.Return(rental.RentalId, TestUsers.OwnerId);

            // Assert
            Assert.False(result.Succeeded);
        }
    }
}
