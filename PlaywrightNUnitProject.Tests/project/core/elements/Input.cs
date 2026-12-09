namespace PlaywrightNUnitProject.project.core.elements
{
    internal class Input : BaseElement
    {
        public Input(IPage page, string selector, string name) : base(page, selector, name) { }
        public Input(ILocator parent, string selector, string name) : base(parent, selector, name) { }

        public async Task Type(string value)
        {
            Log("Type into", value);
            await Locator.FillAsync(value);
        }

        public async Task Clear()
        {
            Log("Clear");
            await Locator.ClearAsync();
        }

        public async Task PressEnter()
        {
            Log("Press Enter in");
            await Locator.PressAsync("Enter");
        }

        public Task<string> GetValue() => Locator.InputValueAsync();
    }
}
