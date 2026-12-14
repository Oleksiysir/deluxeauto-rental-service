using DeluxeAuto.Models;
using DeluxeAuto.Services;
using DeluxeAuto.UnitTests.Infrastructure;

namespace DeluxeAuto.UnitTests.Booking
{
    public class RentalServicePlaceRentalTests : RentalServiceTestBase
    {
        private static readonly DateTime StartDate = TestDates.DaysFromToday(5);
        private static readonly DateTime EndDate = TestDates.DaysFromToday(8);

        private static Rental NewRental() => new RentalBuilder().WithId(0).Build();

        private static List<BookingCartItem> Cart(int carCount) => CartItemFactory.CreateForCars(carCount, StartDate, EndDate);

        /// <summary>
        /// Позитивний сценарій: коректна заявка зберігається в репозиторії рівно один раз зі статусом New.
        /// </summary>
        [Fact]
        public void PlaceRental_ValidBooking_SavesRentalOnce()
        {
            // Arrange
            var service = CreateService();
            var rental = NewRental();

            // Act
            service.PlaceRental(rental, Cart(1), TestUsers.OwnerId);

            // Assert
            RentalRepository.Verify(r => r.CreateRental(It.Is<Rental>(saved => saved.Status == RentalStatus.New)), Times.Once);
        }

        /// <summary>
        /// Негативний сценарій: дані водія не заповнені, тож заявка не зберігається.
        /// </summary>
        [Fact]
        public void PlaceRental_InvalidDriver_DoesNotSaveRental()
        {
            // Arrange
            var service = CreateService();
            var rental = new RentalBuilder().WithId(0).WithDriver(null, null).Build();

            // Act
            service.PlaceRental(rental, Cart(1), TestUsers.OwnerId);

            // Assert
            RentalRepository.Verify(r => r.CreateRental(It.IsAny<Rental>()), Times.Never);
        }

        /// <summary>
        /// Граничні значення кількості авто в одному оформленні: 0 (ні), 1 (так), 3 (так), 4 (ні).
        /// </summary>
        [Theory]
        [InlineData(0, false)]
        [InlineData(1, true)]
        [InlineData(RentalRules.MaxCarsPerRental, true)]
        [InlineData(RentalRules.MaxCarsPerRental + 1, false)]
        public void PlaceRental_CarCountBoundaries_ReturnsExpected(int carCount, bool expected)
        {
            // Arrange
            var service = CreateService();

            // Act
            var result = service.PlaceRental(NewRental(), Cart(carCount), TestUsers.OwnerId);

            // Assert
            Assert.Equal(expected, result.Succeeded);
        }
    }
}
