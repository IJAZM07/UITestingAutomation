using NUnit.Framework;
using UITestingAutomation.Pages;

namespace UITestingAutomation.Tests
{
    [TestFixture]
    public class TextInputTests : BaseTest
    {
        [Test(Description = "TC001_1 - Text Input - Verification of the page")]
        public void TC001_1_TextInput_Verification()
        {
            // Step 1: Navigate to Text Input page
            HomePage homePage = new HomePage(driver);
            homePage.ClickTextInputLink();

            TextInputPage textInputPage = new TextInputPage(driver);

            // Verification: Page elements are displayed
            Assert.That(textInputPage.IsTextBoxDisplayed(),
                "Text box is not displayed on the page");

            Assert.That(textInputPage.IsButtonDisplayed(),
                "Button is not displayed on the page");

            // Step 2: Enter random text and click button
            string randomText = "Hello Selenium";
            textInputPage.EnterText(randomText);
            textInputPage.ClickButton();

            // Verification: Button text is updated
            Assert.That(textInputPage.GetButtonText(), Is.EqualTo(randomText),
                "Button text did not change to entered text");
        }
    }
}
