using PlaywrightNUnitProject.project.core;
using PlaywrightNUnitProject.project.core.elements;
using PlaywrightNUnitProject.project.core.locators;
using PlaywrightNUnitProject.project.pages;


namespace PlaywrightNUnitProject.project.components
{
       internal class UsedFilters : BaseComponent
    {

        private Button FilterButton(string buttonOption) =>
            Button($"(//div[@data-section-id='global-search'])[2]//following-sibling::div//button[@data-display-name='{buttonOption}']", By.XPath, $"'{buttonOption}' filter");

        public UsedFilters(IPage page) : base(page, page.Locator("//div[contains(@class,('UsedSearchDesktopListing'))]")) { }


        public async Task<bool> IsDisplayed()
        {
            return  await IsVisible();
        }

        public async Task OpenFilter(String filter)
        {
            Step($"Open filter '{filter}'");
            await FilterButton(filter).Click();
        }

    }
}
