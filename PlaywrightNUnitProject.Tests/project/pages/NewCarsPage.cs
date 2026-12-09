namespace PlaywrightNUnitProject.project.pages
{
    internal class NewCarsPage : BasePage
    {
        private ILocator SectionAllBrands => Page.Locator("[data-section-id='all-brands-section']");
        private ILocator LnkBrand(string brand) =>
            SectionAllBrands.GetByText(new Regex($"^{Regex.Escape(brand.Trim())}$", RegexOptions.IgnoreCase));

        public NewCarsPage(IPage page) : base(page) { }

        public async Task<CarDetailsPage> SelectBrand(string brand)
        {
            Step($"Select brand '{brand}'");
            await Click(LnkBrand(brand));
            return new CarDetailsPage(Page);
        }
    }
}
