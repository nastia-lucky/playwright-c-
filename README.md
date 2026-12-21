# PlaywrightNUnitProject

UI-автотесты для сайта [carwale.com](https://www.carwale.com/) на **C# (.NET 10) + NUnit 4 + Playwright**.

Внутри: собственный Page Object / Component фреймворк, HTML-отчёты Extent со скриншотами при падении,
логирование шагов через log4net, тестовые данные из Excel, параллельный запуск и выбор окружения.

## Стек

| Что | Чем |
|---|---|
| Язык / платформа | C#, .NET 10 |
| Тест-раннер | NUnit 4 (+ NUnit.Analyzers) |
| Браузерная автоматизация | Microsoft.Playwright |
| Отчёты | ExtentReports (HTML) |
| Логирование | log4net |
| Тестовые данные | EPPlus (Excel `.xlsx`) |
| Конфигурация | Microsoft.Extensions.Configuration.Json |

## Быстрый старт

Нужен установленный [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
# 1. Сборка
dotnet build

# 2. Установка браузеров Playwright (один раз после первой сборки или обновления Playwright)
PlaywrightNUnitProject.Tests/bin/Debug/net10.0/.playwright/node/darwin-x64/node \
  PlaywrightNUnitProject.Tests/bin/Debug/net10.0/.playwright/package/cli.js install chromium firefox

# 3. Запуск всех тестов
dotnet test
```

> Путь к `node` зависит от ОС: `darwin-x64` / `darwin-arm64` (macOS), `linux-x64`, `win32_x64`.
> На Windows можно также использовать `pwsh bin/Debug/net10.0/playwright.ps1 install`.

## Запуск тестов

```bash
dotnet test                                   # все тесты
dotnet test --filter "Name~CheckSearch"       # один тест / группа по имени
dotnet test --filter "Category=smoke"         # по категории: smoke | regression | now
```

### Параметры запуска

Каждый параметр можно задать переменной окружения или NUnit-параметром (параметр приоритетнее).

| Что | Переменная окружения | NUnit-параметр | По умолчанию |
|---|---|---|---|
| Браузер (`chrome` / `firefox`) | `BROWSER=firefox` | `-- 'TestRunParameters.Parameter(name="browser", value="firefox")'` | `browser` из `appsettings.json` → `chrome` |
| Окружение | `TEST_ENV=stage` | `-- 'TestRunParameters.Parameter(name="env", value="stage")'` | `env` из `appsettings.json` → `qa` |
| Headless | `HEADLESS=false` | `-- 'TestRunParameters.Parameter(name="headless", value="false")'` | `true` |
| Число потоков | `TEST_WORKERS=2` | `-- NUnit.NumberOfTestWorkers=2` | число ядер CPU |

Примеры:

```bash
HEADLESS=false dotnet test                    # с видимым браузером
TEST_ENV=stage dotnet test                    # против stage
TEST_WORKERS=1 dotnet test                    # последовательно
BROWSER=firefox dotnet test                   # в Firefox
PWDEBUG=1 dotnet test                         # пошаговая отладка в Playwright Inspector
```

Значения по умолчанию (`browser`, `env`) лежат в `project/resources/appsettings.json`.

> `test.runsettings`, `HEADED=1` и `-- Playwright.BrowserName=...` на эти тесты **не влияют**:
> браузер создаётся вручную в `BaseTest`, а не через `PageTest` из Microsoft.Playwright.NUnit.

## Запуск в Docker

Нужен только Docker — .NET и браузеры уже внутри образа (`Dockerfile` в корне репозитория).

```bash
# сборка образа (повторная сборка после правки тестов — секунды, браузеры берутся из кэша)
docker build -t carwale-tests .

# запуск; все -e и --filter необязательные
docker run --rm --ipc=host --init \
  -e BROWSER=firefox \
  -e TEST_ENV=stage \
  -e TEST_WORKERS=2 \
  -v "$PWD/PlaywrightNUnitProject.Tests/reports:/src/PlaywrightNUnitProject.Tests/reports" \
  -v "$PWD/PlaywrightNUnitProject.Tests/screenshots:/src/PlaywrightNUnitProject.Tests/screenshots" \
  -v "$PWD/PlaywrightNUnitProject.Tests/logs:/src/PlaywrightNUnitProject.Tests/logs" \
  carwale-tests --filter "Category=smoke"
```

- Параметры те же, что при обычном запуске: `BROWSER`, `TEST_ENV`, `TEST_WORKERS`; аргументы после имени образа уходят в `dotnet test`.
- В контейнере браузер всегда headless; `HEADLESS=false` и `PWDEBUG=1` там не работают — для отладки запускайте тесты локально.
- `--ipc=host` и `--init` обязательны: без них Chromium может падать или оставлять зависшие процессы.
- Отчёт, скриншоты и лог появятся в тех же папках, что и при локальном запуске.

## Результаты прогона

После запуска в папке `PlaywrightNUnitProject.Tests/` появляются:

| Папка | Содержимое |
|---|---|
| `reports/Extent<timestamp>.html` | HTML-отчёт: шаги тестов, категории, скриншоты падений |
| `screenshots/` | full-page скриншоты упавших тестов |
| `logs/test-run.log` | подробный лог (DEBUG): каждое действие с локатором |

Все три папки очищаются в начале каждого прогона.

## CI (GitHub Actions)

Workflow `.github/workflows/tests.yml` запускает все тесты в headless-режиме:
- при push в `master`;
- при создании / обновлении PR в `master` (результат виден как статус-чек в PR);
- вручную: вкладка **Actions** → **UI tests** → **Run workflow**.

Результаты:
- **Последний отчёт из `master`** — https://nastia-lucky.github.io/playwright-c-/ (GitHub Pages, публикуется и при упавших тестах);
- **отчёт любого прогона (в т.ч. PR)** — артефакт `test-results` внизу страницы прогона: Extent-отчёт, скриншоты, логи (хранится 14 дней).

## Структура проекта

```
PlaywrightNUnitProject.Tests/project/
├── core/                 # база фреймворка
│   ├── UiObject.cs       #   общий предок страниц и компонентов: Page, логгер, Step(), фабрики элементов
│   ├── BaseComponent.cs  #   компонент с корневым локатором Root
│   ├── elements/         #   обёртки элементов: Button, Input, Label, ElementList
│   └── locators/         #   By (способы поиска) и LocatorResolver
├── pages/                # Page Objects: HomePage, NewCarsPage, UsedCarsPage, CarDetailsPage
├── components/           # виджеты страниц: HeaderMenu, SearchWidget, FillterWindow, ProfileWindow, ...
├── tests/                # тесты + BaseTest, GlobalSetup, TestCategories
├── helpers/              # Extent-отчёт, log4net-аппендер, скриншоты
├── utilities/            # DataUtil — чтение тестовых данных из Excel
└── resources/            # appsettings*.json, log4net.config, testdata.xlsx
```

## Как устроен фреймворк

### Жизненный цикл
- **`GlobalSetup`** — выполняется один раз на прогон: чистит папки результатов, настраивает log4net,
  создаёт Extent-отчёт и сохраняет его в конце.
- **`BaseTest`** — базовый класс тестов: перед каждым тестом запускает браузер и открывает сайт,
  после — закрывает браузер, а при падении делает скриншот и прикладывает его к отчёту.
- Тесты выполняются параллельно; у каждого теста свой экземпляр класса и свой браузер.

### Page Object / Component
- Страница (`BasePage`) собирает компоненты (`HomePage.Menu`, `HomePage.Search`), методы навигации
  возвращают следующую страницу (`SearchCars` → `CarDetailsPage`).
- Компонент (`BaseComponent`) ищет свои элементы внутри корневого локатора `Root`.
- Элементы создаются только через фабрики с явным способом поиска:

```csharp
Input("Min", By.Placeholder, "Min Input");
Button("button|Apply Changes", By.Role, "Apply");   // роль|доступное имя
Label("[data-testid='price']", By.Css, "Price");
```

Доступные `By`: `Css`, `XPath`, `Text`, `ExactText`, `Placeholder`, `Label`, `Role`, `TestId`, `AltText`, `Title`.

### Логирование шагов
- **INFO** — шаг тест-кейса человеческим языком, пишется в начале каждого публичного метода
  страницы/компонента: `Step("Search for car 'BMW'")`. Попадает в Extent-отчёт.
- **DEBUG** — техническое действие с локатором (`Click [Apply] | locator: ...`), пишут сами элементы.
  Попадает в консоль и `logs/test-run.log`.

### Конфигурация окружений
- `appsettings.json` — общие настройки (`browser`, `env` по умолчанию).
- `appsettings.{env}.json` — URL сайта для окружения (`appsettings.qa.json`, `appsettings.stage.json`).
- Новое окружение = новый файл `appsettings.<name>.json`.

### Тестовые данные
`resources/testdata.xlsx`: первая строка листа — названия колонок, каждая следующая — набор параметров теста.
Строки с `runmode = N` пропускаются (тест помечается как Ignored).

### Категории
Категории задаются атрибутами из `tests/TestCategories.cs` и отображаются в отчёте:

```csharp
[Test, Smoke, Regression]
public async Task CheckSearch() { ... }
```

## Добавление нового теста

1. Если нужно — добавить элементы и методы в Page Object / Component (`pages/`, `components/`);
   каждый новый публичный метод начинается с `Step("...")`.
2. Создать тест в `tests/`, унаследовав класс от `BaseTest`.
3. Пометить категориями (`[Test, Smoke]`).
4. Запустить: `dotnet test --filter "Name~ИмяТеста"`.
