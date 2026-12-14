using DeluxeAuto.UITests.Infrastructure;
using OpenQA.Selenium;

namespace DeluxeAuto.UITests.Pages
{
    public class MyRentalsPage : BasePage
    {
        private const string RelativeUrl = "/Rental/MyRentals";
        private const string RentalCardTemplate =
            "//article[contains(@class,'rental-card')][.//h2[starts-with(normalize-space(.), 'Rental #{0} ')]]";

        private static readonly By RentalCard = By.CssSelector(".rental-card");
        private static readonly By Status = By.CssSelector(".status");
        private static readonly By Note = By.CssSelector(".rental-note");
        private static readonly By RentalTotal = By.CssSelector(".rental-card__totals > div:first-child dd");
        private static readonly By LateFeeRow = By.CssSelector(".rental-card__totals .text-danger");
        private static readonly By ReturnedOnRow = By.XPath(".//dt[normalize-space()='Returned on']");
        private static readonly By PickUpButton = By.CssSelector("form[action*='/PickUp/'] button");
        private static readonly By ReturnButton = By.CssSelector("form[action*='/Return/'] button");
        private static readonly By CancelButton = By.CssSelector("form[action*='/Cancel/'] button");
        private static readonly By EmptyState = By.CssSelector(".empty-state");
        private static readonly By PageContent = By.CssSelector("main");

        public MyRentalsPage(IWebDriver driver) : base(driver)
        {
        }

        public MyRentalsPage Open()
        {
            NavigateTo(RelativeUrl);
            WaitVisible(PageContent);
            return this;
        }

        public bool IsEmpty => IsPresent(EmptyState);

        public int RentalCount => FindAll(RentalCard).Count;

        public string StatusOf(int rentalId) => CardOf(rentalId).FindElement(Status).Text.Trim();

        public string NoteOf(int rentalId) => CardOf(rentalId).FindElement(Note).Text.Trim();

        public decimal RentalTotalOf(int rentalId) => MoneyParser.Parse(CardOf(rentalId).FindElement(RentalTotal).Text);

        public bool HasLateFee(int rentalId) => CardOf(rentalId).FindElements(LateFeeRow).Count > 0;

        public bool HasReturnDate(int rentalId) => CardOf(rentalId).FindElements(ReturnedOnRow).Count > 0;

        public bool CanPickUp(int rentalId) => CardOf(rentalId).FindElements(PickUpButton).Count > 0;

        public bool CanReturn(int rentalId) => CardOf(rentalId).FindElements(ReturnButton).Count > 0;

        public bool CanCancel(int rentalId) => CardOf(rentalId).FindElements(CancelButton).Count > 0;

        public MyRentalsPage WaitForStatus(int rentalId, string expectedStatus)
        {
            var wait = CreateWait(TestSettings.ProcessingTimeout);
            wait.PollingInterval = TestSettings.PollingInterval;
            wait.Until(driver =>
            {
                driver.Navigate().Refresh();
                WaitForPageLoad();
                return StatusOf(rentalId) == expectedStatus;
            });
            return this;
        }

        public MyRentalsPage PickUp(int rentalId) => SubmitAction(rentalId, PickUpButton, false);

        public MyRentalsPage Return(int rentalId) => SubmitAction(rentalId, ReturnButton, false);

        public MyRentalsPage Cancel(int rentalId) => SubmitAction(rentalId, CancelButton, true);

        private IWebElement CardOf(int rentalId) =>
            WaitVisible(By.XPath(string.Format(RentalCardTemplate, rentalId)));

        private MyRentalsPage SubmitAction(int rentalId, By button, bool confirm)
        {
            var element = CardOf(rentalId).FindElement(button);
            Click(element);
            if (confirm)
            {
                Wait.Until(driver =>
                {
                    try
                    {
                        return driver.SwitchTo().Alert();
                    }
                    catch (NoAlertPresentException)
                    {
                        return null;
                    }
                })!.Accept();
            }
            WaitForReload(element);
            return this;
        }
    }
}
