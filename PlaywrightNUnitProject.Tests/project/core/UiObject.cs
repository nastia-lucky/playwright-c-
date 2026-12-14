using log4net;
using PlaywrightNUnitProject.project.core.elements;
using PlaywrightNUnitProject.project.core.locators;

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

        // ---------- Поиск элементов ----------

        /// <summary>
        /// Единственная точка поиска: превращает (способ, значение) в ILocator.
        /// Страница ищет по всему Page, компонент (BaseComponent) переопределяет — ищет внутри Root.
        /// </summary>
        protected virtual ILocator Find(By by, string value) => LocatorResolver.Resolve(Page, by, value);

        // ---------- Фабрики элементов ----------
        // В Page Object пишется значение, способ поиска и человекочитаемое название:
        //   Input("Min", By.Placeholder, "Min Budget Input")
        //   Button("button|Apply Changes", By.Role, "Apply Changes Button")
        // Без By — значение считается CSS/XPath-селектором: Button("button.search", "Find Button").

        protected Button Button(string value, By by, string name) => new(Find(by, value), name);
        protected Input Input(string value, By by, string name) => new(Find(by, value), name);
        protected Label Label(string value, By by, string name) => new(Find(by, value), name);

        protected Button Button(string selector, string name) => Button(selector, By.Css, name);
        protected Input Input(string selector, string name) => Input(selector, By.Css, name);
        protected Label Label(string selector, string name) => Label(selector, By.Css, name);

        // ---------- Фабрики списков ----------

        protected ElementList<Button> Buttons(string value, By by, string name) => new(Find(by, value), name, (l, n) => new(l, n));
        protected ElementList<Input> Inputs(string value, By by, string name) => new(Find(by, value), name, (l, n) => new(l, n));
        protected ElementList<Label> Labels(string value, By by, string name) => new(Find(by, value), name, (l, n) => new(l, n));

        protected ElementList<Button> Buttons(string selector, string name) => Buttons(selector, By.Css, name);
        protected ElementList<Input> Inputs(string selector, string name) => Inputs(selector, By.Css, name);
        protected ElementList<Label> Labels(string selector, string name) => Labels(selector, By.Css, name);
    }
}
