using DeluxeAuto.Models;

namespace DeluxeAuto.ViewModels
{
    public class RentalCheckoutViewModel
    {
        public Rental Rental { get; set; } = new();
        public BookingCartViewModel Cart { get; set; } = new(new List<BookingCartLine>());
    }
}
