using PlaywrightNUnitProject.project.core;
using PlaywrightNUnitProject.project.core.elements;
using PlaywrightNUnitProject.project.core.locators;

namespace PlaywrightNUnitProject.project.components
{
        internal class CarWidget : BaseComponent
    {
        private Label LblTitle => Label("a[title] h3", By.Css, "Car Card Title");

        // Первая строка с ценой ("Rs. ...") в блоке рядом со ссылкой на модель.
        private Label LblPrice => Label(@"div:has(> a[title]) >> text=/^Rs\./ >> nth=0", By.Css, "Car Card Price");

        public CarWidget(IPage page, ILocator root) : base(page, root) { }

        public Task<string> GetTitle()
        {
            Step("Get car card title");
            return LblTitle.GetText();
        }

        public Task<string> GetPrice()
        {
            Step("Get car card price");
            return LblPrice.GetText();
        }

        public Task<bool> HasTitle() => LblTitle.Exists();

        public Task<bool> HasPrice() => LblPrice.Exists();
    }
}
