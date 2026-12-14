using OpenQA.Selenium;

namespace DeluxeAuto.UITests.Pages
{
    public class HomePage : BasePage
    {
        private const string RelativeUrl = "/";

        private static readonly By DiscountStep = By.CssSelector(".scale__step");
        private static readonly By DiscountPercent = By.CssSelector(".scale__step .scale__percent");
        private static readonly By SearchForm = By.CssSelector("form.date-search");

        public HomePage(IWebDriver driver) : base(driver)
        {
        }

        public HomePage Open()
        {
            NavigateTo(RelativeUrl);
            WaitVisible(SearchForm);
            return this;
        }

        public int DiscountStepCount => FindAll(DiscountStep).Count;

        public IReadOnlyList<string> DiscountPercentLabels => FindAll(DiscountPercent).Select(e => e.Text.Trim()).ToList();

        public AvailabilityPage SearchFreeCars(DateTime startDate, DateTime endDate, string? carClass = null) =>
            new DateSearchForm(Driver).Submit(startDate, endDate, carClass);
    }
}
