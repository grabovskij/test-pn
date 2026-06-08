using System.Collections.ObjectModel;
using PnMaterials.Client.Services.Api;
using PnMaterials.Contracts;
using PnMaterials.Contracts.Dto;

namespace PnMaterials.Client.ViewModels;

/// <summary>
/// Навигационный параметр для создания заявки из карточки материала.
/// </summary>
public sealed record MaterialForRequest(string MaterialCode, string MaterialName, string Unit);

/// <summary>
/// Элемент списка единиц измерения для привязки к ComboBox.
/// </summary>
public sealed record UnitItem(string Value, string DisplayName)
{
    public override string ToString() => DisplayName;
}

/// <summary>
/// ViewModel карточки материала.
/// Загрузка, переключение режима, сохранение с обработкой серверных ошибок валидации по полям.
/// </summary>
public sealed class MaterialCardViewModel : CardViewModelBase
{
    private readonly IMaterialApiClient _apiClient;
    private readonly IMaterialGroupApiClient _groupApiClient;

    private string? _code;
    private string _name = string.Empty;
    private string? _description;
    private UnitItem? _selectedUnit;
    private MaterialGroupDto? _selectedGroup;

    private string? _nameError;
    private string? _descriptionError;

    public MaterialCardViewModel(IMaterialApiClient apiClient, IMaterialGroupApiClient groupApiClient)
    {
        _apiClient = apiClient;
        _groupApiClient = groupApiClient;
        CreateRequestCommand = new RelayCommand(ExecuteCreateRequest, () => !IsNew);
    }

    /// <summary>Команда «Создать заявку» — доступна, когда материал загружен (код известен).</summary>
    public RelayCommand CreateRequestCommand { get; }

    /// <summary>Callback навигации к карточке заявки; параметры: materialCode, materialName, unit.</summary>
    public Action<string, string, string>? CreateRequestAction { get; set; }

    public bool IsNew => _code is null;

    public string Code => _code ?? string.Empty;

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public string? Description
    {
        get => _description;
        set => SetProperty(ref _description, value);
    }

    public UnitItem? SelectedUnit
    {
        get => _selectedUnit;
        set => SetProperty(ref _selectedUnit, value);
    }

    public MaterialGroupDto? SelectedGroup
    {
        get => _selectedGroup;
        set
        {
            if (SetProperty(ref _selectedGroup, value))
                OnPropertyChanged(nameof(SelectedGroupId));
        }
    }

    public Guid? SelectedGroupId => _selectedGroup?.Id;

    public string? NameError
    {
        get => _nameError;
        set
        {
            if (SetProperty(ref _nameError, value))
                OnPropertyChanged(nameof(HasNameError));
        }
    }

    public string? DescriptionError
    {
        get => _descriptionError;
        set
        {
            if (SetProperty(ref _descriptionError, value))
                OnPropertyChanged(nameof(HasDescriptionError));
        }
    }

    public bool HasNameError => !string.IsNullOrEmpty(NameError);
    public bool HasDescriptionError => !string.IsNullOrEmpty(DescriptionError);

    /// <summary>Статический список единиц измерения (#1574).</summary>
    public static IReadOnlyList<UnitItem> Units { get; } = new List<UnitItem>
    {
        new("Piece", "штука"),
        new("Kilowatt", "кВт"),
        new("Kilogram", "кг"),
        new("Millimeter", "миллиметр"),
        new("Meter", "метр"),
        new("Liter", "литр"),
        new("SquareMillimeter", "мм2"),
        new("SquareMeter", "м2"),
        new("CubicMeter", "м3"),
        new("LitersPerMinute", "л/мин"),
        new("CubicMetersPerHour", "м3/час"),
    };

    /// <summary>Список доступных групп материалов, загружается при инициализации.</summary>
    public ObservableCollection<MaterialGroupDto> Groups { get; } = new();

    /// <summary>
    /// Инициализация карточки: загрузка существующего материала по коду
    /// или подготовка пустой формы для создания нового.
    /// </summary>
    public async Task InitializeAsync(string? code = null)
    {
        await LoadGroupsAsync();

        if (code is not null)
        {
            _code = code;
            OnPropertyChanged(nameof(Code));
            OnPropertyChanged(nameof(IsNew));
            CreateRequestCommand.RaiseCanExecuteChanged();
            await LoadCoreAsync();
        }
        else
        {
            _code = null;
            OnPropertyChanged(nameof(Code));
            OnPropertyChanged(nameof(IsNew));
            CreateRequestCommand.RaiseCanExecuteChanged();
            Title = "Новый материал";
            SelectedUnit = Units[0];
            IsEditing = true;
        }
    }

    protected override async Task LoadCoreAsync()
    {
        if (_code is null)
            return;

        IsLoading = true;
        try
        {
            var result = await _apiClient.GetByCodeAsync(_code);
            if (result.IsSuccess)
            {
                ApplyDto(result.Value);
            }
            else
            {
                ErrorMessage = result.Error.Message;
            }
        }
        finally
        {
            IsLoading = false;
        }
    }

    protected override async Task<bool> SaveCoreAsync()
    {
        var unit = SelectedUnit?.Value ?? "Piece";
        var groupId = SelectedGroupId ?? Guid.Empty;

        if (IsNew)
        {
            var dto = new CreateMaterialDto
            {
                Name = Name,
                Description = Description,
                Unit = unit,
                GroupId = groupId,
            };
            var result = await _apiClient.CreateAsync(dto);

            if (result.IsSuccess)
            {
                _code = result.Value.Code;
                OnPropertyChanged(nameof(Code));
                OnPropertyChanged(nameof(IsNew));
                CreateRequestCommand.RaiseCanExecuteChanged();
                ApplyDto(result.Value);
                return true;
            }

            HandleError(result.Error);
            return false;
        }
        else
        {
            var dto = new UpdateMaterialDto
            {
                Name = Name,
                Description = Description,
                Unit = unit,
                GroupId = groupId,
            };
            var result = await _apiClient.UpdateAsync(_code!, dto);

            if (result.IsSuccess)
            {
                ApplyDto(result.Value);
                return true;
            }

            HandleError(result.Error);
            return false;
        }
    }

    protected override void ClearFieldErrors()
    {
        NameError = null;
        DescriptionError = null;
    }

    private void ApplyDto(MaterialDto dto)
    {
        Name = dto.Name;
        Description = dto.Description;
        SelectedUnit = Units.FirstOrDefault(u => u.Value == dto.Unit) ?? Units[0];
        SelectedGroup = Groups.FirstOrDefault(g => g.Id == dto.GroupId);
        Title = $"{dto.Code} — {dto.Name}";
    }

    private void HandleError(ApiError error)
    {
        if (error.Code == ErrorCodes.ValidationError && error.ValidationErrors is { Count: > 0 })
        {
            foreach (var ve in error.ValidationErrors)
            {
                switch (ve.Field.ToLowerInvariant())
                {
                    case "name":
                        NameError = ve.Message;
                        break;
                    case "description":
                        DescriptionError = ve.Message;
                        break;
                }
            }
        }

        ErrorMessage = error.Message;
    }

    private Task ExecuteCreateRequest()
    {
        if (_code is not null)
            CreateRequestAction?.Invoke(_code, Name, SelectedUnit?.Value ?? "Piece");
        return Task.CompletedTask;
    }

    private async Task LoadGroupsAsync()
    {
        var result = await _groupApiClient.GetAllAsync();
        Groups.Clear();
        if (result.IsSuccess)
        {
            foreach (var group in result.Value)
                Groups.Add(group);
        }
    }
}
