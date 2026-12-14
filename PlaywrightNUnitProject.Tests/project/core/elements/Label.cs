namespace PlaywrightNUnitProject.project.core.elements
{
    /// <summary>Элемент только для чтения: текст, заголовок, подсказка и т.п.</summary>
    internal class Label : BaseElement
    {
        public Label(ILocator locator, string name) : base(locator, name) { }
    }
}
