using NUnit.Framework;
using UITestingAutomation.Pages;

namespace UITestingAutomation.Tests
{
    [TestFixture]
    public class ClientSideDelayTests : BaseTest
    {
        [Test(Description = "TC003_1 - Client Side Delay - Verification of the page")]
        public void TC003_1_Verify_Client_Side_Delay()
        {
            // Step 1: Navigate to Client Side Delay page
            HomePage homePage = new HomePage(driver);
            homePage.ClickClientSideDelayLink();

            ClientSideDelayPage clientPage = new ClientSideDelayPage(driver);

            // Verification: Button is displayed
            Assert.That(clientPage.IsTriggerButtonDisplayed(),
                "Trigger button is not displayed");

            // Step 2: Click button
            clientPage.ClickTriggerButton();

            // Step 3: Wait for loading indicator to disappear
            clientPage.WaitForLoadingToFinish();

            // Verification: Result banner text
            Assert.That(clientPage.GetResultText(),
                Is.EqualTo("Data calculated on the client side."),
                "Expected result message did not appear");
        }
    }
}
