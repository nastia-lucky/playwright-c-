namespace PlaywrightNUnitProject.project.core.locators
{
    /// <summary>
    /// Превращает пару (<see cref="By"/>, значение) в ILocator.
    /// У IPage и ILocator нет общего интерфейса для GetBy*-методов, поэтому две перегрузки:
    /// от страницы (Page Object) и от родительского локатора (Root компонента).
    /// </summary>
    internal static class LocatorResolver
    {
        private const char RoleNameSeparator = '|';

        /// <summary>Поиск по всей странице.</summary>
        public static ILocator Resolve(IPage page, By by, string value) => by switch
        {
            By.Css         => page.Locator(value),
            By.XPath       => page.Locator(ToXPathSelector(value)),
            By.Text        => page.GetByText(value),
            By.ExactText   => page.GetByText(value, new() { Exact = true }),
            By.Placeholder => page.GetByPlaceholder(value),
            By.Label       => page.GetByLabel(value),
            By.Role        => ResolveRole(value, (role, name) => page.GetByRole(role, new() { Name = name })),
            By.TestId      => page.GetByTestId(value),
            By.AltText     => page.GetByAltText(value),
            By.Title       => page.GetByTitle(value),
            _ => throw new ArgumentOutOfRangeException(nameof(by), by, "Unsupported locator type")
        };

        /// <summary>Поиск внутри родительского локатора.</summary>
        public static ILocator Resolve(ILocator parent, By by, string value) => by switch
        {
            By.Css         => parent.Locator(value),
            By.XPath       => parent.Locator(ToXPathSelector(value)),
            By.Text        => parent.GetByText(value),
            By.ExactText   => parent.GetByText(value, new() { Exact = true }),
            By.Placeholder => parent.GetByPlaceholder(value),
            By.Label       => parent.GetByLabel(value),
            By.Role        => ResolveRole(value, (role, name) => parent.GetByRole(role, new() { Name = name })),
            By.TestId      => parent.GetByTestId(value),
            By.AltText     => parent.GetByAltText(value),
            By.Title       => parent.GetByTitle(value),
            _ => throw new ArgumentOutOfRangeException(nameof(by), by, "Unsupported locator type")
        };

        private static string ToXPathSelector(string value) =>
            value.StartsWith("xpath=", StringComparison.Ordinal) ? value : $"xpath={value}";

        /// <summary>"button|Apply Changes" → (AriaRole.Button, "Apply Changes"); "button" → (AriaRole.Button, null).</summary>
        private static ILocator ResolveRole(string value, Func<AriaRole, string, ILocator> getByRole)
        {
            string[] parts = value.Split(RoleNameSeparator, 2);
            string roleText = parts[0].Trim();
            string name = parts.Length > 1 ? parts[1].Trim() : null;

            if (!Enum.TryParse(roleText, ignoreCase: true, out AriaRole role))
                throw new ArgumentException(
                    $"Unknown ARIA role '{roleText}' in '{value}'. Expected format: \"button\" or \"button|Accessible name\".",
                    nameof(value));

            return getByRole(role, name);
        }
    }
}
