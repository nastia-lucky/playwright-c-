using log4net;
using PlaywrightNUnitProject.project.helpers;

namespace PlaywrightNUnitProject.project.core.elements
{
    /// <summary>
    /// Список однотипных элементов по одному селектору.
    /// i-й элемент описывается селектором "{selector} >> nth={i}", поэтому в логе виден
    /// и селектор, и индекс: "Get text of Car Title [3] located by ... >> nth=2".
    /// Создаётся через фабрики UiObject: Labels(...), Buttons(...), Inputs(...).
    /// </summary>
    internal class ElementList<T> where T : BaseElement
    {
        private static readonly ILog Logger = LogManager.GetLogger($"ElementList<{typeof(T).Name}>");

        private readonly string _selector;
        private readonly string _name;
        private readonly Func<string, string, T> _create;   // (selector, name) => элемент

        public ElementList(ILocator locator, string selector, string name, Func<string, string, T> create)
        {
            Locator = locator;
            _selector = selector;
            _name = name;
            _create = create;
        }

        /// <summary>Все элементы списка одним локатором (например, для Expect(...).ToHaveCountAsync).</summary>
        public ILocator Locator { get; }

        /// <summary>Элемент по индексу (с нуля). В имени индекс с единицы: "Car Title [1]".</summary>
        public T this[int index] => _create($"{_selector} >> nth={index}", $"{_name} [{index + 1}]");

        public Task<int> Count() => Locator.CountAsync();

        /// <summary>Ждёт появления первого элемента списка.</summary>
        public async Task WaitForAny()
        {
            Logger.Debug($"Wait for any [{_name}] | locator: {Locator.Describe()}");
            await Locator.First.WaitForAsync();
        }

        /// <summary>Ждёт появления списка и возвращает обёртку на каждый найденный элемент.</summary>
        public async Task<List<T>> GetAll()
        {
            await WaitForAny();
            int count = await Count();
            return Enumerable.Range(0, count).Select(i => this[i]).ToList();
        }

        /// <summary>Тексты всех элементов одним шагом в отчёте.</summary>
        public async Task<IReadOnlyList<string>> GetAllTexts()
        {
            await WaitForAny();
            Logger.Debug($"Get texts of all [{_name}] | locator: {Locator.Describe()}");
            var texts = await Locator.AllInnerTextsAsync();
            Logger.Debug($"Got {texts.Count} texts from [{_name}]: [{string.Join(", ", texts)}]");
            return texts;
        }
    }
}
