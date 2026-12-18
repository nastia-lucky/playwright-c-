using AventStack.ExtentReports.Model;
using log4net.Repository.Hierarchy;
using PlaywrightNUnitProject.project.components;
using PlaywrightNUnitProject.project.pages;
using PlaywrightNUnitProject.project.utilities;

namespace PlaywrightNUnitProject.project.tests

{

[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]

internal class ProfileTests : BaseTest
{

[Test, Smoke, Regression]
[Parallelizable(ParallelScope.Self)]
    public async Task EmptyPhoneField()
        {

            HomePage homePage=new HomePage(page);
            await homePage.CloseCookies();
            ProfileWindow profileWindow= await homePage.Menu.ClickProfileLink();
            await profileWindow.ClickGetOTPButton();
            string message="Please enter your phone number";
            var IsMessageDisplayed=await profileWindow.IsMessageDisplayed(message);
            Assert.That(IsMessageDisplayed, Is.True, $" The message '{message}' is not diaplyed ");

        }

        [Test, Smoke, Regression, Now]
[Parallelizable(ParallelScope.Self)]
    public async Task NotValidPhoneDataCheck()
        {
            HomePage homePage=new HomePage(page);
            await homePage.CloseCookies();
            ProfileWindow profileWindow= await homePage.Menu.ClickProfileLink();
            await profileWindow.InputPhone("yfgdhghjhsdgfjj");
            string message="Mobile number should be of 10 digits";
            bool isMessageDisplayed = await profileWindow.IsMessageDisplayed(message);
            bool isOtpDisabled = await profileWindow.IsGetOTPButtonDisabled();

            using (Assert.EnterMultipleScope())
            {
                Assert.That(isMessageDisplayed, Is.True, $"The message '{message}' is not displayed");
                Assert.That(isOtpDisabled, Is.True, "Get OTP button is enabled for invalid phone");
            }
        }



}}
