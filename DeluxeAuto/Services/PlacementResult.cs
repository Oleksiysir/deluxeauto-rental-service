using DeluxeAuto.Models;

namespace DeluxeAuto.Services
{
    public class PlacementResult : OperationResult
    {
        public IReadOnlyList<Rental> Rentals { get; set; } = Array.Empty<Rental>();
    }
}
