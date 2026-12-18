using PlaywrightNUnitProject.project.core;
using PlaywrightNUnitProject.project.core.elements;
using PlaywrightNUnitProject.project.core.locators;
using PlaywrightNUnitProject.project.pages;

namespace PlaywrightNUnitProject.project.components
{
       internal class HeaderMenu : BaseComponent
    {
        private Label LblMenuItem(string item) => Label(item, By.ExactText, $"'{item}' Menu Item");
        private Button LnkMenuLink(string link) => Button(link, By.ExactText, $"'{link}' Menu Link");

        private Button BtnProfile() =>  Button("(//div[@title='Location']/following::div)[3]", By.XPath, "Profile link in header");

        public HeaderMenu(IPage page) : base(page, page.Locator("header")) { }

        public async Task<HeaderMenu> HoverMenuItem(string menuItem)
        {
            Step($"Hover over menu item '{menuItem}'");
            await LblMenuItem(menuItem).Hover();
            return this;
        }

        public async Task ClickLink(string link)
        {
            Step($"Click menu link '{link}'");
            await LnkMenuLink(link).Click();
        }

        public async Task<NewCarsPage> GoToFindNewCars()
        {
            await HoverMenuItem("NEW CARS");
            await ClickLink("Find New Cars");
            return new NewCarsPage(Page);
        }

        public async Task<ProfileWindow> ClickProfileLink()
        {   Step("Click Profile link");
            await BtnProfile().Click();
            return new ProfileWindow(page);

        }
    }
}
