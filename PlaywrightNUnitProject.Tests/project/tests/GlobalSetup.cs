using System.Reflection;
using AventStack.ExtentReports;
using log4net;
using log4net.Config;
using PlaywrightNUnitProject.project.helpers;

// Класс без namespace => NUnit выполняет его ОДИН раз на весь запуск,
// для всех тестов сборки независимо от их namespace.
[SetUpFixture]
internal class GlobalSetup
{
    public static readonly string ProjectRoot =
        Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));

    public static ExtentReports Extent { get; private set; }

    private static readonly Lock ExtentLock = new();

    /// <summary>
    /// ExtentReports не потокобезопасен при создании тестов и назначении категорий
    /// (общий Dictionary внутри отчёта) — делаем и то и другое под локом.
    /// </summary>
    internal static ExtentTest CreateTest(string name, params string[] categories)
    {
        lock (ExtentLock)
        {
            ExtentTest test = Extent.CreateTest(name);
            if (categories.Length > 0) test.AssignCategory(categories);
            return test;
        }
    }

    [OneTimeSetUp]
    public void BeforeAllTests()
    {
        CleanFolder("reports");
        CleanFolder("screenshots");
        CleanFolder("logs");
        ConfigureLog4Net();

        Extent = ExtentReportHelper.CreateExtentReportInstance(ProjectRoot);
    }

    [OneTimeTearDown]
    public void AfterAllTests()
    {
        Extent?.Flush();
        LogManager.Shutdown();   // дописывает буферы и закрывает файл лога
    }

    /// <summary>
    /// Загружает resources/log4net.config. LogDir подставляется в путь файлового аппендера,
    /// поэтому лог лежит рядом с reports/ и screenshots/, а не в bin/.
    /// </summary>
    private static void ConfigureLog4Net()
    {
        GlobalContext.Properties["LogDir"] = Path.Combine(ProjectRoot, "logs");
        var configFile = new FileInfo(Path.Combine(AppContext.BaseDirectory, "resources", "log4net.config"));
        if (!configFile.Exists)
        {
            throw new FileNotFoundException("log4net config not found", configFile.FullName);
        }
        XmlConfigurator.Configure(LogManager.GetRepository(Assembly.GetExecutingAssembly()), configFile);
    }

    /// <summary>
    /// Очищает содержимое папки, саму папку не удаляет: в Docker reports/screenshots/logs
    /// подключены с хоста (volume), и удалить точку монтирования нельзя ("Device or resource busy").
    /// </summary>
    private static void CleanFolder(string folderName)
    {
        var dir = new DirectoryInfo(Path.Combine(ProjectRoot, folderName));
        dir.Create();
        foreach (FileInfo file in dir.GetFiles())
        {
            file.Delete();
        }
        foreach (DirectoryInfo subDir in dir.GetDirectories())
        {
            subDir.Delete(recursive: true);
        }
    }
}
