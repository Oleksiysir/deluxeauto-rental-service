using DeluxeAuto.Models;
using DeluxeAuto.Services;
using DeluxeAuto.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DeluxeAuto.Controllers
{
    [Authorize]
    public class RentalController : Controller
    {
        private readonly IRentalService _rentalService;
        private readonly IRentalRepository _rentalRepository;
        private readonly IBookingCart _bookingCart;
        private readonly IPricingService _pricingService;

        public RentalController(IRentalService rentalService, IRentalRepository rentalRepository,
            IBookingCart bookingCart, IPricingService pricingService)
        {
            _rentalService = rentalService;
            _rentalRepository = rentalRepository;
            _bookingCart = bookingCart;
            _pricingService = pricingService;
        }

        private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

        private BookingCartViewModel LoadCart()
        {
            var items = _bookingCart.GetBookingCartItems();
            _bookingCart.BookingCartItems = items;
            return BookingCartViewModel.Create(items, _pricingService);
        }

        public IActionResult Checkout()
        {
            var cart = LoadCart();
            if (cart.ItemCount == 0)
                return RedirectToAction("Index", "BookingCart");

            return View(new RentalCheckoutViewModel
            {
                Rental = new Rental { Email = User.Identity?.Name ?? string.Empty },
                Cart = cart
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Checkout([Bind(Prefix = "Rental")] Rental rental)
        {
            var cart = LoadCart();

            if (ModelState.IsValid)
            {
                var result = _rentalService.PlaceRental(rental, _bookingCart.BookingCartItems, CurrentUserId);

                if (result.Succeeded)
                {
                    _bookingCart.ClearCart();
                    TempData["RentalIds"] = string.Join(",", result.Rentals.Select(r => r.RentalId));
                    return RedirectToAction("CheckoutComplete");
                }

                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error);
            }

            this.NotifyError("The booking was not placed. Please fix the problems shown on the form.");

            return View(new RentalCheckoutViewModel { Rental = rental, Cart = cart });
        }

        public IActionResult CheckoutComplete()
        {
            ViewBag.RentalIds = (TempData["RentalIds"] as string)?.Split(',') ?? Array.Empty<string>();
            ViewBag.CheckoutCompleteMessage = "Your booking is placed and is being checked automatically. The status updates in My rentals within a few seconds.";
            return View();
        }

        public IActionResult MyRentals()
        {
            var rentals = _rentalRepository.GetRentalsByUser(CurrentUserId!)
                .Select(r => new RentalListItem(r, _rentalService.CanUserCancel(r), _rentalService.CanPickUp(r),
                    _rentalService.CanReturn(r), _rentalService.GetOverdue(r)))
                .ToList();

            return View(new RentalListViewModel(rentals));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Cancel(int id)
        {
            var result = _rentalService.CancelByUser(id, CurrentUserId!);

            if (result.Succeeded)
                this.NotifySuccess($"Rental #{id} has been cancelled.");
            else
                this.NotifyError(result.Errors);

            return RedirectToAction("MyRentals");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult PickUp(int id)
        {
            var result = _rentalService.PickUp(id, CurrentUserId!);

            if (result.Succeeded)
                this.NotifySuccess($"Rental #{id} is active. Have a good trip!");
            else
                this.NotifyError(result.Errors);

            return RedirectToAction("MyRentals");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Return(int id)
        {
            var result = _rentalService.Return(id, CurrentUserId!);

            if (!result.Succeeded)
            {
                this.NotifyError(result.Errors);
            }
            else
            {
                var rental = _rentalRepository.GetRentalById(id)!;
                if (rental.LateFee > 0)
                    this.NotifyWarning($"Rental #{id} is completed. The car was returned late: late return fee {rental.LateFee.ToMoney()}.");
                else
                    this.NotifySuccess($"Rental #{id} is completed. Thank you!");
            }

            return RedirectToAction("MyRentals");
        }
    }
}
