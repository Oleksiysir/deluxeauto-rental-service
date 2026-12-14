using DeluxeAuto.Controllers;
using DeluxeAuto.Models;
using DeluxeAuto.Services;
using DeluxeAuto.UnitTests.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace DeluxeAuto.UnitTests.Cart
{
    public class BookingCartControllerTests
    {
        private const int CarId = CarBuilder.DefaultId;
        private const string ValidationError = "validation error";

        private static readonly DateTime StartDate = TestDates.DaysFromToday(5);
        private static readonly DateTime EndDate = TestDates.DaysFromToday(8);

        private readonly Mock<ICarRepository> _carRepository = new();
        private readonly Mock<IBookingCart> _bookingCart = new();
        private readonly Mock<IPricingService> _pricingService = new();
        private readonly Mock<IRentalService> _rentalService = new();
        private readonly Car _car = new CarBuilder().WithId(CarId).Build();

        public BookingCartControllerTests()
        {
            _carRepository.Setup(r => r.GetCarById(CarId)).Returns(_car);
            _rentalService
                .Setup(s => s.ValidateBooking(It.IsAny<Car>(), It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .Returns(() => OperationResult.Success());
            _bookingCart.Setup(c => c.GetBookingCartItems()).Returns(new List<BookingCartItem>());
            _bookingCart
                .Setup(c => c.AddToCart(It.IsAny<Car>(), It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .Returns(() => OperationResult.Success());
        }

        private BookingCartController CreateController() =>
            new(_carRepository.Object, _bookingCart.Object, _pricingService.Object, _rentalService.Object)
            {
                TempData = new TempDataDictionary(new DefaultHttpContext(), Mock.Of<ITempDataProvider>())
            };

        /// <summary>
        /// Позитивний сценарій: коректне бронювання потрапляє в кошик.
        /// </summary>
        [Fact]
        public void Add_ValidBooking_AddsCarToCart()
        {
            // Arrange
            var controller = CreateController();

            // Act
            controller.Add(CarId, StartDate, EndDate);

            // Assert
            _bookingCart.Verify(c => c.AddToCart(_car, StartDate, EndDate), Times.Once);
        }

        /// <summary>
        /// Негативний сценарій: бронювання не пройшло перевірку (зайняті дати чи несправне авто), тож у кошик нічого не додається.
        /// </summary>
        [Fact]
        public void Add_InvalidBooking_DoesNotAddToCart()
        {
            // Arrange
            _rentalService
                .Setup(s => s.ValidateBooking(_car, StartDate, EndDate))
                .Returns(OperationResult.Fail(ValidationError));
            var controller = CreateController();

            // Act
            controller.Add(CarId, StartDate, EndDate);

            // Assert
            _bookingCart.Verify(c => c.AddToCart(It.IsAny<Car>(), It.IsAny<DateTime>(), It.IsAny<DateTime>()), Times.Never);
        }

        /// <summary>
        /// Граничні значення ліміту кошика: при 2 авто третє додається, при 3 авто четверте вже ні.
        /// </summary>
        [Theory]
        [InlineData(RentalRules.MaxCarsPerRental - 1, 1)]
        [InlineData(RentalRules.MaxCarsPerRental, 0)]
        public void Add_CartSizeAroundLimit_AddsOnlyBelowLimit(int carsInCart, int expectedAddCalls)
        {
            // Arrange
            _bookingCart
                .Setup(c => c.GetBookingCartItems())
                .Returns(CartItemFactory.CreateForCars(carsInCart, StartDate, EndDate));
            var controller = CreateController();

            // Act
            controller.Add(CarId, StartDate, EndDate);

            // Assert
            _bookingCart.Verify(c => c.AddToCart(It.IsAny<Car>(), It.IsAny<DateTime>(), It.IsAny<DateTime>()), Times.Exactly(expectedAddCalls));
        }
    }
}
