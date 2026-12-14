using DeluxeAuto.Models;

namespace DeluxeAuto.Services
{
    public interface IRentalService
    {
        OperationResult ValidateDates(DateTime startDate, DateTime endDate);
        OperationResult ValidateBooking(Car car, DateTime startDate, DateTime endDate);
        OperationResult ValidateDriver(Rental rental, IEnumerable<BookingCartItem> items);

        PlacementResult PlaceRental(Rental form, IReadOnlyCollection<BookingCartItem> items, string? userId);

        bool CanUserCancel(Rental rental);
        bool CanPickUp(Rental rental);
        bool CanReturn(Rental rental);
        OverdueInfo? GetOverdue(Rental rental);

        OperationResult CancelByUser(int rentalId, string userId);
        OperationResult PickUp(int rentalId, string userId);
        OperationResult Return(int rentalId, string userId);
    }
}
