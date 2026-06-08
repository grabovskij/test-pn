# PN-Materials — Исправления соответствия ТЗ

## Назначение документа

Пул задач на устранение расхождений между текущей реализацией UI и требованиями из ТЗ. Каждая задача самодостаточна и передаётся агенту по одной, в порядке нумерации.

## Глобальный контекст

- Все задачи бэклога 1–14 и запуска L1–L5 выполнены.
- Backend (WebApi) содержит полный CRUD для материалов (`MaterialsController`), групп (`MaterialGroupsController`) и заявок (`PurchaseRequestsController`).
- В клиенте (`PnMaterials.Client`) реализованы UI-экраны для групп материалов и заявок на закупку, но **отсутствуют** экраны для справочника материалов и отчёта по заявкам.
- Типизированные API-клиенты `IMaterialApiClient` / `MaterialApiClient` уже реализованы в клиенте (задача 10), но не задействованы в UI.
- Паттерн карточки сущности (#536) реализован в `CardViewModelBase` и переиспользуется.
- Верхнее меню реализовано как `MenuBar` в `MainPage.xaml`, но его структура не соответствует ТЗ (#1580).
- Тесты линкуют исходники ViewModel из клиента как linked-файлы (клиент таргетит `net10.0-desktop`, тесты — `net10.0`). Новые ViewModel-файлы нужно добавлять в `PnMaterials.Client.Tests.csproj` аналогично.

## Карта зависимостей

```
F1  (UI справочника материалов: список + карточка)
F2  (Корректировка верхнего меню)                       — зависит от F1
F3  (Создание заявки из карточки материала)              — зависит от F1
F4  (Отчёт по заявкам на закупку: API + UI)             — не зависит от F1–F3
F5  (Финальная корректировка меню: добавить отчёт)       — зависит от F2, F4
```

---

## Задача F1. UI справочника материалов: список и карточка

**Зависимости**: нет (API `MaterialsController` и клиент `IMaterialApiClient` / `MaterialApiClient` уже реализованы).
Dgjh
**Цель**: дать пользователю доступ к справочнику материалов через UI — список материалов и карточка материала с полями из ТЗ (#1578).

**Контекст (из ТЗ, #1578, #1573, #1574, #536)**:

Карточка материала (#1578), поля:
- **Код материала** — 8-значный цифровой код, начинается на «1» (#1573). Заполняется системой, пользователь не вводит. В карточке — только для чтения.
- **Наименование материала** — текстовое поле, **макс. 40 символов**.
- **Описание материала** — текстовое поле, **макс. 200 символов**.
- **Единица измерения** — выбор из списка (#1574): штука, кВт, кг, миллиметр, метр, литр, мм2, м2, м3, л/мин, м3/час. В API передаётся как строковое имя enum `UnitOfMeasure`.
- **Группа материалов** — выбор из списка существующих групп (#1576). В API передаётся как `GroupId` (Guid).

Карточка следует стандартному паттерну #536 (реализован в `CardViewModelBase`):
- Заголовок: код и наименование материала.
- Toolbar: переключение режима просмотр/редактирование, «Сохранить», «Обновить», «Выйти».
- Поля доступны для изменения только в режиме редактирования.
- Код материала недоступен для редактирования (всегда только чтение — присваивается системой).

**Что сделать** (в `PnMaterials.Client`):

1. `StubMaterialApiClient` — in-memory заглушка для `IMaterialApiClient` (по аналогии с `StubMaterialGroupApiClient`), для работы UI без запущенного сервера (fallback).

2. `MaterialListViewModel` (в `ViewModels/`):
   - `ObservableCollection<MaterialDto> Materials` — список материалов.
   - `LoadCommand` — загрузка через `IMaterialApiClient.GetAllAsync()`.
   - `CreateCommand` / `CreateMaterialAction` — навигация к пустой карточке.
   - `OpenMaterial(MaterialDto)` / `OpenMaterialAction` — навигация к карточке по коду.
   - `IsLoading`, `ErrorMessage`, `HasError` — по аналогии с `MaterialGroupListViewModel`.

3. `MaterialCardViewModel` (в `ViewModels/`, наследует `CardViewModelBase`):
   - Свойства: `Code` (string, только чтение), `Name` (string), `Description` (string), `SelectedUnit` (string — имя enum), `SelectedGroupId` (Guid?).
   - `NameError`, `DescriptionError` — ошибки валидации по полям.
   - `Units` — список доступных единиц измерения (статический, из enum `UnitOfMeasure`, человекочитаемые названия на русском).
   - `Groups` — список доступных групп (`ObservableCollection<MaterialGroupDto>`), загружается через `IMaterialGroupApiClient.GetAllAsync()` при инициализации.
   - `IsNew` — режим создания (код ещё не присвоен).
   - `InitializeAsync(string? code = null)`: если `code` передан — загрузка существующего материала; если null — режим создания (пустая форма, `IsEditing = true`).
   - `LoadCoreAsync()` — загрузка материала по коду через `IMaterialApiClient.GetByCodeAsync()`.
   - `SaveCoreAsync()`:
     - Создание: `IMaterialApiClient.CreateAsync(new CreateMaterialDto { Name, Description, Unit, GroupId })`. Код присваивается сервером, отображается в ответе.
     - Обновление: `IMaterialApiClient.UpdateAsync(code, new UpdateMaterialDto { Name, Description, Unit, GroupId })`.
   - Обработка серверных ошибок `validation_error` с маппингом по полям (`name`, `description`).
   - Конструктор принимает `IMaterialApiClient` и `IMaterialGroupApiClient` (для загрузки списка групп).

4. `MaterialListPage.xaml` / `MaterialListPage.xaml.cs` (в `Views/`):
   - Заголовок «Материалы» + кнопка «Создать».
   - Сообщение об ошибке, индикатор загрузки.
   - `ListView` с полями: код, наименование, единица измерения.
   - Клик по элементу → навигация к `MaterialCardPage` с параметром `code`.
   - Кнопка «Создать» → навигация к `MaterialCardPage` без параметра.
   - Получение `IMaterialApiClient` из DI (`App.Services`), fallback на `StubMaterialApiClient`.

5. `MaterialCardPage.xaml` / `MaterialCardPage.xaml.cs` (в `Views/`):
   - Паттерн карточки #536: заголовок (код + наименование), toolbar.
   - Поля:
     - Код материала — `TextBlock` (всегда только чтение).
     - Наименование — `TextBox`, `IsEnabled="{Binding IsEditing}"`, ошибка валидации.
     - Описание — `TextBox`, `IsEnabled="{Binding IsEditing}"`, ошибка валидации.
     - Единица измерения — `ComboBox` с `ItemsSource="{Binding Units}"`, `SelectedItem`, `IsEnabled="{Binding IsEditing}"`.
     - Группа материалов — `ComboBox` с `ItemsSource="{Binding Groups}"`, `SelectedItem`, `IsEnabled="{Binding IsEditing}"`, `DisplayMemberPath="Name"`.
   - `OnNavigatedTo`: если параметр — `string code` → `InitializeAsync(code)`; иначе → `InitializeAsync()`.
   - Получение `IMaterialApiClient` и `IMaterialGroupApiClient` из DI, fallback на стабы.

6. Добавить новые ViewModel-файлы (`MaterialListViewModel.cs`, `MaterialCardViewModel.cs`) как linked-файлы в `PnMaterials.Client.Tests.csproj`.

**Критерии готовности**:
- Список материалов отображается; можно открыть карточку.
- Карточка показывает все 5 полей из ТЗ (#1578).
- Код материала — только для чтения; при создании отображается после сохранения.
- Единица измерения — выбор из фиксированного списка 11 значений.
- Группа материалов — выбор из загруженного списка групп.
- В режиме просмотра поля недоступны для ввода; переключение в редактирование разблокирует.
- «Сохранить» с невалидными данными → ошибка по полям; с валидными → сохраняет.
- `dotnet build` — без ошибок. `dotnet test` — существующие тесты проходят.

**Тесты** (в `PnMaterials.Client.Tests`, API-клиент мокается через NSubstitute):
- `MaterialCardViewModel`: переключение режима; сохранение с валидными данными вызывает API и выходит из edit mode; серверная ошибка `validation_error` отображается по полям; при создании `IsNew = true`, после сохранения `IsNew = false` и `Code` заполнен.

---

## Задача F2. Корректировка верхнего меню

**Зависимости**: задача F1 (нужна страница `MaterialListPage` для навигации).

**Цель**: привести структуру верхнего меню в соответствие с ТЗ (#1580).

**Контекст (из ТЗ, #1580)**:

Требуемая структура:
```
1. Справочники
   ├── Материалы          → MaterialListPage
   └── Группы материалов  → MaterialGroupListPage
2. Отчёты
   └── Отчет по заявкам на закупку  → (заглушка до задачи F4)
```

Текущая (неверная) структура:
```
1. Справочники
   └── Группы материалов
2. Заявки
   └── Заявки на закупку
```

Раздел «Заявки» отсутствует в ТЗ как отдельный пункт меню. По ТЗ (#1575) заявки создаются из карточки материала или через кнопку в меню, а просматриваются через отчёт (#1579).

**Что сделать** (в `MainPage.xaml` / `MainPage.xaml.cs`):

1. Заменить текущую структуру `MenuBar` на:
   ```xml
   <MenuBar>
     <MenuBarItem Title="Справочники">
       <MenuFlyoutItem Text="Материалы" Click="OnMaterialsClick" />
       <MenuFlyoutItem Text="Группы материалов" Click="OnMaterialGroupsClick" />
     </MenuBarItem>
     <MenuBarItem Title="Отчёты">
       <MenuFlyoutItem Text="Отчёт по заявкам на закупку" Click="OnPurchaseRequestReportClick" />
     </MenuBarItem>
   </MenuBar>
   ```
2. В `MainPage.xaml.cs`:
   - `OnMaterialsClick` → `ContentFrame.Navigate(typeof(MaterialListPage))`.
   - `OnMaterialGroupsClick` — без изменений.
   - `OnPurchaseRequestReportClick` — до реализации F4 показать информационное сообщение (например, `ContentDialog` с текстом «Отчёт по заявкам — в разработке») или навигация к заглушке.
3. Удалить раздел «Заявки» из меню. Доступ к списку заявок обеспечивается через отчёт (F4) и через карточку материала (F3).

**Критерии готовности**:
- Меню содержит ровно два раздела: «Справочники» и «Отчёты».
- «Справочники → Материалы» открывает список материалов.
- «Справочники → Группы материалов» работает как раньше.
- «Отчёты → Отчёт по заявкам на закупку» — навигация к странице отчёта (или временная заглушка).
- `dotnet build` — без ошибок. `dotnet test` — все тесты проходят.

**Тесты**: не требуются (UI-навигация).

---

## Задача F3. Создание заявки из карточки материала

**Зависимости**: задача F1 (карточка материала должна существовать).

**Цель**: реализовать создание заявки на закупку из карточки материала по кнопке «Создать заявку», согласно ТЗ (#1575): «Заявка на закупку создается из карточки материала по кнопке "Создать заявку" или из вкладки в верхнем меню по кнопке "Создать заявку"».

**Контекст (из ТЗ, #1575)**:

При создании заявки из карточки материала первая позиция должна быть предзаполнена данными текущего материала:
- **НН материала** = код текущего материала.
- **Наименование материала** = наименование текущего материала (проставляется автоматически по НН).
- **Единица измерения** = единица измерения текущего материала (проставляется автоматически по НН).
- Количество и текст — пустые (заполняются пользователем).

Карточка заявки уже поддерживает режим создания (`InitializeNewAsync()` в `PurchaseRequestCardViewModel`), в том числе редактируемые позиции (`EditableItems`).

**Что сделать**:

1. В `MaterialCardViewModel` (задача F1) добавить:
   - `CreateRequestCommand` (RelayCommand) — доступна, когда материал загружен (код известен).
   - `CreateRequestAction` (Action<string, string, string>?) — callback, устанавливаемый страницей; параметры: `materialCode`, `materialName`, `unit`.

2. В `MaterialCardPage.xaml` добавить кнопку «Создать заявку» в toolbar карточки (после стандартных кнопок #536, через разделитель):
   ```xml
   <Border Width="1" Background="..." Margin="8,0" />
   <Button Content="Создать заявку" Command="{Binding CreateRequestCommand}" />
   ```

3. В `MaterialCardPage.xaml.cs` установить `CreateRequestAction`:
   - Навигация к `PurchaseRequestCardPage` с параметром, содержащим данные материала (код, наименование, единица измерения).
   - Использовать навигационный параметр-объект (например, `MaterialForRequest` record с тремя полями) вместо строки, чтобы отличить «создание по материалу» от «открытие по номеру».

4. В `PurchaseRequestCardPage.xaml.cs` обработать новый тип параметра:
   - Если `e.Parameter` — `string number` → `InitializeAsync(number)` (существующее поведение).
   - Если `e.Parameter` — `MaterialForRequest` → `InitializeNewAsync()` + предзаполнить первую позицию.
   - Если `e.Parameter` — `null` → `InitializeNewAsync()` (существующее поведение).

5. В `PurchaseRequestCardViewModel` добавить метод `InitializeNewWithMaterialAsync(string materialCode, string materialName, string unit)`:
   - Вызывает `InitializeNewAsync()`.
   - Заполняет первую позицию в `EditableItems` переданными данными.

**Критерии готовности**:
- В карточке материала (после загрузки) видна кнопка «Создать заявку».
- Нажатие → открывается карточка заявки в режиме создания, первая позиция предзаполнена (НН, наименование, ед. изм.) данными материала.
- Пользователь может добавить ещё позиции, заполнить количество и сохранить.
- `dotnet build` — без ошибок. `dotnet test` — все тесты проходят.

**Тесты** (в `PnMaterials.Client.Tests`):
- `PurchaseRequestCardViewModel.InitializeNewWithMaterialAsync()`: первая позиция в `EditableItems` содержит переданные код, наименование и единицу измерения.

---

## Задача F4. Отчёт по заявкам на закупку (API + UI)

**Зависимости**: нет.

**Цель**: реализовать экран отчёта с фильтрацией и табличным выводом согласно ТЗ (#1579).

**Контекст (из ТЗ, #1579)**:

Окно выборки (фильтры):
- **Код заявки** — поле для ввода (точное совпадение, многократный выбор: можно ввести несколько кодов).
- **Код материала** — поле для ввода (точное совпадение, многократный выбор).
- **Наименование материала** — поле для ввода (неизвестные значения через `*`, т.е. wildcard / `LIKE`).
- **Дата поставки** — диапазон «с» ___ «по» ___ (два поля дат).
- **Статус заявки** — выбор из списка, возможно условие «не равно».

Столбцы отчёта:
- Код заявки.
- Требуемая дата поставки.
- Статус заявки.

При отсутствии результатов — информационное сообщение: «Заявок по заданным критериям выборки не найдено».

**Что сделать**:

### API (в `PnMaterials.WebApi`):

1. DTO фильтра — в `PnMaterials.Contracts/Dto/`:
   ```csharp
   public sealed class PurchaseRequestFilterDto
   {
       public IReadOnlyList<string>? Numbers { get; init; }
       public IReadOnlyList<string>? MaterialCodes { get; init; }
       public string? MaterialNamePattern { get; init; }  // wildcard '*' → SQL LIKE '%'
       public DateTime? DeliveryDateFrom { get; init; }
       public DateTime? DeliveryDateTo { get; init; }
       public string? Status { get; init; }
       public bool StatusNotEqual { get; init; }  // true = «не равно»
   }
   ```

2. DTO строки отчёта — в `PnMaterials.Contracts/Dto/`:
   ```csharp
   public sealed class PurchaseRequestReportRowDto
   {
       public required string Number { get; init; }
       public required DateTime DeliveryDate { get; init; }
       public required string Status { get; init; }
   }
   ```

3. Метод фильтрации в `IPurchaseRequestRepository` / реализациях:
   - `Task<IReadOnlyList<PurchaseRequest>> FilterAsync(...)` — фильтрация по переданным критериям.
   - In-memory реализация: LINQ-фильтрация по коллекции.
   - EF Core реализация: `IQueryable` с условными `.Where(...)`.
   - Wildcard `*` в наименовании материала → `Contains` / `LIKE`.

4. Эндпоинт в `PurchaseRequestsController`:
   - `POST /api/purchase-requests/report` с телом `PurchaseRequestFilterDto`.
   - Возвращает `ApiResponse<IReadOnlyList<PurchaseRequestReportRowDto>>`.
   - Все фильтры опциональны; если ни один не задан — вернуть все заявки.

### Клиент (в `PnMaterials.Client`):

5. Расширить `IPurchaseRequestApiClient` и реализации:
   - `Task<Result<IReadOnlyList<PurchaseRequestReportRowDto>>> GetReportAsync(PurchaseRequestFilterDto filter)`.

6. `PurchaseRequestReportViewModel` (в `ViewModels/`):
   - Свойства фильтров: `NumbersText` (string, через запятую), `MaterialCodesText` (string), `MaterialNamePattern` (string), `DeliveryDateFrom` (DateTime?), `DeliveryDateTo` (DateTime?), `SelectedStatus` (string?), `IsStatusNotEqual` (bool).
   - `SearchCommand` — собирает `PurchaseRequestFilterDto` из свойств, вызывает `GetReportAsync()`.
   - `Results` — `ObservableCollection<PurchaseRequestReportRowDto>`.
   - `NoResultsMessage` — «Заявок по заданным критериям выборки не найдено» (видимо, когда `Results.Count == 0` после поиска).
   - `IsLoading`, `ErrorMessage`.

7. `PurchaseRequestReportPage.xaml` / `.xaml.cs` (в `Views/`):
   - Верхняя часть — форма фильтров:
     - Код заявки — `TextBox` (ввод нескольких через запятую).
     - Код материала — `TextBox` (ввод нескольких через запятую).
     - Наименование материала — `TextBox` (поддержка `*` как wildcard).
     - Дата поставки «с» — `CalendarDatePicker`; «по» — `CalendarDatePicker`.
     - Статус заявки — `ComboBox` (СЗДН/ВРБТ/ВПЛН/УДЛН + пустой = все) + `CheckBox` «не равно».
     - Кнопка «Найти» (`SearchCommand`).
   - Нижняя часть — таблица результатов (`ListView` / `DataGrid`):
     - Столбцы: код заявки, требуемая дата поставки, статус заявки.
   - При пустом результате: текст «Заявок по заданным критериям выборки не найдено».

8. Добавить новые ViewModel-файлы как linked-файлы в `PnMaterials.Client.Tests.csproj`.

**Критерии готовности**:
- Эндпоинт `POST /api/purchase-requests/report` возвращает отфильтрованные заявки.
- Фильтрация по каждому критерию работает (код заявки, код материала, наименование с wildcard, диапазон дат, статус с «не равно»).
- UI: форма фильтров → кнопка «Найти» → таблица результатов.
- При пустом результате отображается сообщение.
- `dotnet build` — без ошибок. `dotnet test` — все тесты проходят.

**Тесты**:
- API (`PnMaterials.WebApi.Tests`): фильтрация по коду заявки возвращает только совпадения; фильтрация по статусу с «не равно» исключает указанный статус; wildcard `*` в наименовании материала работает; пустой фильтр возвращает все заявки.
- Клиент (`PnMaterials.Client.Tests`): `PurchaseRequestReportViewModel` — после поиска с результатами `Results` не пуст; после поиска без результатов отображается сообщение.

---

## Задача F5. Финальная корректировка меню: добавить отчёт

**Зависимости**: задачи F2, F4.

**Цель**: заменить заглушку пункта «Отчёт по заявкам на закупку» в меню на реальную навигацию к странице отчёта.

**Что сделать** (в `MainPage.xaml.cs`):

1. Заменить заглушку `OnPurchaseRequestReportClick` на навигацию:
   ```csharp
   ContentFrame.Navigate(typeof(PurchaseRequestReportPage));
   ```

**Критерии готовности**:
- «Отчёты → Отчёт по заявкам на закупку» открывает страницу отчёта с фильтрами.
- `dotnet build` — без ошибок.

**Тесты**: не требуются (UI-навигация).

---

## Сводка

| Задача | Суть | Затрагивает |
|---|---|---|
| F1 | UI справочника материалов (список + карточка) | Client: ViewModels, Views, StubMaterialApiClient |
| F2 | Корректировка верхнего меню | Client: MainPage.xaml/cs |
| F3 | Создание заявки из карточки материала | Client: MaterialCardViewModel, PurchaseRequestCardViewModel |
| F4 | Отчёт по заявкам (API + UI) | Contracts, WebApi, Infrastructure, Client |
| F5 | Меню: подключить отчёт | Client: MainPage.xaml.cs |
