using DeluxeAuto.UITests.Infrastructure;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace DeluxeAuto.UITests.Pages
{
    public abstract class BasePage
    {
        private static readonly By CartBadge = By.Id("cart-status");
        private static readonly By ErrorNotification = By.CssSelector(".notice--error");
        private static readonly By SuccessNotification = By.CssSelector(".notice--success");
        private static readonly By NotificationCloseButton = By.CssSelector(".notice__close");
        private static readonly By PageTitle = By.CssSelector("h1.page-title");

        protected IWebDriver Driver { get; }

        protected WebDriverWait Wait { get; }

        protected BasePage(IWebDriver driver)
        {
            Driver = driver;
            Wait = CreateWait(TestSettings.DefaultTimeout);
        }

        public string Title => WaitVisible(PageTitle).Text.Trim();

        public string CurrentUrl => Driver.Url;

        public int CartItemCount
        {
            get
            {
                var badge = Driver.FindElements(CartBadge).FirstOrDefault();
                return badge is null ? 0 : int.Parse(badge.Text.Trim());
            }
        }

        public bool HasErrorNotification => IsPresent(ErrorNotification);

        public bool HasSuccessNotification => IsPresent(SuccessNotification);

        private IJavaScriptExecutor Script => (IJavaScriptExecutor)Driver;

        protected WebDriverWait CreateWait(TimeSpan timeout)
        {
            var wait = new WebDriverWait(Driver, timeout) { PollingInterval = TimeSpan.FromMilliseconds(250) };
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
            return wait;
        }

        protected void NavigateTo(string relativeUrl) =>
            Driver.Navigate().GoToUrl(new Uri(TestSettings.BaseUri, relativeUrl));

        protected IWebElement WaitVisible(By locator) =>
            Wait.Until(driver =>
            {
                var element = driver.FindElement(locator);
                return element.Displayed ? element : null;
            })!;

        protected IReadOnlyCollection<IWebElement> FindAll(By locator) => Driver.FindElements(locator);

        protected bool IsPresent(By locator) => Driver.FindElements(locator).Count > 0;

        protected void Click(By locator) => Click(WaitVisible(locator));

        protected void Click(IWebElement element) =>
            Wait.Until(_ =>
            {
                Script.ExecuteScript("arguments[0].scrollIntoView({ block: 'center', behavior: 'instant' });", element);
                try
                {
                    element.Click();
                    return true;
                }
                catch (ElementClickInterceptedException)
                {
                    DismissNotifications();
                    return false;
                }
                catch (ElementNotInteractableException)
                {
                    return false;
                }
            });

        protected void ClickAndReload(IWebElement element)
        {
            Click(element);
            WaitForReload(element);
        }

        protected void ClickAndReload(By locator) => ClickAndReload(WaitVisible(locator));

        private void DismissNotifications()
        {
            foreach (var button in FindAll(NotificationCloseButton))
            {
                try
                {
                    button.Click();
                }
                catch (Exception ex) when (ex is StaleElementReferenceException or ElementNotInteractableException)
                {
                }
            }
        }

        protected void Type(By locator, string text)
        {
            var element = WaitVisible(locator);
            element.Clear();
            element.SendKeys(text);
        }

        protected void SetDate(By locator, DateTime date) =>
            Script.ExecuteScript(
                "arguments[0].value = arguments[1];" +
                "arguments[0].dispatchEvent(new Event('input', { bubbles: true }));" +
                "arguments[0].dispatchEvent(new Event('change', { bubbles: true }));",
                WaitVisible(locator), date.ToString("yyyy-MM-dd"));

        protected void SelectByValue(By locator, string value) =>
            new SelectElement(WaitVisible(locator)).SelectByValue(value);

        protected void WaitForReload(IWebElement elementOfPreviousPage)
        {
            Wait.Until(_ =>
            {
                try
                {
                    return !elementOfPreviousPage.Enabled;
                }
                catch (StaleElementReferenceException)
                {
                    return true;
                }
            });
            WaitForPageLoad();
        }

        protected void WaitForPageLoad() =>
            Wait.Until(_ => "complete".Equals(Script.ExecuteScript("return document.readyState;")));

        protected void WaitForUrl(string fragment) =>
            Wait.Until(driver => driver.Url.Contains(fragment, StringComparison.OrdinalIgnoreCase));
    }
}
