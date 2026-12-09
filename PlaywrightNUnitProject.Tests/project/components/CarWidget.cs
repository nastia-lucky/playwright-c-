using PlaywrightNUnitProject.project.core;

namespace PlaywrightNUnitProject.project.components
{
        internal class CarWidget : BaseComponent
    {
        private ILocator LblTitle => Root.Locator("a[title] h3");

        private ILocator LblPrice =>
            Root.Locator("div:has(> a[title])").GetByText(new Regex(@"^Rs\.")).First;

        public CarWidget(IPage page, ILocator root) : base(page, root) { }

        public Task<string> GetTitle()
        {
            Step("Get car card title");
            return GetText(LblTitle);
        }

        public Task<string> GetPrice()
        {
            Step("Get car card price");
            return GetText(LblPrice);
        }

        public async Task<bool> HasTitle() => await LblTitle.CountAsync() > 0;

        public async Task<bool> HasPrice() => await LblPrice.CountAsync() > 0;
    }
}
