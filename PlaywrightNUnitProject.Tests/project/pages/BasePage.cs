using PlaywrightNUnitProject.project.core;
using PlaywrightNUnitProject.project.core.elements;
using PlaywrightNUnitProject.project.core.locators;
using static Microsoft.Playwright.Assertions;

namespace PlaywrightNUnitProject.project.pages
{
    
    internal abstract class BasePage : UiObject
    {
        private Button BtnConsent => Button("button.fc-cta-consent", By.Css, "Consent Button");

        protected BasePage(IPage page) : base(page) { }

        public async Task CloseCookies()
        {
            Step("Accept cookies");
            await BtnConsent.Click();
        }

        public async Task<string> GetTitle()
        {
            return await Page.TitleAsync();
        }

        public async Task AssertTitleContains(string expectedText, float timeoutMs = 10000)
        {
            Step($"Check that page title contains '{expectedText}'");
            await Expect(Page).ToHaveTitleAsync(
                new Regex(Regex.Escape(expectedText)),
                new PageAssertionsToHaveTitleOptions { Timeout = timeoutMs });
        }
    }
}
