using Microsoft.EntityFrameworkCore;

namespace DeluxeAuto.Models
{
    public class RentalDetail
    {
        public int RentalDetailId { get; set; }
        public int RentalId { get; set; }
        public int CarId { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public int Days { get; set; }

        [Precision(18, 2)]
        public decimal PricePerDay { get; set; }

        public int DiscountPercent { get; set; }

        [Precision(18, 2)]
        public decimal Total { get; set; }

        [Precision(18, 2)]
        public decimal Deposit { get; set; }

        public Car Car { get; set; } = default!;
        public Rental Rental { get; set; } = default!;
    }
}
