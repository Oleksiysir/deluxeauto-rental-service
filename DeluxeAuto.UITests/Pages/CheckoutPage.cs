using DeluxeAuto.UITests.Infrastructure;
using OpenQA.Selenium;

namespace DeluxeAuto.UITests.Pages
{
    public class CheckoutPage : BasePage
    {
        private const string RelativeUrl = "/Rental/Checkout";

        private static readonly By LastNameInput = By.Id("Rental_LastName");
        private static readonly By FirstNameInput = By.Id("Rental_FirstName");
        private static readonly By BirthDateInput = By.Id("Rental_BirthDate");
        private static readonly By LicenseNumberInput = By.Id("Rental_DriverLicenseNumber");
        private static readonly By LicenseIssueDateInput = By.Id("Rental_LicenseIssueDate");
        private static readonly By PhoneInput = By.Id("Rental_PhoneNumber");
        private static readonly By SubmitButton = By.CssSelector("form[action*='Checkout'] button[type='submit']");
        private static readonly By ValidationErrors = By.CssSelector(".validation-summary-errors li");
        private static readonly By SummaryTotal = By.CssSelector(".summary__total dd");

        public CheckoutPage(IWebDriver driver) : base(driver)
        {
        }

        public CheckoutPage WaitUntilOpened()
        {
            WaitForUrl(RelativeUrl);
            WaitVisible(LastNameInput);
            return this;
        }

        public CheckoutPage FillDriver(DriverProfile driver)
        {
            Type(LastNameInput, driver.LastName);
            Type(FirstNameInput, driver.FirstName);
            SetDate(BirthDateInput, driver.BirthDate);
            Type(LicenseNumberInput, driver.LicenseNumber);
            SetDate(LicenseIssueDateInput, driver.LicenseIssueDate);
            Type(PhoneInput, driver.Phone);
            return this;
        }

        public CheckoutCompletePage PlaceBooking()
        {
            Submit();
            return new CheckoutCompletePage(Driver).WaitUntilOpened();
        }

        public CheckoutPage PlaceBookingExpectingErrors()
        {
            Submit();
            return WaitUntilOpened();
        }

        public IReadOnlyList<string> ValidationErrorMessages => FindAll(ValidationErrors).Select(e => e.Text.Trim()).ToList();

        public decimal Total => MoneyParser.Parse(WaitVisible(SummaryTotal).Text);

        private void Submit()
        {
            ClickAndReload(SubmitButton);
        }
    }
}
