using OpenQA.Selenium;

namespace UITestingAutomation.Pages
{
    public class HomePage
    {
        private IWebDriver driver;

        public HomePage(IWebDriver driver)
        {
            this.driver = driver;
        }

        // Navigation links
        private By textInputLink = By.LinkText("Text Input");
        private By sampleAppLink = By.LinkText("Sample App");
        private By clientSideDelayLink = By.LinkText("Client Side Delay");
        private By alertsLink = By.LinkText("Alerts");

        public void OpenTextInputPage()
        {
            driver.FindElement(textInputLink).Click();
        }

        public void OpenSampleAppPage()
        {
            driver.FindElement(sampleAppLink).Click();
        }

        public void OpenClientSideDelayPage()
        {
            driver.FindElement(clientSideDelayLink).Click();
        }

        public void OpenAlertsPage()
        {
            driver.FindElement(alertsLink).Click();
        }

        internal void ClickAlertsLink()
        {
            // Delegate to the existing public navigation method
            OpenAlertsPage();
        }

        internal void ClickTextInputLink()
        {
            // Delegate to the existing public navigation method
            OpenTextInputPage();
        }

        internal void ClickClientSideDelayLink()
        {
            // Delegate to the existing public navigation method
            OpenClientSideDelayPage();
        }

        internal void ClickSampleAppLink()
        {
            // Delegate to the existing public navigation method
            OpenSampleAppPage();
        }
    }
}
