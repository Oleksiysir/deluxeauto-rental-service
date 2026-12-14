namespace DeluxeAuto.Models
{
    public interface IBookingCart
    {
        OperationResult AddToCart(Car car, DateTime startDate, DateTime endDate);
        void RemoveFromCart(int bookingCartItemId);
        List<BookingCartItem> GetBookingCartItems();
        void ClearCart();
        List<BookingCartItem> BookingCartItems { get; set; }
    }
}
