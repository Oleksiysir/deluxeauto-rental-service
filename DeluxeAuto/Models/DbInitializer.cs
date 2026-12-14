using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DeluxeAuto.Models
{
    public static class DbInitializer
    {
        public const string DemoEmail = "demo@deluxeauto.local";
        public const string DemoPassword = "Demo123!";

        public static void Seed(IApplicationBuilder applicationBuilder)
        {
            using var scope = applicationBuilder.ApplicationServices.CreateScope();
            var services = scope.ServiceProvider;
            var context = services.GetRequiredService<DeluxeAutoDbContext>();

            if (context.Database.GetMigrations().Any())
                context.Database.Migrate();
            else
                context.Database.EnsureCreated();

            var classes = context.CarClasses.AsEnumerable()
                .GroupBy(c => c.Name)
                .ToDictionary(g => g.Key, g => g.OrderBy(c => c.CarClassId).First());

            CarClass ClassFor(string name)
            {
                if (!classes.TryGetValue(name, out var carClass))
                {
                    carClass = DefaultCarClasses().Single(c => c.Name == name);
                    context.CarClasses.Add(carClass);
                    classes[name] = carClass;
                }
                return carClass;
            }

            if (classes.Count == 0)
            {
                foreach (var carClass in DefaultCarClasses())
                {
                    ClassFor(carClass.Name);
                }
            }

            if (!context.Cars.Any())
            {
                context.Cars.AddRange(
                    CreateCar("Renault", "Logan", 2021, Transmission.Manual, FuelType.Petrol, 5, 900, 5000, ClassFor("Economy"), "logan",
                        "A simple, economical sedan for the city",
                        "A reliable sedan with a large 510 L trunk and fuel consumption of about 6.5 L per 100 km. A good choice for city driving and short intercity trips."),
                    CreateCar("Skoda", "Fabia", 2020, Transmission.Manual, FuelType.Petrol, 5, 950, 5000, ClassFor("Economy"), "fabia",
                        "A compact hatchback that is easy to park",
                        "A small and agile hatchback. It is currently in for scheduled maintenance and cannot be booked.",
                        available: false),
                    CreateCar("Hyundai", "Accent", 2022, Transmission.Automatic, FuelType.Petrol, 5, 1100, 6000, ClassFor("Economy"), "accent",
                        "Economy class with an automatic gearbox",
                        "The most affordable automatic in our fleet. Air conditioning and a multimedia system with CarPlay and Android Auto.",
                        featured: true),
                    CreateCar("Toyota", "Corolla", 2022, Transmission.Automatic, FuelType.Hybrid, 5, 1400, 8000, ClassFor("Comfort"), "corolla",
                        "Hybrid: quiet and economical",
                        "Hybrid powertrain with city fuel consumption of about 4.5 L per 100 km. Adaptive cruise control and a rear-view camera.",
                        featured: true),
                    CreateCar("Skoda", "Octavia", 2021, Transmission.Automatic, FuelType.Diesel, 5, 1500, 8000, ClassFor("Comfort"), "octavia",
                        "A roomy liftback for long trips",
                        "A huge 600 L trunk and an economical diesel engine. Great for family trips and long routes."),
                    CreateCar("Kia", "Ceed", 2023, Transmission.Automatic, FuelType.Petrol, 5, 1450, 8000, ClassFor("Comfort"), "ceed",
                        "A fresh hatchback with rich equipment",
                        "Heated seats and steering wheel, climate control, parking sensors. One of the newest cars in the fleet."),
                    CreateCar("BMW", "5 Series", 2022, Transmission.Automatic, FuelType.Petrol, 5, 3800, 30000, ClassFor("Business"), "bmw5",
                        "A business sedan for important trips",
                        "All-wheel drive, leather interior, head-up display. Driver must be 25+ with at least 5 years of experience.",
                        minAge: 25, minExp: 5, featured: true),
                    CreateCar("Mercedes-Benz", "E-Class", 2021, Transmission.Automatic, FuelType.Diesel, 5, 3900, 30000, ClassFor("Business"), "eclass",
                        "Executive-level comfort",
                        "Air suspension, massage seats, multi-contour seats. Driver must be 25+ with at least 5 years of experience.",
                        minAge: 25, minExp: 5),
                    CreateCar("Toyota", "RAV4", 2022, Transmission.Automatic, FuelType.Hybrid, 5, 2200, 12000, ClassFor("SUV"), "rav4",
                        "A hybrid crossover with all-wheel drive",
                        "All-wheel drive and 200 mm ground clearance: confident on the highway and on gravel. Driver must be 23+ with at least 3 years of experience.",
                        minAge: 23, minExp: 3, featured: true),
                    CreateCar("Mitsubishi", "Pajero Sport", 2020, Transmission.Automatic, FuelType.Diesel, 7, 2100, 12000, ClassFor("SUV"), "pajero",
                        "A body-on-frame SUV with 7 seats",
                        "Low-range gearbox, rear differential lock, third row of seats. Driver must be 23+ with at least 3 years of experience.",
                        minAge: 23, minExp: 3),
                    CreateCar("Volkswagen", "Caravelle", 2020, Transmission.Manual, FuelType.Diesel, 9, 2600, 15000, ClassFor("Minivan"), "caravelle",
                        "9 seats for a big group",
                        "A minibus for travelling with a large group or lots of luggage. Driver must be 25+ with at least 3 years of experience.",
                        minAge: 25, minExp: 3),
                    CreateCar("Mercedes-Benz", "Vito", 2021, Transmission.Automatic, FuelType.Diesel, 8, 2800, 15000, ClassFor("Minivan"), "vito",
                        "A comfortable 8-seat minivan",
                        "Sliding doors on both sides and passenger climate control. Driver must be 25+ with at least 3 years of experience.",
                        minAge: 25, minExp: 3)
                );
            }

            context.SaveChanges();

            SeedDemoUser(services);
        }

        private static void SeedDemoUser(IServiceProvider services)
        {
            var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

            if (userManager.FindByEmailAsync(DemoEmail).GetAwaiter().GetResult() == null)
            {
                var demo = new IdentityUser { UserName = DemoEmail, Email = DemoEmail, EmailConfirmed = true };
                userManager.CreateAsync(demo, DemoPassword).GetAwaiter().GetResult();
            }
        }

        private static Car CreateCar(string brand, string model, int year, Transmission transmission, FuelType fuel, int seats,
            decimal pricePerDay, decimal deposit, CarClass carClass, string image, string shortDescription, string longDescription,
            int minAge = 21, int minExp = 2, bool featured = false, bool available = true)
        {
            return new Car
            {
                Brand = brand,
                Model = model,
                Year = year,
                Transmission = transmission,
                FuelType = fuel,
                Seats = seats,
                PricePerDay = pricePerDay,
                Deposit = deposit,
                CarClass = carClass,
                ShortDescription = shortDescription,
                LongDescription = longDescription,
                MinDriverAge = minAge,
                MinExperienceYears = minExp,
                IsFeatured = featured,
                IsAvailable = available,
                ImageUrl = $"images/cars/{image}.svg",
                ImageThumbnailUrl = $"images/cars/{image}.svg"
            };
        }

        private static CarClass[] DefaultCarClasses() => new[]
        {
            new CarClass { Name = "Economy", Description = "Affordable cars for the city" },
            new CarClass { Name = "Comfort", Description = "Modern mid-size cars" },
            new CarClass { Name = "Business", Description = "Executive sedans" },
            new CarClass { Name = "SUV", Description = "Crossovers and off-road vehicles" },
            new CarClass { Name = "Minivan", Description = "For big groups and lots of luggage" }
        };
    }
}
