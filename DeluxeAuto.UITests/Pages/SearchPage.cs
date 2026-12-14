using OpenQA.Selenium;

namespace DeluxeAuto.UITests.Pages
{
    public class SearchPage : BasePage
    {
        private const string RelativeUrl = "/Search";

        private static readonly By SearchInput = By.Id("search-input");
        private static readonly By ResultName = By.CssSelector(".car-card__title a");

        public SearchPage(IWebDriver driver) : base(driver)
        {
        }

        public SearchPage Open()
        {
            NavigateTo(RelativeUrl);
            WaitVisible(SearchInput);
            return this;
        }

        public SearchPage SearchFor(string query)
        {
            Type(SearchInput, query);
            Wait.Until(driver => driver.FindElements(ResultName).Count > 0);
            return this;
        }

        public IReadOnlyList<string> ResultNames => FindAll(ResultName).Select(e => e.Text.Trim()).ToList();
    }
}
