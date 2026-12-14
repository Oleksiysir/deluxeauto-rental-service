using DeluxeAuto.Models;

namespace DeluxeAuto.UnitTests.Infrastructure
{
    public static class CartItemFactory
    {
        public static BookingCartItem Create(Car car, DateTime startDate, DateTime endDate) => new()
        {
            CarId = car.CarId,
            Car = car,
            StartDate = startDate,
            EndDate = endDate
        };

        public static List<BookingCartItem> CreateForCars(int count, DateTime startDate, DateTime endDate) =>
            Enumerable.Range(1, count)
                .Select(id => Create(new CarBuilder().WithId(id).Build(), startDate, endDate))
                .ToList();
    }
}
