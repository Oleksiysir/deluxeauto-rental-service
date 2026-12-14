using DeluxeAuto.Models;
using DeluxeAuto.Services;
using DeluxeAuto.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace DeluxeAuto.Controllers
{
    public class AvailabilityController : Controller
    {
        private readonly ICarRepository _carRepository;
        private readonly ICarClassRepository _carClassRepository;
        private readonly IAvailabilityService _availabilityService;
        private readonly IRentalService _rentalService;
        private readonly IPricingService _pricingService;
        private readonly IDateTimeProvider _clock;

        public AvailabilityController(ICarRepository carRepository, ICarClassRepository carClassRepository, IAvailabilityService availabilityService,
            IRentalService rentalService, IPricingService pricingService, IDateTimeProvider clock)
        {
            _carRepository = carRepository;
            _carClassRepository = carClassRepository;
            _availabilityService = availabilityService;
            _rentalService = rentalService;
            _pricingService = pricingService;
            _clock = clock;
        }

        public IActionResult Index(DateTime? startDate, DateTime? endDate, string? carClass = null)
        {
            var defaultStart = (startDate ?? _clock.Today.AddDays(1)).Date;
            var model = new AvailabilityViewModel
            {
                StartDate = defaultStart,
                EndDate = (endDate ?? defaultStart.AddDays(3)).Date,
                CarClass = string.IsNullOrWhiteSpace(carClass) ? null : carClass,
                ClassNames = _carClassRepository.AllCarClasses.Select(c => c.Name).ToList()
            };

            if (startDate is null || endDate is null)
            {
                return View(model);
            }

            model.Searched = true;

            var validation = _rentalService.ValidateDates(model.StartDate, model.EndDate);
            if (!validation.Succeeded)
            {
                model.Errors.AddRange(validation.Errors);
                return View(model);
            }

            var available = new List<AvailableCar>();
            var cars = _carRepository.AllCars.AsEnumerable();
            if (model.CarClass != null)
                cars = cars.Where(c => c.CarClass.Name == model.CarClass);

            foreach (var car in cars)
            {
                if (!car.IsAvailable) continue;

                if (_availabilityService.IsCarAvailable(car.CarId, model.StartDate, model.EndDate))
                {
                    var quote = _pricingService.Calculate(car, model.StartDate, model.EndDate);
                    available.Add(new AvailableCar(car, quote, model.StartDate, model.EndDate));
                }
                else
                {
                    model.BookedCount++;
                }
            }

            model.Available = available.OrderBy(a => a.Quote.Total).ToList();
            return View(model);
        }
    }
}
