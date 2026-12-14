using DeluxeAuto.Models;
using DeluxeAuto.Services;
using DeluxeAuto.UnitTests.Infrastructure;

namespace DeluxeAuto.UnitTests.Availability
{
    public class AvailabilityServiceTests : IDisposable
    {
        private const int CarId = CarBuilder.DefaultId;
        private const int RentalDays = 3;

        private static readonly DateTime BookedStart = TestDates.DaysFromToday(5);
        private static readonly DateTime BookedEnd = TestDates.DaysFromToday(10);

        private readonly DeluxeAutoDbContext _context;
        private readonly AvailabilityService _service;

        public AvailabilityServiceTests()
        {
            _context = InMemoryDbFactory.Create();
            _context.AddCars(new CarBuilder().WithId(CarId).Build());
            _service = new AvailabilityService(_context, ClockFactory.Create().Object);
        }

        public void Dispose() => _context.Dispose();

        /// <summary>
        /// Позитивний сценарій: автомобіль без оренд вільний на вибрані дати.
        /// </summary>
        [Fact]
        public void IsCarAvailable_NoRentalsForCar_ReturnsTrue()
        {
            // Arrange
            var startDate = TestDates.DaysFromToday(3);

            // Act
            bool available = _service.IsCarAvailable(CarId, startDate, startDate.AddDays(RentalDays));

            // Assert
            Assert.True(available);
        }

        /// <summary>
        /// Негативний сценарій: період перетинається з підтвердженою орендою, тож автомобіль зайнятий.
        /// </summary>
        [Fact]
        public void IsCarAvailable_OverlapsConfirmedRental_ReturnsFalse()
        {
            // Arrange
            _context.AddRental(CarId, BookedStart, BookedEnd, RentalStatus.Confirmed);

            // Act
            bool available = _service.IsCarAvailable(CarId, BookedStart.AddDays(2), BookedEnd.AddDays(2));

            // Assert
            Assert.False(available);
        }

        /// <summary>
        /// Граничні значення інтервалу [start; end): отримання за добу до повернення попереднього клієнта
        /// заборонене, а в день його повернення вже дозволене.
        /// </summary>
        [Theory]
        [InlineData(-1, false)]
        [InlineData(0, true)]
        public void IsCarAvailable_PickupRelativeToPreviousReturnDay_ReturnsExpected(int daysFromPreviousReturn, bool expected)
        {
            // Arrange
            _context.AddRental(CarId, BookedStart, BookedEnd, RentalStatus.Confirmed);
            var startDate = BookedEnd.AddDays(daysFromPreviousReturn);

            // Act
            bool available = _service.IsCarAvailable(CarId, startDate, startDate.AddDays(RentalDays));

            // Assert
            Assert.Equal(expected, available);
        }
    }
}
