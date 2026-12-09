namespace PlaywrightNUnitProject.project.core.elements
{
    internal class Button : BaseElement
    {
        public Button(IPage page, string selector, string name) : base(page, selector, name) { }
        public Button(ILocator parent, string selector, string name) : base(parent, selector, name) { }

        public async Task Click()
        {
            Log("Click");
            await Locator.ClickAsync();
        }
    }
}
