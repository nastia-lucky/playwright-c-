using PlaywrightNUnitProject.project.core.elements;

namespace PlaywrightNUnitProject.project.core
{

    internal abstract class BaseComponent : UiObject
    {
        protected readonly ILocator Root;

        protected BaseComponent(IPage page, ILocator root) : base(page)
        {
            Root = root;
        }

        public Task<bool> IsVisible() => Root.IsVisibleAsync();

        // Элементы компонента ищутся внутри Root, а не по всей странице.
        protected override Button Button(string selector, string name) => new(Root, selector, name);
        protected override Input Input(string selector, string name) => new(Root, selector, name);
        protected override Label Label(string selector, string name) => new(Root, selector, name);
        protected override ILocator FindAll(string selector) => Root.Locator(selector);
    }
}
