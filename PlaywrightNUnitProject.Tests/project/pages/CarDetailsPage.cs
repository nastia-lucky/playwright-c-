using PlaywrightNUnitProject.project.components;
using PlaywrightNUnitProject.project.core.elements;
using PlaywrightNUnitProject.project.core.locators;
using PlaywrightNUnitProject.project.helpers;

namespace PlaywrightNUnitProject.project.pages
{
    internal class CarDetailsPage : BasePage
    {
        private const string CarCardsSelector = "section[data-section-id='make-page-models-section'] ul > li";

        private Label LblCarTitle => Label("//h1[@data-skin='title']", By.XPath, "Car Title");

        // Список элементов: названия моделей во всех карточках
        private ElementList<Label> LblModelTitles => Labels($"{CarCardsSelector} a[title] h3", By.Css, "Model Title");

        // Список компонентов: корни карточек для CarWidget
        private ILocator CarCards => Page.Locator(CarCardsSelector);

        public CarDetailsPage(IPage page) : base(page) { }

        public Task<string> GetCarTitlePage()
        {
            Step("Get car page title");
            return LblCarTitle.GetText();
        }

        /// <summary>Названия всех моделей одним шагом в отчёте.</summary>
        public async Task<List<string>> GetAllTitles()
        {
            Step("Get titles of all car models");
            return (await LblModelTitles.GetAllTexts()).ToList();
        }

        /// <summary>Название одной модели по индексу (с нуля).</summary>
        public Task<string> GetModelTitle(int index)
        {
            Step($"Get title of car model #{index + 1}");
            return LblModelTitles[index].GetText();
        }

        public Task<int> GetModelsCount() => LblModelTitles.Count();

        /// <summary>Ждёт появления карточек и возвращает по виджету на каждую.</summary>
        public async Task<List<CarWidget>> GetCarWidgets()
        {
            Step("Get all car model cards");
            return await LoadCarWidgets();
        }

        /// <summary>
        /// Название и наличие цены у всех карточек — одним INFO-шагом в отчёте,
        /// детали по каждой карточке идут в DEBUG-лог.
        /// </summary>
        public async Task<List<CarCard>> ReadAllCarCards()
        {
            Step("Read title and price of all car model cards");
            var cards = new List<CarCard>();
            foreach (var widget in await LoadCarWidgets())
                cards.Add(await widget.Read());
            Log.Info($"Found {cards.Count} car model cards");
            return cards;
        }

        private async Task<List<CarWidget>> LoadCarWidgets()
        {
            Log.Debug($"Wait for car cards | locator: {CarCards.Describe()}");
            await CarCards.First.WaitForAsync();
            var cards = await CarCards.AllAsync();
            return cards.Select(card => new CarWidget(Page, card)).ToList();
        }
    }
}
