using log4net;
using PlaywrightNUnitProject.project.helpers;

namespace PlaywrightNUnitProject.project.core.elements
{
    /// <summary>
    /// Базовая обёртка над элементом: готовый ILocator и человекочитаемое имя.
    /// Сам элемент ничего не ищет — локатор строит UiObject.Find через LocatorResolver
    /// (CSS, XPath, Placeholder, Text, Role...), с учётом Root компонента.
    /// Каждое действие пишется в log4net на уровне DEBUG с полным локатором:
    /// "Click [Find Button] | locator: Locator(\"...\").Locator(\"button.search\")".
    /// В Extent-отчёт DEBUG не попадает — там только INFO-шаги из Page Object / Component.
    /// </summary>
    internal abstract class BaseElement
    {
        public ILocator Locator { get; }
        protected string Name { get; }

        protected BaseElement(ILocator locator, string name)
        {
            Locator = locator;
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

        /// <summary>Мгновенная проверка видимости — без ожидания.</summary>
        public Task<bool> IsVisible() => Locator.IsVisibleAsync();

        /// <summary>
        /// Ждёт появления элемента до timeoutMs. Нужен для элементов, которые появляются
        /// с задержкой (сообщения валидации, тосты): IsVisibleAsync не ждёт и вернёт false сразу.
        /// </summary>
        public async Task<bool> IsVisible(float timeoutMs)
        {
            Log($"Wait up to {timeoutMs} ms for visibility of");
            try
            {
                await Locator.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = timeoutMs });
                return true;
            }
            catch (TimeoutException)
            {
                Logger.Debug($"[{Name}] is not visible after {timeoutMs} ms");
                return false;
            }
        }

        public async Task<bool> Exists() => await Locator.CountAsync() > 0;

        public async Task<bool> IsDisabled()
        {
            Log("Check disabled state of");
            bool disabled = await Locator.IsDisabledAsync();
            Logger.Debug($"[{Name}] disabled = {disabled}");
            return disabled;
        }
    }
}
