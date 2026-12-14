namespace DeluxeAuto.Models
{
    public class BookingCartItem
    {
        public int BookingCartItemId { get; set; }
        public string? BookingCartId { get; set; }

        public int CarId { get; set; }
        public Car Car { get; set; } = default!;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }
    }
}
