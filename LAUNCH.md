# PN-Materials — Запуск прототипа (финальные задачи)

## Назначение документа

Бэклог задач для вывода прототипа в рабочее состояние: MSSQL в Docker, WebApi поверх EF Core, клиент на Uno Platform — всё запускается одной последовательностью команд. Задачи самодостаточны и передаются агенту по одной.

## Глобальный контекст

- Все задачи бэклога 1–14 выполнены. В `PnMaterials.Infrastructure` реализованы как in-memory, так и EF Core реализации репозиториев за одними интерфейсами.
- Переключение между реализациями — через DI: `AddEfCoreInfrastructure(connectionString)` в `ServiceCollectionExtensions.cs`.
- Миграция EF Core (`InitialCreate`) уже создана в `src/PnMaterials.Infrastructure/Data/Migrations/`.
- Целевая СУБД: Microsoft SQL Server 2019 (образ `mcr.microsoft.com/mssql/server:2019-latest`).
- WebApi: ASP.NET Core 10.0, запускается локально через `dotnet run` и подключается к MSSQL в Docker.
- Клиент: Uno Platform на .NET 10.0, запускается локально, обращается к WebApi по HTTP.
- Среда разработки: macOS (arm64). Образ MSSQL для arm64 — `mcr.microsoft.com/azure-sql-edge:latest` (совместим с T-SQL, поддерживает EF Core миграции; полноценный `mssql/server` — только amd64).

## Карта зависимостей

```
L1  (Docker-окружение: docker-compose + MSSQL)
L2  (Переключение WebApi на EF Core + connection string)           — зависит от L1
L3  (Применение миграции к БД)                                      — зависит от L1, L2
L4  (Клиент: workload, base URL, проверка запуска)                  — зависит от L2 (WebApi должен быть запускаем)
L5  (README: инструкции запуска)                                    — зависит от L1–L4
```

---

## Задача L1. Docker-окружение: MSSQL в контейнере

**Зависимости**: нет.

**Цель**: одной командой `docker compose up -d` поднять экземпляр SQL Server, доступный для WebApi на `localhost:1433`.

**Что сделать** (в корне репозитория):
1. Создать файл `docker-compose.yml`:
   - Сервис `mssql`:
     - Образ: `mcr.microsoft.com/azure-sql-edge:latest` (arm64-совместимый; если хост amd64 — можно заменить на `mcr.microsoft.com/mssql/server:2019-latest`).
     - Переменные окружения: `ACCEPT_EULA=Y`, `MSSQL_SA_PASSWORD=Passw0rd!Dev` (только для локальной разработки).
     - Порты: `1433:1433`.
     - Volume: `mssql-data:/var/opt/mssql` (именованный, для сохранения данных между перезапусками).
     - Healthcheck: `CMD-SHELL /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P "$$MSSQL_SA_PASSWORD" -Q "SELECT 1" || exit 1` с интервалом 10 с, timeout 5 с, retries 5. Если `sqlcmd` недоступен в образе (Azure SQL Edge) — использовать `/opt/mssql-tools*/bin/sqlcmd` или пропустить healthcheck и полагаться на retry логику EF Core при старте.
   - Секция `volumes`: объявить `mssql-data`.
2. Создать файл `.env` **рядом с docker-compose.yml** (добавить в `.gitignore`):
   - `SA_PASSWORD=Passw0rd!Dev` — единое место для пароля, на которое ссылается compose через `${SA_PASSWORD}`.
3. Добавить в `.gitignore` (если отсутствует): строку `.env`.

**Критерии готовности**:
- `docker compose up -d` запускает контейнер; через 10–15 секунд порт 1433 отвечает.
- `docker compose down` останавливает; `docker compose down -v` удаляет том.
- Пароль SA не захардкожен в `docker-compose.yml` (берётся из `.env` или переменной окружения).

**Тесты**: не требуются (инфраструктурная задача). Проверка: `docker compose ps` показывает статус `running` / `healthy`.

---

## Задача L2. Переключение WebApi на EF Core

**Зависимости**: задача L1.

**Цель**: WebApi стартует с `PnMaterialsDbContext` → SQL Server вместо in-memory хранилища.

**Контекст**: в `Program.cs` уже есть закомментированный вызов `builder.Services.AddEfCoreInfrastructure(...)`. Нужно сделать переключение управляемым через конфигурацию (appsettings), а не через ручное комментирование.

**Что сделать** (в `PnMaterials.WebApi`):
1. В `appsettings.Development.json` добавить:
   ```json
   {
     "ConnectionStrings": {
       "PnMaterials": "Server=localhost,1433;Database=PnMaterials;User Id=sa;Password=Passw0rd!Dev;TrustServerCertificate=True"
     },
     "UseEfCore": true
   }
   ```
2. В `Program.cs` заменить блок регистрации репозиториев на условный:
   ```csharp
   if (builder.Configuration.GetValue<bool>("UseEfCore"))
   {
       builder.Services.AddEfCoreInfrastructure(
           builder.Configuration.GetConnectionString("PnMaterials")!);
   }
   else
   {
       // In-memory (текущий код: генераторы + репозитории как singleton)
   }
   ```
   Таким образом, установив `"UseEfCore": false`, можно вернуться к in-memory без пересборки.
3. Убедиться, что `appsettings.Development.json` **не** добавлен в `.gitignore` (он не содержит production-секретов; пароль — только для локального Docker-окружения из задачи L1).

**Критерии готовности**:
- При `"UseEfCore": true` и запущенном MSSQL (задача L1): WebApi стартует без ошибок (`dotnet run`). Эндпоинты возвращают пустые списки (БД пуста после миграции).
- При `"UseEfCore": false`: WebApi работает как раньше (in-memory).
- `dotnet build` — без ошибок и предупреждений.
- Существующие тесты (`dotnet test`) проходят (тесты используют `WebApplicationFactory`, который по умолчанию подхватывает appsettings; убедиться, что тесты не требуют реального SQL Server — при необходимости переопределить `UseEfCore=false` в тестовом окружении).

**Тесты**: убедиться, что `dotnet test` проходит без SQL Server (тесты должны работать с in-memory; при необходимости добавить `appsettings.Testing.json` с `"UseEfCore": false` или переопределить в `WebApplicationFactory`).

---

## Задача L3. Применение миграции к базе данных

**Зависимости**: задачи L1, L2.

**Цель**: после `docker compose up -d` база `PnMaterials` создаётся и содержит все таблицы, sequences и ограничения из миграции `InitialCreate`.

**Что сделать**:
1. Убедиться, что Docker-контейнер MSSQL запущен и порт 1433 доступен.
2. Из корня репозитория выполнить:
   ```bash
   dotnet ef database update \
     --project src/PnMaterials.Infrastructure \
     --startup-project src/PnMaterials.WebApi
   ```
   Команда использует connection string из `appsettings.Development.json` (задача L2).
3. Проверить результат: подключиться к БД (например, через `sqlcmd` из контейнера или Azure Data Studio) и убедиться в наличии таблиц: `MaterialGroups`, `Materials`, `PurchaseRequests`, `PurchaseRequestItems`, `__EFMigrationsHistory`; sequences: `MaterialCodeSequence`, `RequestNumberSequence`.
4. (Опционально) Добавить в `Program.cs` автоматическое применение миграций при старте в Development-окружении:
   ```csharp
   if (app.Environment.IsDevelopment())
   {
       using var scope = app.Services.CreateScope();
       var db = scope.ServiceProvider.GetService<PnMaterialsDbContext>();
       db?.Database.Migrate();
   }
   ```
   Это избавляет от ручного запуска `dotnet ef database update` при каждом свежем `docker compose up -d`. Обернуть в `GetService` (а не `GetRequiredService`), чтобы не падало в режиме in-memory (когда DbContext не зарегистрирован).

**Критерии готовности**:
- После выполнения команды (или автомиграции при старте): `SELECT * FROM __EFMigrationsHistory` возвращает строку `InitialCreate`.
- Таблицы содержат корректные ограничения (проверяемо через `sp_help 'Materials'` или аналог): `Name nvarchar(40) NOT NULL`, `Code nchar(8)`, `Number nchar(10)` и т.д.
- `SELECT NEXT VALUE FOR MaterialCodeSequence` возвращает `10000000`.
- `SELECT NEXT VALUE FOR RequestNumberSequence` возвращает `5000000000`.

**Тесты**: не требуются (инфраструктурная задача; проверка — ручная или через curl к API после старта).

---

## Задача L4. Клиент: проверка сборки, workload и настройка base URL

**Зависимости**: задача L2 (WebApi должен быть запускаем, чтобы клиент мог к нему обратиться).

**Цель**: клиент на Uno Platform собирается, запускается и успешно обращается к WebApi на localhost.

**Контекст**: проект `PnMaterials.Client` уже компилируется (проверено в задаче 14). Нужно убедиться, что он запускается как desktop-приложение и что base URL WebApi корректно настроен.

**Что сделать**:
1. Проверить наличие Uno Platform workload:
   ```bash
   dotnet workload list
   ```
   Если `uno-platform` отсутствует — установить:
   ```bash
   dotnet workload install uno-platform
   ```
   Если workload не требуется для desktop-таргета (net10.0-desktop) — пропустить.
2. Найти в `PnMaterials.Client` место, где задаётся базовый адрес WebApi (обычно при регистрации `HttpClient` — искать `BaseAddress`, `HttpClient`, или конфигурацию в `App.xaml.cs` / DI-регистрации). Убедиться, что адрес указывает на `http://localhost:5000` (или `https://localhost:5001` — в зависимости от того, как стартует WebApi).
   - Если base URL захардкожен — вынести в конфигурацию (`appsettings.json` клиента или константу, доступную для изменения).
   - Если base URL уже настраиваем — задать значение `http://localhost:5000`.
3. Запустить WebApi: `dotnet run --project src/PnMaterials.WebApi`.
4. В отдельном терминале запустить клиент:
   ```bash
   dotnet run --project src/PnMaterials.Client/PnMaterials.Client
   ```
5. Убедиться, что окно приложения открывается и экран списка групп материалов загружается (список может быть пуст — это нормально для пустой БД).

**Критерии готовности**:
- `dotnet build` клиента проходит без ошибок.
- Клиент запускается, отображает UI.
- При запущенном WebApi: навигация к списку групп → получаем ответ (пустой список или данные).
- При недоступном WebApi: клиент показывает ошибку соединения (не падает с необработанным исключением).

**Тесты**: существующие тесты клиента (`PnMaterials.Client.Tests`) продолжают проходить.

---

## Задача L5. README: инструкции запуска

**Зависимости**: задачи L1–L4 (все шаги известны и проверены).

**Цель**: обновить `README.md` — раздел «Как запустить» должен содержать пошаговую инструкцию, достаточную для запуска прототипа с нуля на чистой машине (macOS, .NET 10 SDK установлен).

**Что сделать** (в `README.md`):
1. Заменить заглушку в разделе «Как запустить» на реальные инструкции:
   ```markdown
   ## Как запустить

   ### Предварительные требования
   - .NET 10.0 SDK
   - Docker Desktop (для MSSQL)
   - (опционально) Uno Platform workload: `dotnet workload install uno-platform`

   ### 1. Поднять базу данных
   ```bash
   docker compose up -d
   ```
   Дождаться готовности (~10 сек). Проверка: `docker compose ps` → статус `running`.

   ### 2. Применить миграцию (только при первом запуске)
   ```bash
   dotnet ef database update \
     --project src/PnMaterials.Infrastructure \
     --startup-project src/PnMaterials.WebApi
   ```

   ### 3. Запустить WebApi
   ```bash
   dotnet run --project src/PnMaterials.WebApi
   ```
   API доступен на `http://localhost:5000` (или `https://localhost:5001`).

   ### 4. Запустить клиент (в отдельном терминале)
   ```bash
   dotnet run --project src/PnMaterials.Client/PnMaterials.Client
   ```

   ### Запуск тестов
   ```bash
   dotnet test
   ```

   ### Остановка
   ```bash
   docker compose down      # остановить MSSQL (данные сохранены)
   docker compose down -v   # остановить и удалить данные
   ```
   ```
2. Убедиться, что раздел «Замечание по стеку» обновлён: убрать упоминание «Flutter-разработчик» (если оно устарело) или пометить, что реализация выполнена на целевом стеке (.NET 10 / ASP.NET Core / EF Core / Uno Platform).
3. В разделе «Что реализовано в коде» добавить пункт: «Реальная персистентность через EF Core 10 + MSSQL (задача 14), переключаемая через конфигурацию».

**Критерии готовности**:
- Следуя инструкциям из README на чистой машине (с установленным .NET 10 SDK и Docker), пользователь может запустить прототип за 5 команд.
- Все упоминаемые команды корректны и проверены.
- Раздел «Как запустить» не содержит заглушек и placeholder'ов.

**Тесты**: не требуются.

---

## Сводка

| Задача | Суть | Ориентировочно |
|---|---|---|
| L1 | Docker + MSSQL | docker-compose.yml, .env |
| L2 | Переключение WebApi на EF Core | Program.cs + appsettings |
| L3 | Применение миграции | 1 команда + опц. автомиграция |
| L4 | Клиент: workload + base URL + запуск | проверка / настройка |
| L5 | README с инструкциями | обновление документации |
