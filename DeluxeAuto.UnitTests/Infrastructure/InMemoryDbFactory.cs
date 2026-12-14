using DeluxeAuto.Models;
using Microsoft.EntityFrameworkCore;

namespace DeluxeAuto.UnitTests.Infrastructure
{
    public static class InMemoryDbFactory
    {
        public static DeluxeAutoDbContext Create()
        {
            var options = new DbContextOptionsBuilder<DeluxeAutoDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new DeluxeAutoDbContext(options);
        }

        public static void AddCars(this DeluxeAutoDbContext context, params Car[] cars)
        {
            foreach (var car in cars)
            {
                var trackedClass = context.CarClasses.Local.FirstOrDefault(c => c.CarClassId == car.CarClassId);
                if (trackedClass is not null)
                {
                    car.CarClass = trackedClass;
                }
                context.Cars.Add(car);
            }
            context.SaveChanges();
        }

        public static int AddRental(this DeluxeAutoDbContext context, int carId, DateTime startDate, DateTime endDate,
            RentalStatus status)
        {
            var rental = new RentalBuilder()
                .WithId(0)
                .WithStatus(status)
                .WithLine(carId, startDate, endDate)
                .Build();
            context.Rentals.Add(rental);
            context.SaveChanges();
            return rental.RentalId;
        }
    }
}
