using Microsoft.EntityFrameworkCore;

namespace DeluxeAuto.Models
{
    public class BookingCart : IBookingCart
    {
        private readonly DeluxeAutoDbContext _carRentalDbContext;

        public string? BookingCartId { get; set; }

        public List<BookingCartItem> BookingCartItems { get; set; } = default!;

        private BookingCart(DeluxeAutoDbContext carRentalDbContext)
        {
            _carRentalDbContext = carRentalDbContext;
        }

        public static BookingCart GetCart(IServiceProvider services)
        {
            ISession? session = services.GetRequiredService<IHttpContextAccessor>()?.HttpContext?.Session;

            DeluxeAutoDbContext context = services.GetService<DeluxeAutoDbContext>() ?? throw new Exception("Error initializing");

            string cartId = session?.GetString("CartId") ?? Guid.NewGuid().ToString();

            session?.SetString("CartId", cartId);

            return new BookingCart(context) { BookingCartId = cartId };
        }

        public OperationResult AddToCart(Car car, DateTime startDate, DateTime endDate)
        {
            startDate = startDate.Date;
            endDate = endDate.Date;

            bool overlapsInCart = _carRentalDbContext.BookingCartItems.Any(i =>
                i.BookingCartId == BookingCartId &&
                i.CarId == car.CarId &&
                i.StartDate < endDate && startDate < i.EndDate);

            if (overlapsInCart)
            {
                return OperationResult.Fail($"{car.DisplayName} is already in your cart for overlapping dates.");
            }

            _carRentalDbContext.BookingCartItems.Add(new BookingCartItem
            {
                BookingCartId = BookingCartId,
                CarId = car.CarId,
                StartDate = startDate,
                EndDate = endDate
            });
            _carRentalDbContext.SaveChanges();

            return OperationResult.Success();
        }

        public void RemoveFromCart(int bookingCartItemId)
        {
            var item = _carRentalDbContext.BookingCartItems.SingleOrDefault(
                i => i.BookingCartItemId == bookingCartItemId && i.BookingCartId == BookingCartId);

            if (item != null)
            {
                _carRentalDbContext.BookingCartItems.Remove(item);
                _carRentalDbContext.SaveChanges();
            }
        }

        public List<BookingCartItem> GetBookingCartItems()
        {
            return BookingCartItems ??=
                _carRentalDbContext.BookingCartItems
                    .Where(c => c.BookingCartId == BookingCartId)
                    .Include(i => i.Car).ThenInclude(c => c.CarClass)
                    .OrderBy(i => i.StartDate)
                    .ToList();
        }

        public void ClearCart()
        {
            var cartItems = _carRentalDbContext.BookingCartItems
                .Where(cart => cart.BookingCartId == BookingCartId);

            _carRentalDbContext.BookingCartItems.RemoveRange(cartItems);
            _carRentalDbContext.SaveChanges();
        }
    }
}
