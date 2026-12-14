using PlaywrightNUnitProject.project.core;
using PlaywrightNUnitProject.project.core.elements;
using PlaywrightNUnitProject.project.core.locators;
using PlaywrightNUnitProject.project.pages;

namespace PlaywrightNUnitProject.project.components
{
    internal class SearchWidget : BaseComponent
    {
        private Input InputCarSearch => Input("Input field", By.Label, "Car Search Input");

        private Button ButtonSwitch(string option) =>
            Button($".//div[@role='switch']//span[contains(text(),'{option}')]", By.XPath, $"'{option}' Car Switcher");

        private Label Switch => Label("div[role='switch']", By.Css, "New/Used Switch");

        private Button ButtonLocation(string option) =>
            Button($".//span[@data-tab-active]/span[normalize-space(text())='{option}'] >> visible=true", By.XPath, $"'{option}' Button Car Location");

        private Label FirstSuggestion(string text) =>
            Label($"(.//mark[contains(., '{text}')])[1]", By.XPath, $"'{text}' Suggestion");

        private Button ButtonFilterName(string filter) =>
            Button($".//button[@data-display-name='{filter}']", By.XPath, $"'{filter}' Button Car Location");

        private Button FilterButton(string buttonOption) =>
            Button($"(//div[@data-section-id='global-search'])[2]//following-sibling::div//button[@data-display-name='{buttonOption}']", By.XPath, $"'{buttonOption}' filter");


        public SearchWidget(IPage page) : base(page, page.Locator("[data-section-id='car-search-widget']")) { }

        public async Task<CarDetailsPage> SearchCars(string car)
        {
            Step($"Search for car '{car}'");
            string startUrl = Page.Url;
            await InputCarSearch.Type(car);
            await FirstSuggestion(car).WaitFor();
            await InputCarSearch.PressEnter();
            await Page.WaitForURLAsync(url => url != startUrl);
            return new CarDetailsPage(Page);
        }

        public async Task<SearchWidget> ClickSwitcher(String option)
        {
            // На carwale инвертировано: New = aria-checked="true", Used = "false".
            Step($"Switch search to '{option}' cars");
            string expected = option.Equals("Used", StringComparison.OrdinalIgnoreCase) ? "false" : "true";

            // Клик до гидрации React молча теряется — повторяем, пока переключатель реально не сменит состояние.
            for (int attempt = 0; attempt < 5; attempt++)
            {
                Log.Debug($"Switcher attempt {attempt + 1}, waiting for aria-checked={expected}");
                if (await Switch.Locator.GetAttributeAsync("aria-checked") == expected) return this;
                await ButtonSwitch(option).Click();
                for (int i = 0; i < 10; i++)
                {
                    await Task.Delay(200);
                    if (await Switch.Locator.GetAttributeAsync("aria-checked") == expected) return this;
                }
            }
            throw new TimeoutException($"Switcher did not change to '{option}' (aria-checked={expected})");
        }


        public async Task<SearchWidget> ChooseLocation(String option)
        {
            Step($"Choose location '{option}'");
            await ButtonLocation(option).Click();
            return this;
        }

         public async Task<SearchWidget> ButtonFilterChoose(String filer)
        {
            Step($"Choose filter '{filer}'");
            await ButtonFilterName(filer).Click();
            return this;
        }

         public async Task OpenFilter(String filter)
        {
            Step($"Open filter '{filter}'");
            await FilterButton(filter).Click();
        }
    }
}
