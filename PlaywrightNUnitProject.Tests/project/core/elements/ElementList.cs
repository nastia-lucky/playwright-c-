using log4net;
using PlaywrightNUnitProject.project.helpers;

namespace PlaywrightNUnitProject.project.core.elements
{
    /// <summary>
    /// Список однотипных элементов по одному локатору (любого типа: CSS, Text, Placeholder, Role...).
    /// i-й элемент — Locator.Nth(i), поэтому в логе виден и локатор, и индекс:
    /// "Get text of [Model Title [3]] | locator: Locator(\"...\").Nth(2)".
    /// Создаётся через фабрики UiObject: Labels(...), Buttons(...), Inputs(...).
    /// </summary>
    internal class ElementList<T> where T : BaseElement
    {
        private static readonly ILog Logger = LogManager.GetLogger($"ElementList<{typeof(T).Name}>");

        private readonly string _name;
        private readonly Func<ILocator, string, T> _create;   // (locator, name) => элемент

        public ElementList(ILocator locator, string name, Func<ILocator, string, T> create)
        {
            Locator = locator;
            _name = name;
            _create = create;
        }

        /// <summary>Все элементы списка одним локатором (например, для Expect(...).ToHaveCountAsync).</summary>
        public ILocator Locator { get; }

        /// <summary>Элемент по индексу (с нуля). В имени индекс с единицы: "Car Title [1]".</summary>
        public T this[int index] => _create(Locator.Nth(index), $"{_name} [{index + 1}]");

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
