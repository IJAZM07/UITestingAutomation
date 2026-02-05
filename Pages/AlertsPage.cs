using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace UITestingAutomation.Pages
{
    public class AlertsPage
    {
        private IWebDriver driver;

        public AlertsPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        private By alertButton = By.Id("alertButton");
        private By confirmButton = By.Id("confirmButton");
        private By promptButton = By.Id("promptButton");

        public bool IsAlertButtonDisplayed() => driver.FindElement(alertButton).Displayed;
        public bool IsConfirmButtonDisplayed() => driver.FindElement(confirmButton).Displayed;
        public bool IsPromptButtonDisplayed() => driver.FindElement(promptButton).Displayed;

        public void ClickAlertButton() => driver.FindElement(alertButton).Click();
        public void ClickConfirmButton() => driver.FindElement(confirmButton).Click();
        public void ClickPromptButton() => driver.FindElement(promptButton).Click();

        public IAlert SwitchToAlert(int timeoutSeconds = 5)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
            return wait.Until(drv =>
            {
                try
                {
                    return drv.SwitchTo().Alert();
                }
                catch (NoAlertPresentException)
                {
                    return null;
                }
            });
        }
    }
}
