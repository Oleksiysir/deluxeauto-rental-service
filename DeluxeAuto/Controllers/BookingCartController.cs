using DeluxeAuto.Models;
using DeluxeAuto.Services;
using DeluxeAuto.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace DeluxeAuto.Controllers
{
    public class BookingCartController : Controller
    {
        private readonly ICarRepository _carRepository;
        private readonly IBookingCart _bookingCart;
        private readonly IPricingService _pricingService;
        private readonly IRentalService _rentalService;

        public BookingCartController(ICarRepository carRepository, IBookingCart bookingCart,
            IPricingService pricingService, IRentalService rentalService)
        {
            _carRepository = carRepository;
            _bookingCart = bookingCart;
            _pricingService = pricingService;
            _rentalService = rentalService;
        }

        public ViewResult Index()
        {
            var items = _bookingCart.GetBookingCartItems();
            _bookingCart.BookingCartItems = items;

            return View(BookingCartViewModel.Create(items, _pricingService));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(int carId, DateTime startDate, DateTime endDate)
        {
            var car = _carRepository.GetCarById(carId);
            if (car == null)
                return NotFound();

            var result = _rentalService.ValidateBooking(car, startDate, endDate);

            if (result.Succeeded && _bookingCart.GetBookingCartItems().Count >= RentalRules.MaxCarsPerRental)
                result.Errors.Add($"A single rental can include at most {RentalRules.MaxCarsPerRental} cars.");

            if (result.Succeeded)
                result = _bookingCart.AddToCart(car, startDate, endDate);

            if (!result.Succeeded)
            {
                this.NotifyError(result.Errors);
                return RedirectToAction("Details", "Car", new { id = carId });
            }

            this.NotifySuccess($"{car.DisplayName} was added to your cart for {startDate.ToDisplayDate()} – {endDate.ToDisplayDate()}.");
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public RedirectToActionResult Remove(int id)
        {
            _bookingCart.RemoveFromCart(id);
            this.NotifyInfo("The car was removed from your cart.");
            return RedirectToAction("Index");
        }
    }
}
