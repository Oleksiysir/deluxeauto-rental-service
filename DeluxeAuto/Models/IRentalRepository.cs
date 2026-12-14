namespace DeluxeAuto.Models
{
    public interface IRentalRepository
    {
        void CreateRental(Rental rental);
        void CreateRentals(IReadOnlyCollection<Rental> rentals);
        Rental? GetRentalById(int rentalId);
        IEnumerable<Rental> GetRentalsByUser(string userId);
        IEnumerable<Rental> GetRentalsByStatus(RentalStatus status);

        bool UpdateRental(Rental rental);
    }
}
