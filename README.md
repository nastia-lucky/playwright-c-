# PlaywrightNUnitProject

UI-автотесты на C# (.NET 10) + NUnit + Playwright.

## Первый запуск

```bash
dotnet build
# установка браузера (PowerShell не нужен)
PlaywrightNUnitProject.Tests/bin/Debug/net10.0/.playwright/node/darwin-x64/node \
  PlaywrightNUnitProject.Tests/bin/Debug/net10.0/.playwright/package/cli.js install chromium
```

## Запуск тестов

```bash
dotnet test --settings PlaywrightNUnitProject.Tests/test.runsettings
```

Полезное:
- с видимым браузером: `HEADED=1 dotnet test`
- другой браузер: `dotnet test -- Playwright.BrowserName=firefox`
- один тест: `dotnet test --filter "Name~HomePage"`
- отладка шагов: `PWDEBUG=1 dotnet test`
- запись кода действий: `.../.playwright/node/darwin-x64/node .../.playwright/package/cli.js codegen https://playwright.dev`

## Структура

- `PlaywrightNUnitProject.Tests/Tests/` — тестовые классы (наследуются от `PageTest`)
- `PlaywrightNUnitProject.Tests/test.runsettings` — настройки браузера, headless, таймауты
