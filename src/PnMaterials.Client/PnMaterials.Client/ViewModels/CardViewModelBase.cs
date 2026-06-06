namespace PnMaterials.Client.ViewModels;

/// <summary>
/// Базовый ViewModel карточки сущности (#536):
/// режимы просмотр/редактирование, toolbar (Режим, Сохранить, Обновить, Выйти).
/// Переиспользуется для карточки группы (задача 11) и карточки заявки (задача 12).
/// </summary>
public abstract class CardViewModelBase : ObservableObject
{
    private bool _isEditing;
    private bool _isLoading;
    private string _title = string.Empty;
    private string? _errorMessage;

    protected CardViewModelBase()
    {
        ToggleEditModeCommand = new RelayCommand(ToggleEditModeAsync);
        SaveCommand = new RelayCommand(ExecuteSaveAsync, () => IsEditing);
        RefreshCommand = new RelayCommand(ExecuteRefreshAsync);
        ExitCommand = new RelayCommand(ExecuteExitAsync);
    }

    /// <summary>Режим редактирования (true) или просмотра (false).</summary>
    public bool IsEditing
    {
        get => _isEditing;
        set
        {
            if (SetProperty(ref _isEditing, value))
            {
                SaveCommand.RaiseCanExecuteChanged();
                OnPropertyChanged(nameof(IsViewMode));
            }
        }
    }

    /// <summary>Режим просмотра (инверсия <see cref="IsEditing"/>, для удобства привязки).</summary>
    public bool IsViewMode => !IsEditing;

    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    /// <summary>Заголовок карточки: код и/или наименование сущности.</summary>
    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    /// <summary>Общее сообщение об ошибке (не привязанное к конкретному полю).</summary>
    public string? ErrorMessage
    {
        get => _errorMessage;
        set
        {
            if (SetProperty(ref _errorMessage, value))
                OnPropertyChanged(nameof(HasError));
        }
    }

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    public RelayCommand ToggleEditModeCommand { get; }
    public RelayCommand SaveCommand { get; }
    public RelayCommand RefreshCommand { get; }
    public RelayCommand ExitCommand { get; }

    /// <summary>Действие при выходе (навигация назад). Устанавливается страницей.</summary>
    public Action? ExitAction { get; set; }

    private Task ToggleEditModeAsync()
    {
        IsEditing = !IsEditing;
        if (!IsEditing)
            ClearFieldErrors();
        return Task.CompletedTask;
    }

    private async Task ExecuteSaveAsync()
    {
        ClearFieldErrors();
        ErrorMessage = null;

        var success = await SaveCoreAsync();
        if (success)
            IsEditing = false;
    }

    private async Task ExecuteRefreshAsync()
    {
        ClearFieldErrors();
        ErrorMessage = null;
        await LoadCoreAsync();
    }

    private Task ExecuteExitAsync()
    {
        ExitAction?.Invoke();
        return Task.CompletedTask;
    }

    /// <summary>Загрузка данных сущности. Вызывается при открытии карточки и при «Обновить».</summary>
    protected abstract Task LoadCoreAsync();

    /// <summary>Сохранение данных. Возвращает true при успехе.</summary>
    protected abstract Task<bool> SaveCoreAsync();

    /// <summary>Очистка ошибок валидации по полям.</summary>
    protected abstract void ClearFieldErrors();
}
