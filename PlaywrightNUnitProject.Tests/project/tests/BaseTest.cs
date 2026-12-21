using System.Collections;
using AventStack.ExtentReports;
using log4net;
using Microsoft.Extensions.Configuration;
using NUnit.Framework.Interfaces;
using NUnit.Framework.Internal;
using PlaywrightNUnitProject.project.helpers;

namespace PlaywrightNUnitProject.project.tests
{
    /// <summary>
    /// Новый экземпляр фикстуры на каждый тест: поля playwright/browser/page/extentTest
    /// принадлежат только одному тесту, поэтому тесты фикстуры можно запускать параллельно.
    /// Конфигурация одна на весь класс — она статическая и читается один раз в OneTimeSetUp.
    /// </summary>
    [FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
    internal abstract class BaseTest
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(BaseTest));

        protected static string projectRoot = GlobalSetup.ProjectRoot;

        protected static string browserType;
        protected static string testsiteurl;
        protected static string env;
        protected static bool headless;

        protected IPlaywright playwright;
        protected IBrowser browser;
        protected IPage page;
        protected ExtentTest extentTest;

        private static void CreateConfig()
        {
            string resourcesPath = Path.Combine(AppContext.BaseDirectory, "resources");

            IConfiguration baseConfig = new ConfigurationBuilder()
                .SetBasePath(resourcesPath)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            env = TestContext.Parameters.Get("env")
                  ?? Environment.GetEnvironmentVariable("TEST_ENV")
                  ?? baseConfig["AppSettings:env"]
                  ?? "qa";

            string envFile = $"appsettings.{env}.json";
            if (!File.Exists(Path.Combine(resourcesPath, envFile)))
            {
                Assert.Fail($"Config file '{envFile}' not found for env '{env}'");
            }

            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(resourcesPath)
                .AddJsonFile("appsettings.json", optional: false)
                .AddJsonFile(envFile, optional: false)
                .Build();

            headless = ParseHeadless(TestContext.Parameters.Get("headless")
                                     ?? Environment.GetEnvironmentVariable("HEADLESS"));

            // Браузер: NUnit-параметр "browser" → переменная BROWSER → AppSettings:browser → chrome.
            browserType = TestContext.Parameters.Get("browser")
                          ?? Environment.GetEnvironmentVariable("BROWSER")
                          ?? configuration["AppSettings:browser"]
                          ?? "chrome";
            testsiteurl = configuration["AppSettings:testsiteurl"];
        }

        /// <summary>
        /// Режим браузера задаётся снаружи: NUnit-параметр "headless" → переменная HEADLESS → true.
        /// Принимает true/false/1/0 (регистр не важен); любое другое значение — ошибка конфигурации.
        /// </summary>
        private static bool ParseHeadless(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return true;
            switch (value.Trim().ToLowerInvariant())
            {
                case "true": case "1": return true;
                case "false": case "0": return false;
                default:
                    Assert.Fail($"Invalid headless value '{value}', expected true/false/1/0");
                    return true;
            }
        }

        private async Task<(IBrowser, IPage)> CreateBrowserAndPage(BrowserTypeLaunchOptions launchOptions = null)
        {
            IBrowserType type = browserType?.ToLowerInvariant() switch
            {
                "chrome" => playwright.Chromium,
                "firefox" => playwright.Firefox,
                _ => null
            };
            if (type is null)
            {
                Assert.Fail($"Invalid browser type '{browserType}'");
            }

            // Для chromium всегда полный браузер (в headless — "new headless"), а не облегчённый
            // chromium-headless-shell, который Playwright берёт по умолчанию: на shell carwale.com
            // не показывает баннер согласия на cookies, и тесты падают на CloseCookies.
            if (type == playwright.Chromium)
            {
                launchOptions ??= new BrowserTypeLaunchOptions();
                launchOptions.Channel ??= "chromium";
            }

            IBrowser newBrowser = await type.LaunchAsync(launchOptions);
            IPage newPage = await newBrowser.NewPageAsync(new BrowserNewPageOptions
            {
                ViewportSize = new ViewportSize { Width = 1920, Height = 1080 }
            });
            await newPage.GotoAsync(testsiteurl);
            return (newBrowser, newPage);
        }

        // При InstancePerTestCase NUnit требует, чтобы OneTimeSetUp/OneTimeTearDown были статическими.
        [OneTimeSetUp]
        public static void OneTimeSetUp()
        {
            CreateConfig();
            log.Info($"browser={browserType}, headless={headless}, url={testsiteurl}, env={env}");
        }

        [OneTimeTearDown]
        public static void OneTimeTearDown()
        {
            log.Info("Test execution completed");
        }

        [SetUp]
        public async Task BeforeEach()
        {
            extentTest = GlobalSetup.CreateTest(TestContext.CurrentContext.Test.Name, GetCategories());
            ExtentTestContext.Current = extentTest;   // с этого момента Info-логи идут в узел теста
            log.Info($"Open {testsiteurl} in {browserType}");
            playwright = await Playwright.CreateAsync();
            (browser, page) = await CreateBrowserAndPage(new BrowserTypeLaunchOptions { Headless = headless });
        }

        /// <summary>
        /// Категории теста вместе с унаследованными: у параметризованного теста ([TestCaseSource])
        /// атрибуты метода висят на родительском узле, у класса — на фикстуре. Поэтому идём вверх по Parent.
        /// Только TryGet: индексатор Properties[key] при отсутствии ключа сам добавляет его в словарь,
        /// а родители общие для параллельных тестов — получаем гонку "same key has already been added".
        /// </summary>
        private static string[] GetCategories()
        {
            var categories = new List<string>();
            for (ITest test = TestExecutionContext.CurrentContext.CurrentTest; test != null; test = test.Parent)
            {
                if (test.Properties.TryGet(PropertyNames.Category, out IList values))
                    categories.AddRange(values.Cast<string>());
            }
            return categories.Distinct().ToArray();
        }

        [TearDown]
        public async Task AfterEach()
        {
            TestStatus testStatus = TestContext.CurrentContext.Result.Outcome.Status;
            string message = TestContext.CurrentContext.Result.Message;
            // Debug: в консоль/файл, но не в Extent — там статус ставит AddStatusMarkup.
            log.Debug($"Test finished: {testStatus}{(string.IsNullOrEmpty(message) ? "" : $" — {message}")}");

            try
            {
                if (extentTest != null)
                {
                    ExtentReportHelper.AddStatusMarkup(extentTest, testStatus);
                    if (testStatus == TestStatus.Failed && page != null)
                    {
                        byte[] screenshot = await ScreenshotHelper.CaptureScreenshot(projectRoot, page);
                        string base64 = Convert.ToBase64String(screenshot);
                        extentTest.Fail(message,
                            MediaEntityBuilder.CreateScreenCaptureFromBase64String(base64, TestContext.CurrentContext.Test.Name).Build());
                    }
                }
            }
            finally
            {
                // Закрываем браузер, даже если SetUp упал на полпути или скриншот не снялся.
                if (browser != null) await browser.CloseAsync();
                playwright?.Dispose();
                ExtentTestContext.Current = null;
            }
        }
    }
}
