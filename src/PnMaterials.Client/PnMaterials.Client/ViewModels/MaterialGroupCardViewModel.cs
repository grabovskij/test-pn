using PnMaterials.Client.Services.Api;
using PnMaterials.Contracts;
using PnMaterials.Contracts.Dto;

namespace PnMaterials.Client.ViewModels;

/// <summary>
/// ViewModel карточки группы материалов.
/// Загрузка, переключение режима, сохранение с обработкой серверных ошибок валидации по полям.
/// </summary>
public sealed class MaterialGroupCardViewModel : CardViewModelBase
{
    private readonly IMaterialGroupApiClient _apiClient;

    private Guid? _groupId;
    private string _name = string.Empty;
    private string _description = string.Empty;
    private string? _nameError;
    private string? _descriptionError;

    public MaterialGroupCardViewModel(IMaterialGroupApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public bool IsNew => _groupId is null;

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public string Description
    {
        get => _description;
        set => SetProperty(ref _description, value);
    }

    /// <summary>Ошибка валидации поля «Наименование».</summary>
    public string? NameError
    {
        get => _nameError;
        set
        {
            if (SetProperty(ref _nameError, value))
                OnPropertyChanged(nameof(HasNameError));
        }
    }

    /// <summary>Ошибка валидации поля «Описание».</summary>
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

    /// <summary>
    /// Инициализация карточки: загрузка существующей группы по Id
    /// или подготовка пустой формы для создания новой.
    /// </summary>
    public async Task InitializeAsync(Guid? groupId = null)
    {
        _groupId = groupId;

        if (_groupId is not null)
        {
            await LoadCoreAsync();
        }
        else
        {
            Title = "Новая группа материалов";
            IsEditing = true;
        }
    }

    protected override async Task LoadCoreAsync()
    {
        if (_groupId is null)
            return;

        IsLoading = true;
        try
        {
            var result = await _apiClient.GetByIdAsync(_groupId.Value);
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
        if (IsNew)
        {
            var dto = new CreateMaterialGroupDto { Name = Name, Description = Description };
            var result = await _apiClient.CreateAsync(dto);

            if (result.IsSuccess)
            {
                _groupId = result.Value.Id;
                ApplyDto(result.Value);
                return true;
            }

            HandleError(result.Error);
            return false;
        }
        else
        {
            var dto = new UpdateMaterialGroupDto { Name = Name, Description = Description };
            var result = await _apiClient.UpdateAsync(_groupId!.Value, dto);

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

    private void ApplyDto(MaterialGroupDto dto)
    {
        Name = dto.Name;
        Description = dto.Description;
        Title = dto.Name;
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
}
