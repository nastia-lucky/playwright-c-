using AventStack.ExtentReports;
using log4net.Appender;
using log4net.Core;

namespace PlaywrightNUnitProject.project.helpers
{
    /// <summary>
    /// log4net-аппендер, который пишет сообщения в Extent-узел текущего теста.
    /// Какие уровни сюда попадают, задаётся в log4net.config (threshold = INFO),
    /// поэтому Debug-шаги с локаторами в отчёт не идут — только человекочитаемые Info-шаги.
    /// Уровни мапятся так: INFO → Info, WARN → Warning, ERROR/FATAL → Fail.
    /// Сообщения вне теста (OneTimeSetUp и т.п.) пропускаются: для них нет узла в отчёте.
    /// </summary>
    internal sealed class ExtentAppender : AppenderSkeleton
    {
        protected override void Append(LoggingEvent loggingEvent)
        {
            ExtentTest test = ExtentTestContext.Current;
            if (test is null) return;

            Status status = loggingEvent.Level switch
            {
                var l when l >= Level.Error => Status.Fail,
                var l when l >= Level.Warn => Status.Warning,
                _ => Status.Info
            };

            test.Log(status, loggingEvent.RenderedMessage);
            if (loggingEvent.ExceptionObject is not null)
            {
                test.Log(status, loggingEvent.ExceptionObject);
            }
        }
    }
}
