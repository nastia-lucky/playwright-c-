using PlaywrightNUnitProject.project.core;
using PlaywrightNUnitProject.project.core.elements;
using PlaywrightNUnitProject.project.core.locators;
using PlaywrightNUnitProject.project.pages;

namespace PlaywrightNUnitProject.project.components
{
    internal class ProfileWindow : BaseComponent
    {

        private Label LblMessage(string message) =>
            Label($"//form//div[contains(text(),'{message}')]", By.XPath, $"'{message}' message");

            private Input InputPhone() => Input("//form//input[@aria-label='Input field']", By.XPath, "Phone input field");

        private Button ButtonOTP() =>
            Button("Get OTP", By.Text, "Get OTP button");

    
        public ProfileWindow(IPage page) : base(page, page.Locator("(//div[@role='presentation']/following::div)[1]")) { }

        public async Task ClickGetOTPButton()
        {
            Step("Click Get OTP button");
            await ButtonOTP().Click();
        }

        public async Task<bool> IsMessageDisplayed(string message)
        {
            Step($"Check message {message} is displayed");
            return await LblMessage(message).IsVisible(5000);
        }

        public async Task<bool> IsGetOTPButtonDisabled()
        {
            Step("Check Get OTP button is disabled");
            return await ButtonOTP().IsDisabled();
        }

        public async Task InputPhone(string phone)
        {
            Step($"Input {phone} phone");
            await InputPhone().Type(phone);
        }

       
    }
}
