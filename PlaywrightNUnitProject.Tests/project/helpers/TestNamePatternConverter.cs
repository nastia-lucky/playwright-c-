using log4net.Core;
using log4net.Layout.Pattern;

namespace PlaywrightNUnitProject.project.helpers
{
    /// <summary>
    /// Конвертер %test для PatternLayout: имя текущего NUnit-теста.
    /// Нужен, чтобы в консоли/файле различать строки параллельных тестов.
    /// log4net вызывает аппендеры синхронно в потоке логирования, поэтому TestContext здесь актуален.
    /// </summary>
    internal sealed class TestNamePatternConverter : PatternLayoutConverter
    {
        protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
        {
            string name;
            try
            {
                name = TestContext.CurrentContext.Test.Name;
            }
            catch
            {
                name = "-";
            }
            writer.Write(name);
        }
    }
}
