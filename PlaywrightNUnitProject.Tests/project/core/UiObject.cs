using log4net;
using PlaywrightNUnitProject.project.core.elements;
using PlaywrightNUnitProject.project.helpers;

namespace PlaywrightNUnitProject.project.core
{
       internal abstract class UiObject
    {
        protected readonly IPage Page;

        /// <summary>Логгер с именем конкретного класса (HomePage, SearchWidget...).</summary>
        protected ILog Log => LogManager.GetLogger(GetType());

        /// <summary>
        /// INFO-шаг для отчёта: человекочитаемое описание действия, как в тест-кейсе
        /// ("Search for car 'BMW'"). Без локаторов — они пишутся элементами на уровне DEBUG.
        /// </summary>
        protected void Step(string description) => Log.Info(description);


        [Obsolete("Use Page instead")]
        protected IPage page => Page;

        protected UiObject(IPage page)
        {
            this.Page = page;
        }

        // ---------- Фабрики элементов ----------
        // Страница ищет элементы по всему Page, компонент (BaseComponent) переопределяет — ищет внутри Root.
        // В Page Object пишется только селектор и название: Button("button.search", "Find Button").

        protected virtual Button Button(string selector, string name) => new(Page, selector, name);
        protected virtual Input Input(string selector, string name) => new(Page, selector, name);
        protected virtual Label Label(string selector, string name) => new(Page, selector, name);

        /// <summary>Локатор всех совпадений селектора в области поиска (Page или Root компонента).</summary>
        protected virtual ILocator FindAll(string selector) => Page.Locator(selector);

        protected ElementList<Button> Buttons(string selector, string name) => new(FindAll(selector), selector, name, Button);
        protected ElementList<Input> Inputs(string selector, string name) => new(FindAll(selector), selector, name, Input);
        protected ElementList<Label> Labels(string selector, string name) => new(FindAll(selector), selector, name, Label);

        // ---------- Старые обёртки над ILocator (для ещё не переведённых Page Object) ----------

        protected async Task Click(ILocator locator)
        {
            Log.Debug($"Click | locator: {locator.Describe()}");
            await locator.ClickAsync();
        }

        protected async Task MouseOver(ILocator locator)
        {
            Log.Debug($"Hover | locator: {locator.Describe()}");
            await locator.HoverAsync();
        }

        protected async Task<string> GetText(ILocator locator)
        {
            Log.Debug($"Get text of | locator: {locator.Describe()}");
            string text = await locator.InnerTextAsync();
            Log.Debug($"Got text '{text}'");
            return text;
        }

        protected async Task Type(ILocator locator, string value)
        {
            Log.Debug($"Type into | locator: {locator.Describe()} | value: {value}");
            await locator.FillAsync(value);
        }
    }
}
