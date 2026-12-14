using DeluxeAuto.Models;
using DeluxeAuto.UnitTests.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace DeluxeAuto.UnitTests.Cart
{
    public class BookingCartTests : IDisposable
    {
        private const int CarId = CarBuilder.DefaultId;
        private const int RentalDays = 3;

        private static readonly DateTime StartDate = TestDates.DaysFromToday(5);
        private static readonly DateTime EndDate = StartDate.AddDays(RentalDays);

        private readonly DeluxeAutoDbContext _context;
        private readonly Car _car = new CarBuilder().WithId(CarId).Build();

        public BookingCartTests()
        {
            _context = InMemoryDbFactory.Create();
            _context.AddCars(_car);
        }

        public void Dispose() => _context.Dispose();

        private BookingCart CreateCart()
        {
            var services = new ServiceCollection();
            services.AddSingleton(new Mock<IHttpContextAccessor>().Object);
            services.AddSingleton(_context);
            return BookingCart.GetCart(services.BuildServiceProvider());
        }

        /// <summary>
        /// Позитивний сценарій: авто додається в порожній кошик.
        /// </summary>
        [Fact]
        public void AddToCart_EmptyCart_Succeeds()
        {
            // Arrange
            var cart = CreateCart();

            // Act
            var result = cart.AddToCart(_car, StartDate, EndDate);

            // Assert
            Assert.True(result.Succeeded);
        }

        /// <summary>
        /// Негативний сценарій: те саме авто на дати, що перетинаються з уже доданими, вдруге не додається.
        /// </summary>
        [Fact]
        public void AddToCart_SameCarOverlappingDates_Fails()
        {
            // Arrange
            var cart = CreateCart();
            cart.AddToCart(_car, StartDate, EndDate);

            // Act
            var result = cart.AddToCart(_car, StartDate.AddDays(1), EndDate.AddDays(1));

            // Assert
            Assert.False(result.Succeeded);
        }

        /// <summary>
        /// Граничні значення: те саме авто з початком за добу до кінця попередньої позиції не додається,
        /// а з початком у день її завершення додається.
        /// </summary>
        [Theory]
        [InlineData(-1, false)]
        [InlineData(0, true)]
        public void AddToCart_SameCarStartingAroundPreviousReturnDay_ReturnsExpected(int daysFromPreviousReturn, bool expected)
        {
            // Arrange
            var cart = CreateCart();
            cart.AddToCart(_car, StartDate, EndDate);
            var nextStart = EndDate.AddDays(daysFromPreviousReturn);

            // Act
            var result = cart.AddToCart(_car, nextStart, nextStart.AddDays(RentalDays));

            // Assert
            Assert.Equal(expected, result.Succeeded);
        }
    }
}
