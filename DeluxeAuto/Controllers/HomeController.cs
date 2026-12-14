using DeluxeAuto.Models;
using DeluxeAuto.Services;
using DeluxeAuto.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace DeluxeAuto.Controllers
{
    public class HomeController : Controller
    {
        public const int PopularCount = 5;
        public const int PopularDays = 30;

        private readonly ICarRepository _carRepository;
        private readonly ICarClassRepository _carClassRepository;
        private readonly IDateTimeProvider _clock;

        public HomeController(ICarRepository carRepository, ICarClassRepository carClassRepository, IDateTimeProvider clock)
        {
            _carRepository = carRepository;
            _carClassRepository = carClassRepository;
            _clock = clock;
        }

        public ViewResult Index()
        {
            var today = _clock.Today;
            var classes = _carClassRepository.AllCarClasses.ToList();
            var cars = _carRepository.AllCars.ToList();

            var popular = _carRepository.GetPopularCars(PopularCount, today.AddDays(-PopularDays)).ToList();
            foreach (var car in _carRepository.FeaturedCars.OrderBy(c => c.PricePerDay))
            {
                if (popular.Count >= PopularCount) break;
                if (popular.All(p => p.Car.CarId != car.CarId))
                    popular.Add(new PopularCar(car, 0));
            }

            var tiles = classes.Select(cls =>
            {
                var free = cars.Where(c => c.CarClassId == cls.CarClassId && c.IsAvailable).ToList();
                return new ClassTile(cls, free.Count, free.Count > 0 ? free.Min(c => c.PricePerDay) : null);
            }).ToList();

            var search = new DateSearchForm(today.AddDays(1), today.AddDays(4), null, classes.Select(c => c.Name).ToList());

            return View(new HomeViewModel(search, popular, tiles, RentalRules.GetDiscountSteps()));
        }

        public IActionResult Error() => ErrorPage(500);

        public IActionResult HttpStatus(int code) => ErrorPage(code);

        private IActionResult ErrorPage(int code)
        {
            var requestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
            return View("Error", ErrorViewModel.For(code, requestId));
        }
    }
}
