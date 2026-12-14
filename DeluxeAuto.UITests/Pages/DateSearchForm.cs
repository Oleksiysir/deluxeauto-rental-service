using OpenQA.Selenium;

namespace DeluxeAuto.UITests.Pages
{
    public class DateSearchForm : BasePage
    {
        private const string AnyClassValue = "";

        private static readonly By PickupDateInput = By.Id("ds-start");
        private static readonly By ReturnDateInput = By.Id("ds-end");
        private static readonly By CarClassSelect = By.Id("ds-class");
        private static readonly By SubmitButton = By.CssSelector("form.date-search button[type='submit']");

        public DateSearchForm(IWebDriver driver) : base(driver)
        {
        }

        public AvailabilityPage Submit(DateTime startDate, DateTime endDate, string? carClass = null)
        {
            SetDate(PickupDateInput, startDate);
            SetDate(ReturnDateInput, endDate);
            SelectByValue(CarClassSelect, carClass ?? AnyClassValue);
            ClickAndReload(SubmitButton);
            return new AvailabilityPage(Driver);
        }
    }
}
