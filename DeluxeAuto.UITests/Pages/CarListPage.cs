using OpenQA.Selenium;

namespace DeluxeAuto.UITests.Pages
{
    public class CarListPage : BasePage
    {
        private const string RelativeUrl = "/Car/List";
        private const string ClassFilterTemplate = "//label[contains(@class,'filter-option')][.//input[@name='carClass' and @value='{0}']]";

        private static readonly By CarRow = By.CssSelector(".car-row");
        private static readonly By CarClassPlate = By.CssSelector(".car-row__title .plate");
        private static readonly By ShownCount = By.CssSelector(".catalog__count strong");
        private static readonly By Catalog = By.Id("filters");

        public CarListPage(IWebDriver driver) : base(driver)
        {
        }

        public CarListPage Open()
        {
            NavigateTo(RelativeUrl);
            WaitVisible(Catalog);
            return this;
        }

        public CarListPage FilterByClass(string carClass)
        {
            var catalog = WaitVisible(Catalog);
            Click(By.XPath(string.Format(ClassFilterTemplate, carClass)));
            WaitForReload(catalog);
            return this;
        }

        public int RowCount => FindAll(CarRow).Count;

        public int ShownCountLabel => int.Parse(WaitVisible(ShownCount).Text.Trim());

        public IReadOnlyList<string> CarClassPlates => FindAll(CarClassPlate).Select(e => e.Text.Trim()).ToList();

        public CarDetailsPage OpenCar(string carName)
        {
            ClickAndReload(By.LinkText(carName));
            return new CarDetailsPage(Driver).WaitUntilOpened();
        }
    }
}
