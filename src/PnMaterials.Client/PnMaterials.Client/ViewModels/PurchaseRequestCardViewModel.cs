using System.Collections.ObjectModel;
using PnMaterials.Client.Services.Api;
using PnMaterials.Contracts;
using PnMaterials.Contracts.Dto;

namespace PnMaterials.Client.ViewModels;

/// <summary>
/// Редактируемая позиция заявки (для режима создания).
/// </summary>
public sealed class EditableItem : ObservableObject
{
    private string _materialCode = string.Empty;
    private string _materialName = string.Empty;
    private string _unit = "Piece";
    private decimal _quantity;
    private string? _note;

    public string MaterialCode { get => _materialCode; set => SetProperty(ref _materialCode, value); }
    public string MaterialName { get => _materialName; set => SetProperty(ref _materialName, value); }
    public string Unit { get => _unit; set => SetProperty(ref _unit, value); }
    public decimal Quantity { get => _quantity; set => SetProperty(ref _quantity, value); }
    public string? Note { get => _note; set => SetProperty(ref _note, value); }
}

/// <summary>
/// ViewModel карточки заявки на закупку.
/// Загрузка, редактирование даты поставки, управление статусом через контекстные кнопки.
/// </summary>
public sealed class PurchaseRequestCardViewModel : CardViewModelBase
{
    private readonly IPurchaseRequestApiClient _apiClient;

    private string? _number;
    private string _createdAtDisplay = string.Empty;
    private DateTime _deliveryDate;
    private string _status = string.Empty;
    private IReadOnlyList<PurchaseRequestItemDto> _items = Array.Empty<PurchaseRequestItemDto>();
    private string? _deliveryDateError;

    // Аббревиатуры статусов (дублирование из Domain, т.к. Client не ссылается на Domain)
    private static readonly Dictionary<string, string> StatusAbbreviations = new()
    {
        ["Created"] = "СЗДН",
        ["InProgress"] = "ВРБТ",
        ["Purchased"] = "ВПЛН",
        ["Deleted"] = "УДЛН",
    };

    private static readonly Dictionary<string, string> StatusFullNames = new()
    {
        ["Created"] = "Создана, но не передана в отдел снабжения",
        ["InProgress"] = "Запущена в работу",
        ["Purchased"] = "Закупка осуществлена",
        ["Deleted"] = "Заявка удалена",
    };

    // Подписи контекстной кнопки «вперёд» по статусу
    private static readonly Dictionary<string, string> ForwardLabels = new()
    {
        ["Created"] = "Направить в закупку",
        ["InProgress"] = "Закуплено",
    };

    // Целевой статус контекстной кнопки «вперёд»
    private static readonly Dictionary<string, string> ForwardTargets = new()
    {
        ["Created"] = "InProgress",
        ["InProgress"] = "Purchased",
    };

    // Статусы, из которых доступна кнопка «Удалить» (→ Deleted)
    private static readonly HashSet<string> DeleteAllowedFrom = new() { "Created", "InProgress", "Purchased" };

    public PurchaseRequestCardViewModel(IPurchaseRequestApiClient apiClient)
    {
        _apiClient = apiClient;
        ForwardCommand = new RelayCommand(ExecuteForwardAsync, () => IsForwardAvailable);
        DeleteStatusCommand = new RelayCommand(ExecuteDeleteAsync, () => IsDeleteAvailable);
        ReturnToWorkCommand = new RelayCommand(ExecuteReturnToWorkAsync, () => IsReturnToWorkAvailable);
        RestoreCommand = new RelayCommand(ExecuteRestoreAsync, () => IsRestoreAvailable);
        AddItemCommand = new RelayCommand(AddItemAsync);
    }

    // --- Режим создания ---

    public bool IsNew => _number is null;
    public bool IsExisting => !IsNew;

    public ObservableCollection<EditableItem> EditableItems { get; } = new();
    public RelayCommand AddItemCommand { get; }

    public void RemoveItem(EditableItem item) => EditableItems.Remove(item);

    // --- Свойства данных ---

    public string Number => _number ?? string.Empty;

    public string CreatedAtDisplay
    {
        get => _createdAtDisplay;
        private set => SetProperty(ref _createdAtDisplay, value);
    }

    public DateTime DeliveryDate
    {
        get => _deliveryDate;
        set
        {
            if (SetProperty(ref _deliveryDate, value))
                OnPropertyChanged(nameof(DeliveryDateOffset));
        }
    }

    /// <summary>Адаптер для CalendarDatePicker (DateTimeOffset?).</summary>
    public DateTimeOffset? DeliveryDateOffset
    {
        get => _deliveryDate == default ? null : new DateTimeOffset(_deliveryDate);
        set
        {
            if (value.HasValue)
                DeliveryDate = value.Value.DateTime;
        }
    }

    public string Status
    {
        get => _status;
        private set
        {
            if (SetProperty(ref _status, value))
            {
                OnPropertyChanged(nameof(StatusDisplay));
                OnPropertyChanged(nameof(ForwardButtonLabel));
                OnPropertyChanged(nameof(IsForwardAvailable));
                OnPropertyChanged(nameof(IsDeleteAvailable));
                OnPropertyChanged(nameof(IsReturnToWorkAvailable));
                OnPropertyChanged(nameof(IsRestoreAvailable));
                ForwardCommand.RaiseCanExecuteChanged();
                DeleteStatusCommand.RaiseCanExecuteChanged();
                ReturnToWorkCommand.RaiseCanExecuteChanged();
                RestoreCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string StatusDisplay =>
        StatusAbbreviations.TryGetValue(_status, out var abbr)
            ? $"{abbr} — {StatusFullNames.GetValueOrDefault(_status, _status)}"
            : _status;

    public IReadOnlyList<PurchaseRequestItemDto> Items
    {
        get => _items;
        private set => SetProperty(ref _items, value);
    }

    /// <summary>Ошибка валидации поля «Дата поставки».</summary>
    public string? DeliveryDateError
    {
        get => _deliveryDateError;
        set
        {
            if (SetProperty(ref _deliveryDateError, value))
                OnPropertyChanged(nameof(HasDeliveryDateError));
        }
    }

    public bool HasDeliveryDateError => !string.IsNullOrEmpty(DeliveryDateError);

    // --- Контекстная кнопка и доступность действий ---

    public string ForwardButtonLabel =>
        ForwardLabels.TryGetValue(_status, out var label) ? label : string.Empty;

    public bool IsForwardAvailable => ForwardTargets.ContainsKey(_status);
    public bool IsDeleteAvailable => DeleteAllowedFrom.Contains(_status);
    public bool IsReturnToWorkAvailable => _status == "Purchased";
    public bool IsRestoreAvailable => _status == "Deleted";

    // --- Команды статуса ---

    public RelayCommand ForwardCommand { get; }
    public RelayCommand DeleteStatusCommand { get; }
    public RelayCommand ReturnToWorkCommand { get; }
    public RelayCommand RestoreCommand { get; }

    // --- Инициализация ---

    public Task InitializeNewAsync()
    {
        _number = null;
        OnPropertyChanged(nameof(Number));
        OnPropertyChanged(nameof(IsNew));
        OnPropertyChanged(nameof(IsExisting));
        Title = "Новая заявка";
        DeliveryDate = DateTime.Today.AddMonths(1);
        Status = string.Empty;
        IsEditing = true;
        EditableItems.Clear();
        EditableItems.Add(new EditableItem());
        return Task.CompletedTask;
    }

    public async Task InitializeNewWithMaterialAsync(string materialCode, string materialName, string unit)
    {
        await InitializeNewAsync();

        if (EditableItems.Count > 0)
        {
            var first = EditableItems[0];
            first.MaterialCode = materialCode;
            first.MaterialName = materialName;
            first.Unit = unit;
        }
    }

    public async Task InitializeAsync(string number)
    {
        _number = number;
        OnPropertyChanged(nameof(Number));
        OnPropertyChanged(nameof(IsNew));
        OnPropertyChanged(nameof(IsExisting));
        await LoadCoreAsync();
    }

    protected override async Task LoadCoreAsync()
    {
        if (_number is null)
            return;

        IsLoading = true;
        try
        {
            var result = await _apiClient.GetByNumberAsync(_number);
            if (result.IsSuccess)
                ApplyDto(result.Value);
            else
                ErrorMessage = result.Error.Message;
        }
        finally
        {
            IsLoading = false;
        }
    }

    protected override async Task<bool> SaveCoreAsync()
    {
        // Клиентская валидация: дата поставки не в прошлом
        if (DeliveryDate.Date < DateTime.Today)
        {
            DeliveryDateError = "Дата поставки не может быть в прошлом";
            ErrorMessage = DeliveryDateError;
            return false;
        }

        if (IsNew)
        {
            if (EditableItems.Count == 0)
            {
                ErrorMessage = "Заявка должна содержать хотя бы одну позицию";
                return false;
            }

            var dto = new CreatePurchaseRequestDto
            {
                DeliveryDate = DeliveryDate,
                Items = EditableItems.Select(i => new CreatePurchaseRequestItemDto
                {
                    MaterialCode = i.MaterialCode,
                    MaterialName = i.MaterialName,
                    Unit = i.Unit,
                    Quantity = i.Quantity,
                    Note = i.Note
                }).ToList()
            };

            var result = await _apiClient.CreateAsync(dto);
            if (result.IsSuccess)
            {
                ApplyDto(result.Value);
                OnPropertyChanged(nameof(IsNew));
                OnPropertyChanged(nameof(IsExisting));
                return true;
            }

            HandleError(result.Error);
            return false;
        }

        var updateDto = new UpdatePurchaseRequestDto { DeliveryDate = DeliveryDate };
        var updateResult = await _apiClient.UpdateAsync(_number!, updateDto);

        if (updateResult.IsSuccess)
        {
            ApplyDto(updateResult.Value);
            return true;
        }

        HandleError(updateResult.Error);
        return false;
    }

    protected override void ClearFieldErrors()
    {
        DeliveryDateError = null;
    }

    // --- Переходы статуса ---

    private async Task ExecuteForwardAsync()
    {
        if (ForwardTargets.TryGetValue(_status, out var target))
            await ChangeStatusAsync(target);
    }

    private Task ExecuteDeleteAsync()
        => ChangeStatusAsync("Deleted");

    private Task ExecuteReturnToWorkAsync()
        => ChangeStatusAsync("InProgress");

    private Task ExecuteRestoreAsync()
        => ChangeStatusAsync("Created");

    private async Task ChangeStatusAsync(string targetStatus)
    {
        if (_number is null)
            return;

        ErrorMessage = null;
        var result = await _apiClient.ChangeStatusAsync(
            _number, new ChangeStatusDto { Status = targetStatus });

        if (result.IsSuccess)
            ApplyDto(result.Value);
        else
            ErrorMessage = result.Error.Message;
    }

    private Task AddItemAsync()
    {
        EditableItems.Add(new EditableItem());
        return Task.CompletedTask;
    }

    // --- Вспомогательные ---

    private void ApplyDto(PurchaseRequestDto dto)
    {
        _number = dto.Number;
        OnPropertyChanged(nameof(Number));
        CreatedAtDisplay = dto.CreatedAt.ToString("dd.MM.yyyy HH:mm");
        DeliveryDate = dto.DeliveryDate;
        Status = dto.Status;
        Items = dto.Items;
        Title = $"Заявка №{dto.Number}";
    }

    private void HandleError(ApiError error)
    {
        if (error.Code == ErrorCodes.ValidationError && error.ValidationErrors is { Count: > 0 })
        {
            foreach (var ve in error.ValidationErrors)
            {
                if (ve.Field.Equals("deliveryDate", StringComparison.OrdinalIgnoreCase))
                    DeliveryDateError = ve.Message;
            }
        }

        ErrorMessage = error.Message;
    }
}
