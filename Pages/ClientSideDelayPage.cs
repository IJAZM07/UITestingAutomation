using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace UITestingAutomation.Pages
{
    public class ClientSideDelayPage
    {
        private IWebDriver driver;
        private WebDriverWait wait;

        public ClientSideDelayPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
        }

        private By triggerButton = By.Id("ajaxButton");
        private By loadingIndicator = By.Id("spinner");
        private By resultBanner = By.Id("content");

        public bool IsTriggerButtonDisplayed()
        {
            return driver.FindElement(triggerButton).Displayed;
        }

        public void ClickTriggerButton()
        {
            driver.FindElement(triggerButton).Click();
        }

        public void WaitForLoadingToFinish()
        {
            wait.Until(ExpectedConditions.InvisibilityOfElementLocated(loadingIndicator));
        }

        public string GetResultText()
        {
            return wait.Until(ExpectedConditions.ElementIsVisible(resultBanner)).Text;
        }
    }
}
