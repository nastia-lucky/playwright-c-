using PlaywrightNUnitProject.project.core;
using PlaywrightNUnitProject.project.pages;

namespace PlaywrightNUnitProject.project.components
{
       internal class HeaderMenu : BaseComponent
    {
        private ILocator LblMenuItem(string item) => Root.GetByText(item, new() { Exact = true });
        private ILocator LnkMenuLink(string link) => Root.GetByText(link, new() { Exact = true });

        public HeaderMenu(IPage page) : base(page, page.Locator("header")) { }

                public async Task<HeaderMenu> HoverMenuItem(string menuItem)
        {
            Step($"Hover over menu item '{menuItem}'");
            await MouseOver(LblMenuItem(menuItem));
            return this;
        }

        public async Task ClickLink(string link)
        {
            Step($"Click menu link '{link}'");
            await Click(LnkMenuLink(link));
        }

        public async Task<NewCarsPage> GoToFindNewCars()
        {
            await HoverMenuItem("NEW CARS");
            await ClickLink("Find New Cars");
            return new NewCarsPage(Page);
        }
    }
}
