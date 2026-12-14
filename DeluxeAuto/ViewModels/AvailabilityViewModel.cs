using DeluxeAuto.Models;
using DeluxeAuto.Services;

namespace DeluxeAuto.ViewModels
{
    public record AvailableCar(Car Car, PriceQuote Quote, DateTime StartDate, DateTime EndDate);

    public class AvailabilityViewModel
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public string? CarClass { get; set; }

        public IReadOnlyList<string> ClassNames { get; set; } = Array.Empty<string>();

        public DateSearchForm Form => new(StartDate, EndDate, CarClass, ClassNames);

        public bool Searched { get; set; }

        public List<string> Errors { get; } = new();
        public IReadOnlyList<AvailableCar> Available { get; set; } = Array.Empty<AvailableCar>();

        public int BookedCount { get; set; }

        public int Days => RentalRules.GetDays(StartDate, EndDate);
    }
}
