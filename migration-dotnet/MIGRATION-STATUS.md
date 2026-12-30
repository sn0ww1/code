# BlockLauncher — статус миграции Rust → C#

## Текущая ветка

- Рабочая ветка: `blocklauncher-csharp-migration`.
- Исходная ветка `blocklauncher-base` не изменяется.
- C#-код размещён в `migration-dotnet/`.
- Последняя проверка дерева: **505 C# файлов** и **1116 Rust-файлов** во всём репозитории. Количество файлов не является процентом функциональной готовности.

## Проекты .NET

- `BlockLauncher.Core`
- `BlockLauncher.Shared`
- `BlockLauncher.Storage`
- `BlockLauncher.Minecraft`
- `BlockLauncher.Loaders`
- `BlockLauncher.Networking`
- `BlockLauncher.Backend`
- `BlockLauncher.Desktop`

Основная конфигурация — .NET 8 / C# 12. Desktop использует WPF и WebView2.

## Реализованные основы

### Core / Storage
- Модели игровых экземпляров, путей и настроек.
- SQLite repositories, content sets, links/groups, overrides, content files.
- Состояния синхронизации, наблюдение за файлами, reconciliation и координация изменений.

### Minecraft
- Mojang metadata models/client, версии и манифесты.
- Разбор библиотек и правил, runtime launch arguments/process helpers.
- Базовые этапы установки, прогресс, результаты и ошибки.
- Asset index reader/writer, планирование и скачивание asset objects, проверка SHA-1/размера, объектный store, виртуальные ресурсы и сравнение индексов.
- Java runtime manifest, проверка файлов, скачивание, поиск исполняемого файла, выбор runtime и базовые install plan helpers.

### Loaders
- Общие loader contracts, metadata providers и install coordination.
- Первичные модели и метаданные Fabric, Forge, NeoForge и Quilt.
- Forge/NeoForge profile/archive readers и validators, Quilt profile builder.
- Maven coordinate/path helpers и артефактные модели.

**Ограничения:** полноценная установка всех четырёх загрузчиков ещё не завершена. В частности, выполнение Forge processors, полный NeoForge installer pipeline, разрешение и загрузка всех транзитивных библиотек/natives и end-to-end проверка остаются задачами.

### Networking / Modrinth
- HTTP JSON/download helpers, retry-aware request handling и контроль целостности скачиваний.
- Modrinth project/version/search models и client operations.
- Search facets, фильтрация версий, dependency graph/resolution, cache keys/policy и install selection validation.

### Backend
- Добавлен запускаемый ASP.NET Core host (`Program.cs`).
- Добавлены health/status/version/feature endpoints.
- Добавлена базовая update-check заглушка, которая честно сообщает об отсутствии release feed.
- Feature flags для не реализованных функций по умолчанию выключены.
- Instance sharing, content sync, telemetry, news feed и release feed не перенесены в полноценный рабочий backend.

### Desktop
- Добавлена WPF application entry point и главное окно с WebView2.
- Окно может загрузить локальный `wwwroot/index.html` или URL из `BLOCKLAUNCHER_FRONTEND_URL`.
- Если frontend не собран/не подключён, показывается стартовая страница с пояснением.
- Добавлен ограниченный read-only WebView2 bridge для `launcher.getVersion` и `launcher.getStatus`; сообщения принимаются только от локального frontend или явно настроенного origin. Доступ к файлам, токенам и процессам через bridge не предоставляется.

## Автоматическая сборка

Добавлен workflow `.github/workflows/dotnet-migration-build.yml`:
- Windows runner;
- .NET 8 SDK;
- restore/build Desktop и его project references;
- запуск тестового проекта Minecraft (добавлен в текущем изменении);
- restore/build Backend.

Workflow запускается на push/PR в рабочую ветку и вручную. Проверка `52782843405` завершилась ошибкой компиляции в SQLite repositories. После исправлений запущены проверки `52784987239` и `52791561142`, но они были отменены последующими push до завершения build. Проверка коммита `0f7ae48bdb508bfc10253f5cc0bc2cf1526cfd48` (run `52793379393`) завершилась успешно: Desktop и Backend восстановили зависимости и собраны в Release. Это подтверждает компиляцию выбранных проектов, но не функциональную готовность лаунчера.

## Исправления по результатам CI

- Исправлены дублирующиеся extension methods для преобразования enum в storage values.
- Исправлен порядок полей при чтении `ContentSetSyncStateRecord` из SQLite.
- Исправлено имя свойства в `ForgeVersion`.
- Добавлен контракт `ILoaderCompatibilityService`.
- Добавлена ссылка Minecraft project на Networking project.
- В SQLite instance repositories заменены ошибочные вызовы enum-конвертеров на явные storage mappings.
- Для WPF/WebView2 добавлен ограниченный read-only bridge с проверкой источника сообщения.

## Последние изменения launch pipeline

- Добавлен `LaunchCoordinator`: проверяет launch request/profile, формирует JVM memory/native/classpath arguments, подставляет переданные токены, добавляет пользовательские аргументы и запускает Java через shell-free `ProcessStartInfo`. Он ожидает, что загрузка библиотек/assets/natives и аутентификация уже выполнены вызывающим кодом; сам их пока не устанавливает.

- Добавлен отдельный xUnit-проект `BlockLauncher.Minecraft.Tests` с проверками токенов, памяти, аргументного builder, защиты пути instance и конфигурации Java process. Workflow запускает `dotnet test`.

- `LaunchProcess` теперь непрерывно читает stdout/stderr параллельно, чтобы избежать блокировки Java-процесса при заполнении pipe buffers; строки выдаются через `OutputReceived`.
- `LaunchTokenReplacer` исправлен: поддерживает стандартные `${name}` и `{name}` placeholders, не меняет неизвестные токены.
- `LaunchValidation` проверяет наличие instance directory и Java executable, диапазон памяти и содержимое environment.
- `JavaProcessStartInfo` проверяет executable, рабочую папку, аргументы и имена environment variables; аргументы передаются через `ProcessStartInfo.ArgumentList`, без shell parsing.
- CI для `a487b7a` дошёл до restore; этот запуск был отменён следующим push. Последующий запуск для `08f3d57` ещё выполняется/ожидает завершения. Изменение `c99e2dc` — новее него, поэтому его компиляция пока не подтверждена.

## Что остаётся сделать

1. Расширить unit/integration tests для ключевых сервисов Minecraft, Storage и Loaders.
3. Завершить Minecraft installation pipeline: version manifest → libraries/assets → natives → Java runtime → launch.
4. Довести Fabric/Forge/NeoForge/Quilt до полноценной установки и проверки запуска.
5. Перенести Microsoft account authentication и безопасный token lifecycle.
6. Подключить Vue frontend к WebView2 host bridge и реализовать ограниченный набор команд.
7. Перенести оставшуюся backend business logic и API routes с сохранением совместимости.
8. Сравнить поведение C# реализации с Rust-источником и только после подтверждения parity удалять Rust/Cargo из рабочей ветки.

## Правила готовности

- Не считать модели и интерфейсы полноценной реализацией.
- Не удалять Rust-исходники до переноса и проверки их функциональности.
- Не объявлять сборку успешной без успешного CI/local build.
- Не включать feature flags для функций, которые фактически не работают.
- Сохранять GPL-3.0-only notices и upstream license requirements.
