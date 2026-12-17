namespace PlaywrightNUnitProject.project.tests
{
    /// <summary>
    /// Имена категорий — единственное место, где они пишутся строкой.
    /// В тестах используются атрибуты ниже: [Test, Smoke, Regression].
    /// В TestCaseData — константы: .SetCategory(TestCategories.Smoke).
    /// Запуск: dotnet test --filter "Category=smoke".
    /// </summary>
    internal static class TestCategories
    {
        public const string Smoke = "smoke";
        public const string Regression = "regression";
        public const string Now = "now";
    }

    /// <summary>Быстрая проверка основных сценариев.</summary>
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false)]
    internal sealed class SmokeAttribute : CategoryAttribute
    {
        public SmokeAttribute() : base(TestCategories.Smoke) { }
    }

    /// <summary>Полный регресс.</summary>
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false)]
    internal sealed class RegressionAttribute : CategoryAttribute
    {
        public RegressionAttribute() : base(TestCategories.Regression) { }
    }

    /// <summary>Временная метка для тестов, над которыми идёт работа прямо сейчас.</summary>
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false)]
    internal sealed class NowAttribute : CategoryAttribute
    {
        public NowAttribute() : base(TestCategories.Now) { }
    }
}
