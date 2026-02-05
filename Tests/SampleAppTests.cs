using NUnit.Framework;
using UITestingAutomation.Pages;

namespace UITestingAutomation.Tests
{
    [TestFixture]
    public class SampleAppTests : BaseTest
    {
        [Test(Description = "TC002_1 - Sample App - Verification of the sample app page")]
        public void TC002_1_Verify_Sample_App_Page()
        {
            HomePage homePage = new HomePage(driver);
            homePage.ClickSampleAppLink();

            SampleAppPage sampleAppPage = new SampleAppPage(driver);

            Assert.That(sampleAppPage.IsUserNameDisplayed(),
                "Username field is not displayed");

            Assert.That(sampleAppPage.IsPasswordDisplayed(),
                "Password field is not displayed");

            Assert.That(sampleAppPage.IsLoginButtonDisplayed(),
                "Login button is not displayed");
        }

        [Test(Description = "TC002_2 - Sample App - Verification of a successful login")]
        public void TC002_2_Verify_Successful_Login()
        {
            HomePage homePage = new HomePage(driver);
            homePage.ClickSampleAppLink();

            SampleAppPage sampleAppPage = new SampleAppPage(driver);
            sampleAppPage.Login("admin", "pwd");

            Assert.That(sampleAppPage.GetStatusMessage().Contains("Welcome"),
                "Welcome message did not appear");
        }

        [Test(Description = "TC002_3 - Sample App - Verification of an unsuccessful login")]
        public void TC002_3_Verify_Unsuccessful_Login()
        {
            HomePage homePage = new HomePage(driver);
            homePage.ClickSampleAppLink();

            SampleAppPage sampleAppPage = new SampleAppPage(driver);
            sampleAppPage.Login("admin", "wrongpwd");

            Assert.That(sampleAppPage.GetStatusMessage().Contains("Invalid"),
                "Invalid username/password message did not appear");
        }
    }
}
