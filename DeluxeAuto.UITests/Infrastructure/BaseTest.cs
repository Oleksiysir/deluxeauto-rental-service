using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace DeluxeAuto.UITests.Infrastructure
{
    [Collection(UiCollection.Name)]
    public abstract class BaseTest : IDisposable
    {
        private const string HeadlessArgument = "--headless=new";
        private const string LanguageArgument = "--lang=en-US";
        private const string ReducedMotionArgument = "--force-prefers-reduced-motion";
        private const string NoSandboxArgument = "--no-sandbox";
        private const string DisableShmArgument = "--disable-dev-shm-usage";
        private const string AutomationInfobarSwitch = "enable-automation";

        protected IWebDriver Driver { get; }

        protected BaseTest()
        {
            Driver = new ChromeDriver(CreateOptions());
            Driver.Manage().Timeouts().ImplicitWait = TimeSpan.Zero;
            Driver.Manage().Timeouts().PageLoad = TestSettings.PageLoadTimeout;
        }

        private static ChromeOptions CreateOptions()
        {
            var options = new ChromeOptions();
            options.AddArgument($"--window-size={TestSettings.WindowWidth},{TestSettings.WindowHeight}");
            options.AddArgument(LanguageArgument);
            options.AddArgument(ReducedMotionArgument);
            options.AddExcludedArgument(AutomationInfobarSwitch);
            if (TestSettings.Headless)
            {
                options.AddArgument(HeadlessArgument);
                options.AddArgument(NoSandboxArgument);
                options.AddArgument(DisableShmArgument);
            }
            return options;
        }

        public void Dispose()
        {
            Driver.Quit();
            Driver.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
