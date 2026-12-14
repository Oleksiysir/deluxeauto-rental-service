using DeluxeAuto.Models;
using DeluxeAuto.Services;

namespace DeluxeAuto.UnitTests.Infrastructure
{
    public abstract class RentalServiceTestBase
    {
        protected static readonly PriceQuote DefaultQuote = new(
            Days: 3,
            PricePerDay: CarBuilder.DefaultPricePerDay,
            Subtotal: 3000m,
            DiscountPercent: 5,
            DiscountAmount: 150m,
            Total: 2850m,
            Deposit: CarBuilder.DefaultDeposit);

        protected readonly Mock<IRentalRepository> RentalRepository = new();
        protected readonly Mock<IPricingService> PricingService = new();
        protected readonly Mock<IAvailabilityService> AvailabilityService = new();
        protected readonly Mock<IDateTimeProvider> Clock = ClockFactory.Create();

        protected RentalServiceTestBase()
        {
            AvailabilityService
                .Setup(a => a.IsCarAvailable(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int?>()))
                .Returns(true);
            PricingService
                .Setup(p => p.Calculate(It.IsAny<Car>(), It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .Returns(DefaultQuote);
            RentalRepository
                .Setup(r => r.UpdateRental(It.IsAny<Rental>()))
                .Returns(true);
        }

        protected RentalService CreateService() =>
            new(RentalRepository.Object, PricingService.Object, AvailabilityService.Object, Clock.Object);

        protected void SetupStoredRental(Rental rental) =>
            RentalRepository.Setup(r => r.GetRentalById(rental.RentalId)).Returns(rental);
    }
}
