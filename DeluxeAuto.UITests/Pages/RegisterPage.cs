using OpenQA.Selenium;

namespace DeluxeAuto.UITests.Pages
{
    public class RegisterPage : BasePage
    {
        private const string RelativeUrl = "/Identity/Account/Register";

        private static readonly By EmailInput = By.Id("Input_Email");
        private static readonly By PasswordInput = By.Id("Input_Password");
        private static readonly By ConfirmPasswordInput = By.Id("Input_ConfirmPassword");
        private static readonly By SubmitButton = By.Id("registerSubmit");

        public RegisterPage(IWebDriver driver) : base(driver)
        {
        }

        public RegisterPage Open()
        {
            NavigateTo(RelativeUrl);
            WaitVisible(EmailInput);
            return this;
        }

        public HomePage Register(string email, string password)
        {
            Type(EmailInput, email);
            Type(PasswordInput, password);
            Type(ConfirmPasswordInput, password);
            ClickAndReload(SubmitButton);
            return new HomePage(Driver);
        }
    }
}
