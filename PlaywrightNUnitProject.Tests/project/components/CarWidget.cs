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

        /// <summary>
        /// Данные карточки без INFO-шага (действия с элементами пишутся только в DEBUG).
        /// Нужен страницам, которые обходят все карточки: в отчёте остаётся один шаг
        /// на весь список, а не «Get car card title» на каждую карточку.
        /// </summary>
        internal async Task<CarCard> Read()
        {
            string title = await LblTitle.Exists() ? await LblTitle.GetText() : null;
            return new CarCard(title, await LblPrice.Exists());
        }
    }

    /// <summary>Снимок карточки модели: название (null, если его нет) и наличие цены.</summary>
    internal record CarCard(string Title, bool HasPrice);
}
