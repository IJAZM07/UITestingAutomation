using NUnit.Framework;
using OpenQA.Selenium;
using UITestingAutomation.Utilities;

namespace UITestingAutomation.Tests
{
    public class BaseTest
    {
        protected IWebDriver driver;

        [SetUp]
        public void SetUp()
        {
            driver = DriverFactory.CreateDriver();
            driver.Navigate().GoToUrl("http://uitestingplayground.com/");
        }

        [TearDown]
        public void TearDown()
        {

            // Try to close the browser gracefully, ignore any errors from Quit
            try
            {
                driver?.Quit();
            }
            catch
            {
                // ignored
            }
            finally
            {
                // Dispose must be called in a TearDown for NUnit1032 to be satisfied
                driver?.Dispose();
                driver = null;
            }
        }
    }
}
