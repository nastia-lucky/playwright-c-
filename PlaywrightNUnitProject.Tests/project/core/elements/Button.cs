namespace PlaywrightNUnitProject.project.core.elements
{
    internal class Button : BaseElement
    {
        public Button(ILocator locator, string name) : base(locator, name) { }

        public async Task Click()
        {
            Log("Click");
            await Locator.ClickAsync();
        }
    }
}
