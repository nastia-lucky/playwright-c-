using System.Collections.Concurrent;
using AventStack.ExtentReports;

namespace PlaywrightNUnitProject.project.helpers
{
    /// <summary>
    /// Реестр «текущий NUnit-тест → его узел в Extent-отчёте».
    /// BaseTest регистрирует узел в [SetUp] и снимает в [TearDown]; ExtentAppender (log4net)
    /// по нему понимает, в какой узел писать сообщение.
    /// Ключ — ID NUnit-теста: он одинаков в SetUp, теле теста и TearDown, и NUnit сам
    /// доставляет его в каждый поток, поэтому параллельные тесты пишут каждый в свой узел.
    /// (AsyncLocal не подходит: значение, выставленное в async [SetUp], не доходит до тела теста.)
    /// </summary>
    internal static class ExtentTestContext
    {
        private static readonly ConcurrentDictionary<string, ExtentTest> Tests = new();

        private static string CurrentTestId => TestContext.CurrentContext.Test.ID;

        public static ExtentTest Current
        {
            get => Tests.TryGetValue(CurrentTestId, out var test) ? test : null;
            set
            {
                if (value is null) Tests.TryRemove(CurrentTestId, out _);
                else Tests[CurrentTestId] = value;
            }
        }
    }
}
