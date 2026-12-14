using Microsoft.EntityFrameworkCore;

namespace DeluxeAuto.Models
{
    public class Car
    {
        public int CarId { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public Transmission Transmission { get; set; }
        public FuelType FuelType { get; set; }
        public int Seats { get; set; }

        public string? ShortDescription { get; set; }
        public string? LongDescription { get; set; }

        [Precision(18, 2)]
        public decimal PricePerDay { get; set; }

        [Precision(18, 2)]
        public decimal Deposit { get; set; }

        public int MinDriverAge { get; set; } = 21;

        public int MinExperienceYears { get; set; } = 2;

        public string? ImageUrl { get; set; }
        public string? ImageThumbnailUrl { get; set; }

        public bool IsFeatured { get; set; }

        public bool IsAvailable { get; set; } = true;

        public int CarClassId { get; set; }
        public CarClass CarClass { get; set; } = default!;

        public string DisplayName => $"{Brand} {Model}";
    }
}
