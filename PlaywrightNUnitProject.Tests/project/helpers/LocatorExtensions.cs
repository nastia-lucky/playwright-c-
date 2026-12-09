namespace PlaywrightNUnitProject.project.helpers
{
    internal static class LocatorExtensions
    {
        /// <summary>
        /// Полная цепочка локатора (с учётом Root компонента, nth и т.п.) для Debug-логов:
        /// Locator("[data-section-id='car-search-widget']").Locator("input[aria-label='Input field']").
        /// Старые версии Playwright печатали "Locator@selector" — этот префикс срезается.
        /// </summary>
        public static string Describe(this ILocator locator)
        {
            const string prefix = "Locator@";
            string text = locator.ToString() ?? string.Empty;
            return text.StartsWith(prefix, StringComparison.Ordinal) ? text[prefix.Length..] : text;
        }
    }
}
