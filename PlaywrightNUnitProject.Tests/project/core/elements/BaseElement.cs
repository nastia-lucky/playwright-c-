using log4net;
using PlaywrightNUnitProject.project.helpers;

namespace PlaywrightNUnitProject.project.core.elements
{
    /// <summary>
    /// Базовая обёртка над элементом: хранит CSS/XPath-селектор и человекочитаемое имя.
    /// Каждое действие пишется в log4net на уровне DEBUG с полным локатором:
    /// "Click [Find Button] | locator: Locator(\"...\").Locator(\"button.search\")".
    /// В Extent-отчёт DEBUG не попадает — там только INFO-шаги из Page Object / Component.
    /// </summary>
    internal abstract class BaseElement
    {
        public ILocator Locator { get; }
        protected string Selector { get; }
        protected string Name { get; }

        /// <summary>Элемент, который ищется от корня страницы.</summary>
        protected BaseElement(IPage page, string selector, string name)
        {
            Locator = page.Locator(selector);
            Selector = selector;
            Name = name;
        }

        /// <summary>Элемент, который ищется внутри родителя (например, Root компонента).</summary>
        protected BaseElement(ILocator parent, string selector, string name)
        {
            Locator = parent.Locator(selector);
            Selector = selector;
            Name = name;
        }

        protected ILog Logger => LogManager.GetLogger(GetType());

        public override string ToString() => $"[{Name}] | locator: {Locator.Describe()}";

        /// <summary>DEBUG-шаг: действие, имя элемента, полный локатор и (опционально) значение.</summary>
        protected void Log(string action, string details = null) =>
            Logger.Debug(details is null ? $"{action} {this}" : $"{action} {this} | value: {details}");

        public async Task Hover()
        {
            Log("Hover");
            await Locator.HoverAsync();
        }

        public async Task<string> GetText()
        {
            Log("Get text of");
            string text = await Locator.InnerTextAsync();
            Logger.Debug($"Got text '{text}' from [{Name}]");
            return text;
        }

        public async Task WaitFor()
        {
            Log("Wait for");
            await Locator.WaitForAsync();
        }

        public Task<bool> IsVisible() => Locator.IsVisibleAsync();

        public async Task<bool> Exists() => await Locator.CountAsync() > 0;
    }
}
