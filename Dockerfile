# UI-тесты carwale.com в контейнере: .NET 10 SDK + Playwright-браузеры (Chromium, Firefox).
#
# Сборка:   docker build -t carwale-tests .
# Запуск:   docker run --rm --ipc=host --init \
#             -v "$PWD/PlaywrightNUnitProject.Tests/reports:/src/PlaywrightNUnitProject.Tests/reports" \
#             -v "$PWD/PlaywrightNUnitProject.Tests/screenshots:/src/PlaywrightNUnitProject.Tests/screenshots" \
#             -v "$PWD/PlaywrightNUnitProject.Tests/logs:/src/PlaywrightNUnitProject.Tests/logs" \
#             carwale-tests --filter "Category=smoke"
#
# Аргументы после имени образа передаются в `dotnet test`.
# Параметры через переменные: -e TEST_ENV=stage, -e TEST_WORKERS=2.
#   --ipc=host — Chromium нужна общая память (/dev/shm), иначе он может падать;
#   --init     — корректно завершает дочерние процессы браузеров.

# Ubuntu 24.04 (noble) — официально поддерживается Playwright для установки зависимостей.
FROM mcr.microsoft.com/dotnet/sdk:10.0-noble

# PLAYWRIGHT_BROWSERS_PATH — браузеры в фиксированной папке вне проекта: их не затрёт пересборка.
# HEADLESS=true — в контейнере нет экрана.
ENV DOTNET_CLI_TELEMETRY_OPTOUT=1 \
    DOTNET_NOLOGO=1 \
    PLAYWRIGHT_BROWSERS_PATH=/ms-playwright \
    HEADLESS=true

WORKDIR /src

# --- Слой 1: восстановление NuGet-пакетов ---
# Копируем только файлы проекта: слой пересобирается лишь при изменении пакетов.
COPY PlaywrightNUnitProject.slnx ./
COPY PlaywrightNUnitProject.Tests/PlaywrightNUnitProject.Tests.csproj PlaywrightNUnitProject.Tests/
RUN dotnet restore PlaywrightNUnitProject.Tests/PlaywrightNUnitProject.Tests.csproj

# --- Слой 2: браузеры Playwright + системные зависимости (самый тяжёлый, ~1 ГБ) ---
# playwright.ps1 появляется в bin только после сборки, поэтому собираем проект без исходников.
# Слой зависит только от csproj: правки тестов его не пересобирают, а при обновлении
# версии Playwright он пересоберётся сам — версии браузеров всегда совпадают с пакетом.
RUN dotnet build PlaywrightNUnitProject.Tests/PlaywrightNUnitProject.Tests.csproj --no-restore \
 && pwsh PlaywrightNUnitProject.Tests/bin/Debug/net10.0/playwright.ps1 install --with-deps chromium firefox \
 && rm -rf /var/lib/apt/lists/*

# --- Слой 3: исходный код и сборка ---
# Конфигурация Debug: GlobalSetup.ProjectRoot вычисляется как bin/Debug/net10.0/../../..
COPY PlaywrightNUnitProject.Tests/ PlaywrightNUnitProject.Tests/
RUN dotnet build PlaywrightNUnitProject.Tests/PlaywrightNUnitProject.Tests.csproj --no-restore

ENTRYPOINT ["dotnet", "test", "PlaywrightNUnitProject.Tests/PlaywrightNUnitProject.Tests.csproj", "--no-build", "--logger", "console;verbosity=normal"]
CMD []
