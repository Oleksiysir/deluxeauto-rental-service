using DeluxeAuto.Models;
using Microsoft.AspNetCore.Mvc;

namespace DeluxeAuto.Components
{
    public class BookingCartSummary : ViewComponent
    {
        private readonly IBookingCart _bookingCart;

        public BookingCartSummary(IBookingCart bookingCart)
        {
            _bookingCart = bookingCart;
        }

        public IViewComponentResult Invoke()
        {
            var items = _bookingCart.GetBookingCartItems();
            _bookingCart.BookingCartItems = items;
            return View(items.Count);
        }
    }
}
