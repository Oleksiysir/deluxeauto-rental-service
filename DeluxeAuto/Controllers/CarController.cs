using DeluxeAuto.Models;
using DeluxeAuto.Services;
using DeluxeAuto.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace DeluxeAuto.Controllers
{
    public class CarController : Controller
    {
        private readonly ICarRepository _carRepository;
        private readonly ICarClassRepository _carClassRepository;

        private readonly IAvailabilityService _availabilityService;
        private readonly IDateTimeProvider _clock;

        public CarController(ICarRepository carRepository, ICarClassRepository carClassRepository,
            IAvailabilityService availabilityService, IDateTimeProvider clock)
        {
            _carRepository = carRepository;
            _carClassRepository = carClassRepository;
            _availabilityService = availabilityService;
            _clock = clock;
        }

        public ViewResult List(string? carClass, Transmission? transmission = null, FuelType? fuel = null,
            int? minSeats = null, string? sort = null, string? view = null)
        {
            var allCars = _carRepository.AllCars.ToList();

            var classes = _carClassRepository.AllCarClasses
                .Select(c => new ClassFilterItem(c.Name, allCars.Count(car => car.CarClassId == c.CarClassId)))
                .ToList();

            IEnumerable<Car> cars = allCars;
            string title = "All cars";

            if (!string.IsNullOrEmpty(carClass))
            {
                cars = cars.Where(c => c.CarClass.Name == carClass);
                title = carClass;
            }

            if (transmission.HasValue)
                cars = cars.Where(c => c.Transmission == transmission.Value);

            if (fuel.HasValue)
                cars = cars.Where(c => c.FuelType == fuel.Value);

            if (minSeats.HasValue)
                cars = cars.Where(c => c.Seats >= minSeats.Value);

            cars = sort switch
            {
                "price" => cars.OrderBy(c => c.PricePerDay),
                "price_desc" => cars.OrderByDescending(c => c.PricePerDay),
                "year" => cars.OrderByDescending(c => c.Year),

                _ => cars.OrderByDescending(c => c.IsAvailable).ThenBy(c => c.CarClassId).ThenBy(c => c.PricePerDay)
            };

            return View(new CarListViewModel
            {
                Cars = cars.ToList(),
                Title = title,
                SelectedClass = string.IsNullOrEmpty(carClass) ? null : carClass,
                Transmission = transmission,
                Fuel = fuel,
                MinSeats = minSeats,
                Sort = sort,
                View = view == "grid" ? "grid" : "list",
                Classes = classes,
                TotalCount = allCars.Count
            });
        }

        public IActionResult Details(int id)
        {
            var car = _carRepository.GetCarById(id);
            if (car == null)
                return NotFound();

            var busy = _availabilityService.GetBusyPeriods(id, _clock.Today);
            return View(new CarDetailsViewModel(car, busy, _clock.Today));
        }
    }
}
