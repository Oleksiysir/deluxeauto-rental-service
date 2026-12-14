using OpenQA.Selenium;

namespace DeluxeAuto.UITests.Pages
{
    public class CheckoutCompletePage : BasePage
    {
        private const string RelativeUrl = "/Rental/CheckoutComplete";

        private static readonly By RentalNumber = By.CssSelector(".complete__number");
        private static readonly By MyRentalsLink = By.CssSelector(".complete a.btn");

        public CheckoutCompletePage(IWebDriver driver) : base(driver)
        {
        }

        public CheckoutCompletePage WaitUntilOpened()
        {
            WaitForUrl(RelativeUrl);
            WaitVisible(RentalNumber);
            return this;
        }

        public int RentalId => int.Parse(new string(WaitVisible(RentalNumber).Text.Where(char.IsDigit).ToArray()));

        public MyRentalsPage GoToMyRentals()
        {
            ClickAndReload(MyRentalsLink);
            return new MyRentalsPage(Driver);
        }
    }
}
