using OpenQA.Selenium;

namespace UITestingAutomation.Pages
{
    public class TextInputPage
    {
        private IWebDriver driver;

        public TextInputPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        private By textBox = By.Id("newButtonName");
        private By button = By.Id("updatingButton");

        public bool IsTextBoxDisplayed()
        {
            return driver.FindElement(textBox).Displayed;
        }

        public bool IsButtonDisplayed()
        {
            return driver.FindElement(button).Displayed;
        }

        public void EnterText(string text)
        {
            driver.FindElement(textBox).Clear();
            driver.FindElement(textBox).SendKeys(text);
        }

        public void ClickButton()
        {
            driver.FindElement(button).Click();
        }

        public string GetButtonText()
        {
            return driver.FindElement(button).Text;
        }
    }
}
