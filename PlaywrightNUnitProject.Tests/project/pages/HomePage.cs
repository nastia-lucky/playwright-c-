using PlaywrightNUnitProject.project.components;

namespace PlaywrightNUnitProject.project.pages
{
    internal class HomePage : BasePage
    {
        public HeaderMenu Menu { get; }
        public SearchWidget Search { get; }

        public ProfileWindow ProfileWindow {get;}

        public HomePage(IPage page) : base(page)
        {
            Menu = new HeaderMenu(page);
            Search = new SearchWidget(page);
            ProfileWindow =new ProfileWindow(page);
        }
    }
}
