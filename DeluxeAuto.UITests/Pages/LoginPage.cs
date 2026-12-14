using OpenQA.Selenium;

namespace DeluxeAuto.UITests.Pages
{
    public class LoginPage : BasePage
    {
        public const string RelativeUrl = "/Identity/Account/Login";

        private static readonly By EmailInput = By.Id("Input_Email");
        private static readonly By PasswordInput = By.Id("Input_Password");
        private static readonly By SubmitButton = By.Id("login-submit");

        public LoginPage(IWebDriver driver) : base(driver)
        {
        }

        public LoginPage WaitUntilOpened()
        {
            WaitForUrl(RelativeUrl);
            WaitVisible(EmailInput);
            return this;
        }

        public bool IsLoginFormShown => IsPresent(EmailInput) && IsPresent(PasswordInput) && IsPresent(SubmitButton);
    }
}
