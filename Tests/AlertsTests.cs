using NUnit.Framework;
using OpenQA.Selenium;
using UITestingAutomation.Pages;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace UITestingAutomation.Tests
{
    [TestFixture]
    public class AlertsTests : BaseTest
    {
        [Test(Description = "TC004_1 - Alerts - Verification of the Alerts page")]
        public void TC004_1_Verify_Alerts_Page()
        {
            HomePage homePage = new HomePage(driver);
            homePage.ClickAlertsLink();

            AlertsPage alertsPage = new AlertsPage(driver);

            Assert.That(alertsPage.IsAlertButtonDisplayed(), "Alert button not displayed");
            Assert.That(alertsPage.IsConfirmButtonDisplayed(), "Confirm button not displayed");
            Assert.That(alertsPage.IsPromptButtonDisplayed(), "Prompt button not displayed");
        }

        [Test(Description = "TC004_2 - Alerts - Verification of the Alert text")]
        public void TC004_2_Verify_Alert_Text()
        {
            HomePage homePage = new HomePage(driver);
            homePage.ClickAlertsLink();

            AlertsPage alertsPage = new AlertsPage(driver);
            alertsPage.ClickAlertButton();

            IAlert alert = alertsPage.SwitchToAlert();
            // Normalize newlines and whitespace so the assertion is robust to multi-line alerts
            string rawAlertText = alert.Text;
            NUnit.Framework.TestContext.WriteLine("Alert raw: [" + rawAlertText.Replace("\r\n","\\r\\n").Replace("\n","\\n") + "]");
            string actualAlertText = rawAlertText.Replace("\r\n", " ").Replace("\n", " ").Trim();
            NUnit.Framework.TestContext.WriteLine("Alert normalized: [" + actualAlertText + "]");
            Debug.WriteLine("[DEBUG] Alert raw: [" + rawAlertText.Replace("\r\n","\\r\\n").Replace("\n","\\n") + "]");
            Debug.WriteLine("[DEBUG] Alert normalized: [" + actualAlertText + "]");
            Assert.That(actualAlertText, Is.EqualTo("Today is a working day. Or less likely a holiday."), "Alert text mismatch");

            alert.Accept(); // close alert
        }

        [Test(Description = "TC004_3 - Alerts - Verification of the Alert text depending on the first alert")]
        public void TC004_3_Verify_Confirm_Alert()
        {
            HomePage homePage = new HomePage(driver);
            homePage.ClickAlertsLink();

            AlertsPage alertsPage = new AlertsPage(driver);
            alertsPage.ClickConfirmButton();

            IAlert confirmAlert = alertsPage.SwitchToAlert();
            // Normalize newlines and compare case-insensitively to be robust to multi-line alerts and casing
            string rawConfirmText = confirmAlert.Text;
            NUnit.Framework.TestContext.WriteLine("Confirm alert raw: [" + rawConfirmText.Replace("\r\n","\\r\\n").Replace("\n","\\n") + "]");
            string normalizedConfirmText = rawConfirmText.Replace("\r\n", " ").Replace("\n", " ").Trim();
            Debug.WriteLine("[DEBUG] Confirm alert raw: [" + rawConfirmText.Replace("\r\n","\\r\\n").Replace("\n","\\n") + "]");
            Debug.WriteLine("[DEBUG] Confirm alert normalized: [" + normalizedConfirmText + "]");
            Assert.That(normalizedConfirmText, Is.EqualTo("Today is Friday. Do you agree?").IgnoreCase, "Confirm alert text mismatch");

            // Accept → Yes
            confirmAlert.Accept();
            IAlert yesAlert = alertsPage.SwitchToAlert();
            Assert.That(yesAlert.Text, Is.EqualTo("Yes"));
            yesAlert.Accept();

            // Dismiss → No
            alertsPage.ClickConfirmButton();
            IAlert noConfirm = alertsPage.SwitchToAlert();
            noConfirm.Dismiss();
            IAlert noAlert = alertsPage.SwitchToAlert();
            Assert.That(noAlert.Text, Is.EqualTo("No"));
            noAlert.Accept();
        }

        [Test(Description = "TC004_4 - Alerts - Verification of the Alert prompt")]
        public void TC004_4_Verify_Prompt_Alert()
        {
            HomePage homePage = new HomePage(driver);
            homePage.ClickAlertsLink();

            AlertsPage alertsPage = new AlertsPage(driver);
            alertsPage.ClickPromptButton();

            string inputText = "SeleniumUser";

            IAlert promptAlert = alertsPage.SwitchToAlert();
            promptAlert.SendKeys(inputText);
            promptAlert.Accept();

            IAlert acceptResult = alertsPage.SwitchToAlert();
            // Normalize alert text (remove punctuation/newlines and compare case-insensitively)
            string acceptTextNormalized = acceptResult.Text
                .Replace(":", " ")
                .Replace("-", " ")
                .Replace("\r\n", " ")
                .Replace("\n", " ")
                .Trim();
            // collapse multiple whitespace to single space and lowercase for comparison
            acceptTextNormalized = Regex.Replace(acceptTextNormalized, "\\s+", " ").ToLowerInvariant();
            Assert.That(acceptTextNormalized, Is.EqualTo($"user value {inputText.ToLowerInvariant()}"));
            acceptResult.Accept();

            // Decline case
            alertsPage.ClickPromptButton();
            IAlert declinePrompt = alertsPage.SwitchToAlert();
            declinePrompt.Dismiss();

            IAlert declineResult = alertsPage.SwitchToAlert();
            string declineTextNormalized = declineResult.Text
                .Replace(":", " ")
                .Replace("-", " ")
                .Replace("\r\n", " ")
                .Replace("\n", " ")
                .Trim();
            declineTextNormalized = Regex.Replace(declineTextNormalized, "\\s+", " ").ToLowerInvariant();
            Assert.That(declineTextNormalized, Is.EqualTo("user value no answer"));
            declineResult.Accept();
        }
    }
}
