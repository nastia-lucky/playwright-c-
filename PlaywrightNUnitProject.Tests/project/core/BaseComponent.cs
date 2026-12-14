using PlaywrightNUnitProject.project.core.locators;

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
        protected override ILocator Find(By by, string value) => LocatorResolver.Resolve(Root, by, value);
    }
}
