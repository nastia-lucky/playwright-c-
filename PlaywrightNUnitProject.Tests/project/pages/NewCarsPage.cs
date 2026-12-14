using PlaywrightNUnitProject.project.core.elements;
using PlaywrightNUnitProject.project.core.locators;

namespace PlaywrightNUnitProject.project.pages
{
    internal class NewCarsPage : BasePage
    {
        // Бренд в секции "All Brands": точное совпадение текста без учёта регистра (в Excel бренды в нижнем регистре).
        private Button LnkBrand(string brand) =>
            Button($"[data-section-id='all-brands-section'] >> text=/^{Regex.Escape(brand.Trim())}$/i", By.Css, $"'{brand}' Brand Link");

        public NewCarsPage(IPage page) : base(page) { }

        public async Task<CarDetailsPage> SelectBrand(string brand)
        {
            Step($"Select brand '{brand}'");
            await LnkBrand(brand).Click();
            return new CarDetailsPage(Page);
        }
    }
}
