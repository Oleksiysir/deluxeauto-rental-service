using DeluxeAuto.UITests.Infrastructure;
using OpenQA.Selenium;

namespace DeluxeAuto.UITests.Pages
{
    public class CartPage : BasePage
    {
        private const string RelativeUrl = "/BookingCart";

        private static readonly By CartLine = By.CssSelector(".cart-line");
        private static readonly By CarName = By.CssSelector(".cart-line .car-card__title a");
        private static readonly By RemoveButton = By.CssSelector(".cart-line form button[type='submit']");
        private static readonly By TotalValue = By.CssSelector(".summary__total dd");
        private static readonly By EmptyState = By.CssSelector(".empty-state");
        private static readonly By CheckoutLink = By.CssSelector(".summary a[href*='Checkout']");

        public CartPage(IWebDriver driver) : base(driver)
        {
        }

        public CartPage Open()
        {
            NavigateTo(RelativeUrl);
            return WaitUntilOpened();
        }

        public CartPage WaitUntilOpened()
        {
            WaitForUrl(RelativeUrl);
            WaitForPageLoad();
            return this;
        }

        public int LineCount => FindAll(CartLine).Count;

        public bool IsEmpty => IsPresent(EmptyState);

        public IReadOnlyList<string> CarNames => FindAll(CarName).Select(e => e.Text.Trim()).ToList();

        public decimal Total => MoneyParser.Parse(WaitVisible(TotalValue).Text);

        public CartPage RemoveLine(int index)
        {
            ClickAndReload(FindAll(RemoveButton).ElementAt(index));
            return this;
        }

        public CheckoutPage ProceedToCheckout()
        {
            ClickAndReload(CheckoutLink);
            return new CheckoutPage(Driver).WaitUntilOpened();
        }

        public LoginPage ProceedToCheckoutAsGuest()
        {
            ClickAndReload(CheckoutLink);
            return new LoginPage(Driver).WaitUntilOpened();
        }
    }
}
