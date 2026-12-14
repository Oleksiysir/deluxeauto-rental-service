using DeluxeAuto.Models;
using DeluxeAuto.Services;
using DeluxeAuto.UnitTests.Infrastructure;

namespace DeluxeAuto.UnitTests.Processing
{
    public class RentalProcessorTests
    {
        private readonly Mock<IRentalRepository> _rentalRepository = new();
        private readonly Mock<IAvailabilityService> _availabilityService = new();
        private readonly Car _car = new CarBuilder().Build();

        public RentalProcessorTests()
        {
            _rentalRepository
                .Setup(r => r.GetRentalsByStatus(It.IsAny<RentalStatus>()))
                .Returns(Array.Empty<Rental>());
            _rentalRepository
                .Setup(r => r.UpdateRental(It.IsAny<Rental>()))
                .Returns(true);
            _availabilityService
                .Setup(a => a.IsCarAvailableForReview(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(),
                    It.IsAny<int>(), It.IsAny<DateTime>()))
                .Returns(true);
        }

        private RentalProcessor CreateProcessor() =>
            new(_rentalRepository.Object, _availabilityService.Object, ClockFactory.Create().Object);

        private Rental QueuedRental(RentalStatus status, TimeSpan age, string licenseNumber)
        {
            var rental = new RentalBuilder()
                .WithStatus(status)
                .CreatedAt(TestDates.Now - age)
                .WithLicense(licenseNumber)
                .WithLine(_car, TestDates.DaysFromToday(5), TestDates.DaysFromToday(8))
                .Build();
            _rentalRepository.Setup(r => r.GetRentalsByStatus(status)).Returns(new[] { rental });
            return rental;
        }

        /// <summary>
        /// Позитивний сценарій: заявка з чистим посвідченням і вільним авто після обробки підтверджується.
        /// </summary>
        [Fact]
        public void AdvancePending_ProcessingRentalPassesChecks_BecomesConfirmed()
        {
            // Arrange
            var rental = QueuedRental(RentalStatus.Processing, RentalRules.ProcessingDelay, TestLicenses.Valid);
            var processor = CreateProcessor();

            // Act
            processor.AdvancePending();

            // Assert
            Assert.Equal(RentalStatus.Confirmed, rental.Status);
        }

        /// <summary>
        /// Позитивний сценарій: підтверджена заявка не має причини відмови.
        /// </summary>
        [Fact]
        public void AdvancePending_ProcessingRentalPassesChecks_HasNoRejectionReason()
        {
            // Arrange
            var rental = QueuedRental(RentalStatus.Processing, RentalRules.ProcessingDelay, TestLicenses.Valid);
            var processor = CreateProcessor();

            // Act
            processor.AdvancePending();

            // Assert
            Assert.Null(rental.RejectionReason);
        }

        /// <summary>
        /// Негативний сценарій: посвідчення водія в стоп-листі, тож заявку відхилено.
        /// </summary>
        [Fact]
        public void AdvancePending_BlacklistedLicense_BecomesRejected()
        {
            // Arrange
            var rental = QueuedRental(RentalStatus.Processing, RentalRules.ProcessingDelay, TestLicenses.Blacklisted);
            var processor = CreateProcessor();

            // Act
            processor.AdvancePending();

            // Assert
            Assert.Equal(RentalStatus.Rejected, rental.Status);
        }

        /// <summary>
        /// Граничні значення черги: за 1 мс до QueueDelay заявка лишається New, рівно в QueueDelay переходить у Processing.
        /// </summary>
        [Theory]
        [InlineData(-1, RentalStatus.New)]
        [InlineData(0, RentalStatus.Processing)]
        public void AdvancePending_NewRentalAroundQueueDelay_HasExpectedStatus(int millisecondsFromDelay, RentalStatus expected)
        {
            // Arrange
            var age = RentalRules.QueueDelay + TimeSpan.FromMilliseconds(millisecondsFromDelay);
            var rental = QueuedRental(RentalStatus.New, age, TestLicenses.Valid);
            var processor = CreateProcessor();

            // Act
            processor.AdvancePending();

            // Assert
            Assert.Equal(expected, rental.Status);
        }
    }
}
