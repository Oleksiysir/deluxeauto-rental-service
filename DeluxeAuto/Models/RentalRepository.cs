using Microsoft.EntityFrameworkCore;

namespace DeluxeAuto.Models
{
    public class RentalRepository : IRentalRepository
    {
        private readonly DeluxeAutoDbContext _carRentalDbContext;

        public RentalRepository(DeluxeAutoDbContext carRentalDbContext)
        {
            _carRentalDbContext = carRentalDbContext;
        }

        private IQueryable<Rental> RentalsWithDetails =>
            _carRentalDbContext.Rentals
                .Include(r => r.RentalDetails!)
                .ThenInclude(d => d.Car);

        public void CreateRental(Rental rental)
        {
            _carRentalDbContext.Rentals.Add(rental);
            _carRentalDbContext.SaveChanges();
        }

        public void CreateRentals(IReadOnlyCollection<Rental> rentals)
        {
            _carRentalDbContext.Rentals.AddRange(rentals);
            _carRentalDbContext.SaveChanges();
        }

        public Rental? GetRentalById(int rentalId) =>
            RentalsWithDetails.FirstOrDefault(r => r.RentalId == rentalId);

        public IEnumerable<Rental> GetRentalsByUser(string userId) =>
            RentalsWithDetails.Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .ToList();

        public IEnumerable<Rental> GetRentalsByStatus(RentalStatus status) =>
            RentalsWithDetails.Where(r => r.Status == status)
                .OrderBy(r => r.CreatedAt)
                .ToList();

        public bool UpdateRental(Rental rental)
        {
            _carRentalDbContext.Rentals.Update(rental);
            try
            {
                _carRentalDbContext.SaveChanges();
                return true;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                foreach (var entry in ex.Entries)
                {
                    entry.Reload();
                }
                return false;
            }
        }
    }
}
