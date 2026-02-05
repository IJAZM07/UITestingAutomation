using OpenQA.Selenium;

namespace UITestingAutomation.Pages
{
    public class SampleAppPage
    {
        private IWebDriver driver;

        public SampleAppPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        private By userNameField = By.Name("UserName");
        private By passwordField = By.Name("Password");
        private By loginButton = By.Id("login");
        private By statusMessage = By.Id("loginstatus");

        public bool IsUserNameDisplayed()
        {
            return driver.FindElement(userNameField).Displayed;
        }

        public bool IsPasswordDisplayed()
        {
            return driver.FindElement(passwordField).Displayed;
        }

        public bool IsLoginButtonDisplayed()
        {
            return driver.FindElement(loginButton).Displayed;
        }

        public void Login(string username, string password)
        {
            driver.FindElement(userNameField).Clear();
            driver.FindElement(userNameField).SendKeys(username);

            driver.FindElement(passwordField).Clear();
            driver.FindElement(passwordField).SendKeys(password);

            driver.FindElement(loginButton).Click();
        }

        public string GetStatusMessage()
        {
            return driver.FindElement(statusMessage).Text;
        }
    }
}
