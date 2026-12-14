using DeluxeAuto.UITests.Infrastructure;
using OpenQA.Selenium;
using System.Globalization;

namespace DeluxeAuto.UITests.Pages
{
    public class CarDetailsPage : BasePage
    {
        private const string TextContentProperty = "textContent";
        private const string ValueProperty = "value";
        private const string DateFormat = "yyyy-MM-dd";

        private static readonly By CarLayout = By.CssSelector(".car-layout");
        private static readonly By PricePerDayValue =
            By.XPath("//div[@id='tab-specs']//dt[normalize-space()='Price per day']/following-sibling::dd");
        private static readonly By CalculatorReady = By.CssSelector("#calc-end, .calc--off");
        private static readonly By PickupDateInput = By.Id("calc-start");
        private static readonly By ReturnDateInput = By.Id("calc-end");
        private static readonly By RentalLengthLabel = By.CssSelector(".price-breakdown > div:first-child dt");
        private static readonly By TotalValue = By.CssSelector(".price-breakdown__total dd");
        private static readonly By DiscountLine = By.CssSelector(".price-breakdown__discount");
        private static readonly By DiscountLabel = By.CssSelector(".price-breakdown__discount dt");
        private static readonly By NextTierHint = By.CssSelector(".calc__hint");
        private static readonly By UnavailableBlock = By.CssSelector(".calc--off");
        private static readonly By AddToCartButton = By.CssSelector(".calc form button[type='submit']");

        public CarDetailsPage(IWebDriver driver) : base(driver)
        {
        }

        public CarDetailsPage WaitUntilOpened()
        {
            WaitVisible(CarLayout);
            return this;
        }

        public CarDetailsPage WaitForCalculator()
        {
            Wait.Until(driver => driver.FindElements(CalculatorReady).Count > 0);
            return this;
        }

        public decimal PricePerDay =>
            MoneyParser.Parse(Driver.FindElement(PricePerDayValue).GetDomProperty(TextContentProperty) ?? string.Empty);

        public DateTime PickupDate =>
            DateTime.ParseExact(WaitVisible(PickupDateInput).GetDomProperty(ValueProperty) ?? string.Empty, DateFormat, CultureInfo.InvariantCulture);

        public CarDetailsPage SetRentalDays(int days)
        {
            SetDate(ReturnDateInput, PickupDate.AddDays(days));
            string expectedLabel = days.DaysLabel();
            Wait.Until(driver => driver.FindElement(RentalLengthLabel).Text.Trim().EndsWith(expectedLabel, StringComparison.Ordinal));
            return this;
        }

        public decimal Total => MoneyParser.Parse(WaitVisible(TotalValue).Text);

        public bool HasDiscountLine => IsPresent(DiscountLine);

        public string DiscountLabelText => WaitVisible(DiscountLabel).Text.Trim();

        public bool HasNextTierHint => IsPresent(NextTierHint);

        public string NextTierHintText => WaitVisible(NextTierHint).Text.Trim();

        public bool IsUnavailableBlockShown => IsPresent(UnavailableBlock);

        public bool HasAddToCartButton => IsPresent(AddToCartButton);

        public CartPage AddToCart()
        {
            ClickAndReload(AddToCartButton);
            return new CartPage(Driver).WaitUntilOpened();
        }
    }
}
