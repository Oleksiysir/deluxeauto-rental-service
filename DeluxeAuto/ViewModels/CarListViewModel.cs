using DeluxeAuto.Models;

namespace DeluxeAuto.ViewModels
{
    public record ClassFilterItem(string Name, int Count);

    public class CarListViewModel
    {
        public IEnumerable<Car> Cars { get; init; } = Array.Empty<Car>();

        public string Title { get; init; } = "All cars";

        public string? SelectedClass { get; init; }
        public Transmission? Transmission { get; init; }
        public FuelType? Fuel { get; init; }
        public int? MinSeats { get; init; }
        public string? Sort { get; init; }

        public string View { get; init; } = "list";

        public IReadOnlyList<ClassFilterItem> Classes { get; init; } = Array.Empty<ClassFilterItem>();

        public int TotalCount { get; init; }

        public bool HasFilters =>
            !string.IsNullOrEmpty(SelectedClass) || Transmission.HasValue || Fuel.HasValue || MinSeats.HasValue;
    }
}
