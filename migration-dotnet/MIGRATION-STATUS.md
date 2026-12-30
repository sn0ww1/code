namespace BlockLauncher.Minecraft.Installation; public static class InstallValidation { public static void Validate(InstallRequest request){if(string.IsNullOrWhiteSpace(request.GameDirectory))throw new ArgumentException("Game directory is required.");if(!Metadata.ManifestValidation.IsSafeVersionId(request.VersionId))throw new ArgumentException("Invalid Minecraft version id.");} }

### Minecraft/networking implementation batch

- Added HTTP JSON client contracts and retry-aware request handling, download service contracts and streaming download implementation with SHA-1/SHA-512/size verification, Modrinth client operations for projects, versions and search.
- Added Mojang metadata client and version/asset/library resolution helpers, platform/native and library-rule handling.
- Added Java runtime, launch process/output/environment/argument helpers, plus installation stage/progress/request/result/failure models and atomic install-manifest storage.
- The new files are foundational implementations and domain contracts; full installer orchestration, loader installation (Fabric/Forge/NeoForge/Quilt), Microsoft auth, and integration into the desktop UI remain outstanding. Build/tests have not been run, so compilation and API parity are not claimed.


### Loader migration batch (70 C# files added in this iteration)

- Added loader abstraction contracts, version/compatibility models, metadata HTTP helper, profile writer, loader registry and installation coordinator.
- Added metadata providers for Fabric, Forge promotions, NeoForge Maven metadata and Quilt; added loader-specific version/profile/library models and parsers.
- Added shared installation planning, version selection/cache, artifact path and integrity checks, installation locking, manifest writing, cleanup and state/logging models.
- Important limitation: Fabric/Quilt profile writing is a first-pass profile skeleton; Forge and NeoForge currently have metadata/model foundations rather than complete installer execution. The loader-specific installers do not yet resolve and download every transitive library/native artifact. Do not treat this as full parity with the Rust implementation.
- No .NET build or automated tests have been run in this environment.


## Следующий этап: Fabric profile

- Добавлена загрузка полной launcher metadata Fabric для выбранной версии.
- Профиль Fabric теперь формируется с mainClass из официальных метаданных, а не с жёстко заданным значением.
- В JSON профиля записываются Maven libraries и URL артефактов.
- Добавлены разбор Maven coordinates и безопасная загрузка артефактов во временный файл с проверкой размера/SHA-1 и атомарным переносом.
- Это ещё не полный parity: установка библиотек пока не подключена к Fabric installer как обязательный шаг; нужны дальнейшая интеграция, natives/classifiers и тесты. Сборка не запускалась.


### Дополнительная партия: 100 C# файлов

- Добавлены модели и утилиты для Minecraft assets: asset index, безопасные пути объектов, проверка SHA-1 формата, прогресс и виртуализация ресурсов.
- Добавлены модели Java runtime: платформа, описание файлов runtime, запрос/результат установки и прогресс.
- Расширен слой Modrinth: модели выдачи поиска, детали проекта и версии, зависимости, файлы, фильтры, профиль пользователя и лимиты API.
- Расширены контракты управления экземплярами: группы, фильтрация/сортировка, клонирование, перенос, восстановление и резервное копирование.
- Добавлены backend API DTO: ответы/ошибки/пагинация, health, релизы/обновления, объявления, отчёты и совместные экземпляры.
- Добавлены desktop settings store/validation и состояния навигации, уведомлений, задач, discovery и вкладок экземпляра.
- Исправлены три ошибки в новых типах (переключение выбора экземпляра, определение платформы Java и enum статуса версии).
- Это в основном модели и контракты, а не 100 законченных функций. Сборка и тесты не запускались; совместимость с Rust и интеграция с UI не подтверждены.


### Следующая партия: ещё 100 C# файлов

- Реализован базовый конвейер Minecraft assets: чтение/запись asset index, планирование и параллельная загрузка объектов, проверка SHA-1 и размера, кэширование объектов по хешу, сравнение индексов и копирование виртуальных ресурсов.
- Добавлены Java runtime installer services: проверка путей/метаданных, загрузка файлов с контрольной суммой, атомарное размещение, манифест установки, поиск и проверка установленной Java.
- Расширен Modrinth слой: построение поисковых запросов/facets, фильтрация версий, проверка install selection, порядок зависимостей и API URI helpers.
- Добавлен desktop service слой: навигация, темы, локализация, startup/shutdown tasks, команды, уведомления и задачи UI.
- Добавлены основы чтения installer archives и проверки install profiles Forge/NeoForge, а также Quilt profile builder. Выполнение Forge processors и полная установка NeoForge ещё не реализованы.
- Исправлены найденные при просмотре новые несоответствия типов и namespaces. При этом проект не собирался: возможные ошибки компиляции и runtime поведения ещё не исключены.
- Новая партия содержит 100 C# файлов; суммарно в ветке сейчас 501 C# и 1116 Rust файлов. Количество файлов не равно проценту функционального переноса.
