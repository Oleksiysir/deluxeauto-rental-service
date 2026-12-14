using DeluxeAuto.UITests.Infrastructure;
using DeluxeAuto.UITests.Pages;
using OpenQA.Selenium;

namespace DeluxeAuto.UITests.Steps
{
    public record BookingResult(int RentalId, string CarName, decimal CartTotal);

    public class CustomerSteps
    {
        private readonly IWebDriver _driver;

        public CustomerSteps(IWebDriver driver)
        {
            _driver = driver;
        }

        public HomePage RegisterNewCustomer() =>
            new RegisterPage(_driver).Open().Register(UiTestData.NewCustomerEmail(), UiTestData.CustomerPassword);

        public AvailabilityPage SearchFreeCars(DateTime startDate, DateTime endDate) =>
            new AvailabilityPage(_driver).Open().Search(startDate, endDate);

        public CartPage AddFirstFreeCarToCart(DateTime startDate, DateTime endDate) =>
            SearchFreeCars(startDate, endDate).AddToCart(0);

        public BookingResult BookCar(DateTime startDate, DateTime endDate, DriverProfile driver, string? carName = null)
        {
            var availability = SearchFreeCars(startDate, endDate);
            string chosenCar = carName ?? availability.CarNames.First();
            var cart = availability.AddToCart(chosenCar);
            decimal cartTotal = cart.Total;
            var complete = cart.ProceedToCheckout().FillDriver(driver).PlaceBooking();
            return new BookingResult(complete.RentalId, chosenCar, cartTotal);
        }
    }
}
