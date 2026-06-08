using System.Collections.ObjectModel;
using PnMaterials.Client.Services.Api;
using PnMaterials.Contracts.Dto;

namespace PnMaterials.Client.ViewModels;

/// <summary>
/// ViewModel списка материалов.
/// </summary>
public sealed class MaterialListViewModel : ObservableObject
{
    private readonly IMaterialApiClient _apiClient;
    private bool _isLoading;
    private string? _errorMessage;

    public MaterialListViewModel(IMaterialApiClient apiClient)
    {
        _apiClient = apiClient;
        LoadCommand = new RelayCommand(LoadAsync);
        CreateCommand = new RelayCommand(CreateAsync);
    }

    public ObservableCollection<MaterialDto> Materials { get; } = new();

    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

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

    public RelayCommand LoadCommand { get; }
    public RelayCommand CreateCommand { get; }

    /// <summary>Действие при выборе материала (навигация к карточке). Устанавливается страницей.</summary>
    public Action<string>? OpenMaterialAction { get; set; }

    /// <summary>Действие при создании нового материала. Устанавливается страницей.</summary>
    public Action? CreateMaterialAction { get; set; }

    public void OpenMaterial(MaterialDto material)
    {
        OpenMaterialAction?.Invoke(material.Code);
    }

    private async Task LoadAsync()
    {
        IsLoading = true;
        ErrorMessage = null;
        try
        {
            var result = await _apiClient.GetAllAsync();
            Materials.Clear();

            if (result.IsSuccess)
            {
                foreach (var material in result.Value)
                    Materials.Add(material);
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

    private Task CreateAsync()
    {
        CreateMaterialAction?.Invoke();
        return Task.CompletedTask;
    }
}
