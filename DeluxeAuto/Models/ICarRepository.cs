namespace DeluxeAuto.Models
{
    public interface ICarRepository
    {
        IEnumerable<Car> AllCars { get; }
        IEnumerable<Car> FeaturedCars { get; }
        Car? GetCarById(int carId);
        IEnumerable<Car> SearchCars(string searchQuery);

        IEnumerable<PopularCar> GetPopularCars(int count, DateTime since);
    }
}
