using DeluxeAuto.UITests.Infrastructure;
using OpenQA.Selenium;

namespace DeluxeAuto.UITests.Pages
{
    public class AvailabilityPage : BasePage
    {
        private const string RelativeUrl = "/Availability";

        private static readonly By ResultCard = By.CssSelector(".car-card");
        private static readonly By CarName = By.CssSelector(".car-card__title a");
        private static readonly By CarClass = By.CssSelector(".plate");
        private static readonly By TotalPrice = By.CssSelector(".price__value");
        private static readonly By DiscountTag = By.CssSelector(".discount-tag");
        private static readonly By AddToCartButton = By.CssSelector("form button[type='submit']");
        private static readonly By ResultsSummary = By.CssSelector(".results-summary");
        private static readonly By DateErrors = By.CssSelector(".alert-danger li");
        private static readonly By EmptyState = By.CssSelector(".empty-state");

        public AvailabilityPage(IWebDriver driver) : base(driver)
        {
        }

        public AvailabilityPage Open()
        {
            NavigateTo(RelativeUrl);
            WaitVisible(EmptyState);
            return this;
        }

        public AvailabilityPage Search(DateTime startDate, DateTime endDate, string? carClass = null) =>
            new DateSearchForm(Driver).Submit(startDate, endDate, carClass);

        public bool HasResultsSummary => IsPresent(ResultsSummary);

        public IReadOnlyList<string> DateErrorMessages => FindAll(DateErrors).Select(e => e.Text.Trim()).ToList();

        public IReadOnlyList<string> CarNames => Cards.Select(card => card.FindElement(CarName).Text.Trim()).ToList();

        public IReadOnlyList<string> CarClasses => Cards.Select(card => card.FindElement(CarClass).Text.Trim()).ToList();

        public IReadOnlyList<decimal> TotalPrices =>
            Cards.Select(card => MoneyParser.Parse(card.FindElement(TotalPrice).Text)).ToList();

        public int DiscountTagCount => Cards.Count(card => card.FindElements(DiscountTag).Count > 0);

        public CartPage AddToCart(int index)
        {
            AddCardToCart(Cards.ElementAt(index));
            return new CartPage(Driver).WaitUntilOpened();
        }

        public CartPage AddToCart(string carName)
        {
            AddCardToCart(CardOf(carName));
            return new CartPage(Driver).WaitUntilOpened();
        }

        public CarDetailsPage AddToCartExpectingRejection(int index)
        {
            AddCardToCart(Cards.ElementAt(index));
            return new CarDetailsPage(Driver).WaitUntilOpened();
        }

        public CarDetailsPage AddToCartExpectingRejection(string carName)
        {
            AddCardToCart(CardOf(carName));
            return new CarDetailsPage(Driver).WaitUntilOpened();
        }

        private IReadOnlyCollection<IWebElement> Cards => FindAll(ResultCard);

        private IWebElement CardOf(string carName) =>
            Cards.First(card => card.FindElement(CarName).Text.Trim() == carName);

        private void AddCardToCart(IWebElement card)
        {
            ClickAndReload(card.FindElement(AddToCartButton));
        }
    }
}
