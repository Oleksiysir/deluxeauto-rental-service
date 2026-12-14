using Microsoft.EntityFrameworkCore;

namespace DeluxeAuto.Models
{
    public class CarRepository : ICarRepository
    {
        private readonly DeluxeAutoDbContext _carRentalDbContext;

        public CarRepository(DeluxeAutoDbContext carRentalDbContext)
        {
            _carRentalDbContext = carRentalDbContext;
        }

        public IEnumerable<Car> AllCars => _carRentalDbContext.Cars.Include(c => c.CarClass);

        public IEnumerable<Car> FeaturedCars =>
            _carRentalDbContext.Cars.Include(c => c.CarClass).Where(c => c.IsFeatured && c.IsAvailable);

        public Car? GetCarById(int carId) =>
            _carRentalDbContext.Cars.Include(c => c.CarClass).FirstOrDefault(c => c.CarId == carId);

        public IEnumerable<PopularCar> GetPopularCars(int count, DateTime since)
        {
            var counts = _carRentalDbContext.RentalDetails
                .Where(d => d.Rental.CreatedAt >= since && d.Rental.Status != RentalStatus.Cancelled && d.Rental.Status != RentalStatus.Rejected)
                .GroupBy(d => d.CarId)
                .Select(g => new { CarId = g.Key, Bookings = g.Count() })
                .ToList();

            var ids = counts.Select(c => c.CarId).ToList();
            var cars = _carRentalDbContext.Cars
                .Include(c => c.CarClass)
                .Where(c => ids.Contains(c.CarId) && c.IsAvailable)
                .ToList();

            return counts
                .Join(cars, c => c.CarId, car => car.CarId, (c, car) => new PopularCar(car, c.Bookings))
                .OrderByDescending(p => p.Bookings)
                .ThenBy(p => p.Car.PricePerDay)
                .Take(count)
                .ToList();
        }

        public IEnumerable<Car> SearchCars(string searchQuery)
        {
            string escaped = searchQuery.Trim()
                .Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
            string pattern = $"%{escaped}%";

            return _carRentalDbContext.Cars
                .Include(c => c.CarClass)
                .Where(c => EF.Functions.Like(c.Brand, pattern, "\\")
                            || EF.Functions.Like(c.Model, pattern, "\\")
                            || EF.Functions.Like(c.Brand + " " + c.Model, pattern, "\\"));
        }
    }
}
