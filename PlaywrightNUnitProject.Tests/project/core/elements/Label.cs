namespace PlaywrightNUnitProject.project.core.elements
{
    /// <summary>Элемент только для чтения: текст, заголовок, подсказка и т.п.</summary>
    internal class Label : BaseElement
    {
        public Label(IPage page, string selector, string name) : base(page, selector, name) { }
        public Label(ILocator parent, string selector, string name) : base(parent, selector, name) { }
    }
}
