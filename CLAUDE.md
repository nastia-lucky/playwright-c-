# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

UI-автотесты на C# (.NET 10) + NUnit 4 + Playwright против https://www.carwale.com/. Один проект: `PlaywrightNUnitProject.Tests` (решение — `PlaywrightNUnitProject.slnx`).

## Команды

```bash
dotnet build

# установка браузеров (после первой сборки / обновления Playwright)
PlaywrightNUnitProject.Tests/bin/Debug/net10.0/.playwright/node/darwin-x64/node \
  PlaywrightNUnitProject.Tests/bin/Debug/net10.0/.playwright/package/cli.js install chromium firefox

dotnet test                                         # все тесты
dotnet test --filter "Name~CheckSearch"             # один тест / группа
dotnet test --filter "Category=smoke"               # по категории (smoke / regression / now)
TEST_ENV=stage dotnet test                          # другое окружение
dotnet test -- 'TestRunParameters.Parameter(name="env", value="stage")'
PWDEBUG=1 dotnet test                               # Playwright Inspector
HEADLESS=false dotnet test                          # с видимым браузером (по умолчанию headless)
dotnet test -- 'TestRunParameters.Parameter(name="headless", value="false")'
BROWSER=firefox dotnet test                         # другой браузер (по умолчанию из appsettings.json)
TEST_WORKERS=2 dotnet test                          # число параллельных потоков (по умолчанию = число ядер)
dotnet test -- NUnit.NumberOfTestWorkers=2          # то же через параметр адаптера (приоритетнее)
```

Линтера нет; используются только `NUnit.Analyzers` при сборке.

## Архитектура

Код лежит в `PlaywrightNUnitProject.Tests/project/` (namespace `PlaywrightNUnitProject.project.*`). Старая папка `Tests/` с `PageTest` удалена — README в этой части устарел.

**Жизненный цикл запуска**
- `tests/GlobalSetup.cs` — `[SetUpFixture]` **без namespace**, чтобы выполняться один раз на всю сборку. Очищает `reports/` и `screenshots/` в корне тест-проекта (`ProjectRoot` = `bin/Debug/net10.0/../../..`), создаёт общий `ExtentReports` и делает `Flush()` в конце.
- `tests/BaseTest.cs` — свой базовый класс (НЕ `PageTest` из Microsoft.Playwright.NUnit). Браузер создаётся вручную на каждый тест в `[SetUp]`, закрывается в `[TearDown]`; при падении делается full-page скриншот, который встраивается в Extent-отчёт как base64.
- Поэтому `test.runsettings` (BrowserName/Headless) и `HEADED=1` на эти тесты **не влияют**. Браузер: NUnit-параметр `browser` → переменная `BROWSER` → `AppSettings:browser` → `chrome` (`chrome` | `firefox`). Headless: NUnit-параметр `headless` → переменная `HEADLESS` → по умолчанию `true` (допустимо `true/false/1/0`, иное — падение в `OneTimeSetUp`).
- Chrome всегда запускается с `Channel = "chromium"` (полный браузер, в headless — «new headless»). Облегчённый `chromium-headless-shell`, который Playwright берёт по умолчанию, использовать нельзя: на нём carwale.com не показывает баннер cookies, и все тесты падают на `CloseCookies`.

**Конфигурация** (`project/resources/`, копируется в `bin/.../resources/`)
- `appsettings.json` — общие ключи (`browser`, `env` по умолчанию) + `appsettings.{env}.json` с `testsiteurl`.
- Приоритет выбора env: NUnit-параметр `env` → переменная `TEST_ENV` → `AppSettings:env` → `qa`. Нет файла для env — тест падает в `OneTimeSetUp`.

**Page Object / Component модель** (`core/`, `pages/`, `components/`)
- `UiObject` — база для всего: держит `Page`, логгер `Log` (log4net, имя = класс) и `Step(...)` для INFO-шагов. Фабрики элементов `Button/Input/Label` (и списки `Buttons/...`) возвращают обёртки из `core/elements/`. Все элементы Page Object / Component создаются только через эти фабрики (не через сырой `ILocator`); исключение — корневые локаторы компонентов (`Root`). Свойство `page` (lowercase) помечено `[Obsolete]` — использовать `Page`.
- Поиск элементов (`core/locators/`): фабрика принимает значение, способ поиска `By` и название — `Input("Min", By.Placeholder, "Min Input")`, `Button("button|Apply Changes", By.Role, "Apply")`. `By`: `Css, XPath, Text, ExactText, Placeholder, Label, Role, TestId, AltText, Title`; для `Role` значение `"роль"` или `"роль|доступное имя"`. `LocatorResolver` превращает пару в `ILocator` (перегрузки для `IPage` и для родительского `ILocator`). `By` указывается всегда явно, в т.ч. `By.Css`/`By.XPath` (перегрузка без `By` = `By.Css` осталась только для совместимости). Регэксп по тексту — через движок Playwright в CSS: `Button("[data-section-id='...'] >> text=/^bmw$/i", By.Css, ...)`. Единственная точка поиска — `UiObject.Find(by, value)`; `BaseComponent` переопределяет только её, чтобы искать внутри `Root`. Элементы (`BaseElement`) получают готовый `ILocator`, `ElementList` берёт i-й элемент через `Locator.Nth(i)`.
- `BasePage : UiObject` — общие действия страниц (`CloseCookies`, заголовок). Баннер cookies (Google Funding Choices) показывается только из ЕС/UK; `CloseCookies` ждёт его до 10 с и, если его нет (например, в GitHub Actions), пропускает шаг.
- `BaseComponent : UiObject` — виджет с корневым `Root` локатором; локаторы компонента строятся от `Root`.
- Страницы собирают компоненты (`HomePage.Menu`, `HomePage.Search`); методы навигации возвращают следующий Page Object (`SearchCars` → `CarDetailsPage`).

**Отчёты и логирование** (`helpers/`)
- Всё логирование — log4net, конфиг `resources/log4net.config` загружается в `GlobalSetup` (`LogDir` = `<ProjectRoot>/logs`).
- Два уровня шагов:
  - **INFO** — человекочитаемый шаг как в тест-кейсе, без локаторов. Пишется в публичных методах Page Object / Component через `Step("Search for car 'BMW'")`. Новый публичный метод страницы/компонента должен начинаться с `Step(...)`.
  - **DEBUG** — технический шаг с обязательным локатором: пишут `BaseElement` и `ElementList` (`Click [Name] | locator: ... | value: ...`). Полный локатор — `ILocator.Describe()` из `helpers/LocatorExtensions`.
- Аппендеры: Console и File (`logs/test-run.log`) — DEBUG+; `helpers/ExtentAppender` — только INFO+ (threshold в конфиге), пишет в Extent-узел текущего теста (WARN → Warning, ERROR → Fail). `%test` в шаблоне — имя NUnit-теста (`TestNamePatternConverter`).
- `ExtentTestContext.Current` — реестр «ID NUnit-теста → ExtentTest» (`ConcurrentDictionary`), выставляется в `BaseTest.BeforeEach`, снимается в `AfterEach`. Страницы/компоненты его не трогают — только логируют через log4net.
- HTML-отчёт: `PlaywrightNUnitProject.Tests/reports/Extent<timestamp>.html`; скриншоты: `PlaywrightNUnitProject.Tests/screenshots/`; лог: `PlaywrightNUnitProject.Tests/logs/test-run.log`. Все три папки очищаются в начале прогона.

**Тестовые данные**
- `utilities/DataUtil.GetTestDataFromExcel` читает `resources/testdata.xlsx` (EPPlus, лицензия NonCommercial задаётся в статическом конструкторе). Первая строка листа — заголовки колонок; каждая строка → `TestCaseData`. Колонка `runmode = "N"` → тест вызывает `Assert.Ignore`.
- Колонка `browserType` из Excel передаётся в тест, но не используется — браузер берётся из `BROWSER` / конфига.

**Категории тестов** (`tests/TestCategories.cs`)
- Категории задаются атрибутами, а не строками: `[Test, Smoke, Regression]`. Атрибуты наследуют `CategoryAttribute`, имена — константы `TestCategories.Smoke/Regression/Now` (в `TestCaseData` — `.SetCategory(TestCategories.Smoke)`). Новая категория = константа + класс-атрибут в этом файле; `[Category("...")]` строкой не использовать.
- `BaseTest` передаёт категории (включая унаследованные от метода `[TestCaseSource]` и класса) в Extent через `GlobalSetup.CreateTest(name, categories)` под локом. Свойства родителей читать только через `Properties.TryGet` — индексатор `Properties[key]` добавляет ключ и ломается при параллельных тестах.

**Docker** (`Dockerfile`, `.dockerignore` в корне)
- Образ на `mcr.microsoft.com/dotnet/sdk:10.0-noble`; слои: restore → браузеры (сборка проекта без исходников ради `playwright.ps1`, зависит только от csproj) → исходники + build. `ENTRYPOINT` — `dotnet test --no-build`, аргументы после имени образа уходят в него; параметры — `-e BROWSER/TEST_ENV/TEST_WORKERS`, всегда headless.
- Папки `reports/screenshots/logs` подключаются volume-ами, поэтому `GlobalSetup.CleanFolder` очищает содержимое, а не удаляет папку (точку монтирования удалить нельзя).
- Запуск обязательно с `--ipc=host --init`. В CI задача `docker-test` собирает образ (кэш слоёв `type=gha`) и гоняет smoke в контейнере.

## Подводные камни

- Тесты `[Parallelizable]`; `BaseTest` помечен `[FixtureLifeCycle(InstancePerTestCase)]`, поэтому `page`/`browser`/`extentTest` у каждого теста свои. Extent-узел ищется по ID теста, а не через `AsyncLocal` (значение из async `[SetUp]` не доходит до тела теста). Логи из потоков без NUnit-контекста в Extent не попадут.
- `MailSender`, `DBManager` (MySql), `ReadingAppSettings` в `utilities/` сейчас не подключены к основному потоку тестов.
