using DeluxeAuto.Models;
using DeluxeAuto.Services;

namespace DeluxeAuto.ViewModels
{
    public record RentalListItem(Rental Rental, bool CanCancel, bool CanPickUp, bool CanReturn, OverdueInfo? Overdue);

    public class RentalListViewModel
    {
        public IReadOnlyList<RentalListItem> Rentals { get; }

        public bool HasPending => Rentals.Any(i => i.Rental.Status is RentalStatus.New or RentalStatus.Processing);

        public RentalListViewModel(IReadOnlyList<RentalListItem> rentals)
        {
            Rentals = rentals;
        }
    }
}
