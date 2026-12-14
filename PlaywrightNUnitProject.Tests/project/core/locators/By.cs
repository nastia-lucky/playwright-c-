namespace PlaywrightNUnitProject.project.core.locators
{
    /// <summary>
    /// Способ поиска элемента. Передаётся в фабрики UiObject вместе со значением:
    /// Input("Min", By.Placeholder, "Min Budget Input").
    /// Как значение превращается в ILocator — решает <see cref="LocatorResolver"/>.
    /// </summary>
    internal enum By
    {
        /// <summary>CSS-селектор (а также любой селектор Playwright: "//xpath", "text=..." и т.п.).</summary>
        Css,

        /// <summary>XPath. Префикс "xpath=" добавляется автоматически.</summary>
        XPath,

        /// <summary>Видимый текст, поиск по подстроке без учёта регистра.</summary>
        Text,

        /// <summary>Видимый текст, точное совпадение.</summary>
        ExactText,

        /// <summary>Атрибут placeholder у input/textarea (подстрока, без учёта регистра).</summary>
        Placeholder,

        /// <summary>Связанный &lt;label&gt;, aria-labelledby или aria-label.</summary>
        Label,

        /// <summary>ARIA-роль. Значение: "button" или "button|Apply Changes" (роль|доступное имя).</summary>
        Role,

        /// <summary>Атрибут data-testid.</summary>
        TestId,

        /// <summary>Атрибут alt (картинки).</summary>
        AltText,

        /// <summary>Атрибут title.</summary>
        Title
    }
}
