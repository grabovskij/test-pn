using System.Collections.ObjectModel;
using PnMaterials.Client.Services.Api;
using PnMaterials.Contracts.Dto;

namespace PnMaterials.Client.ViewModels;

/// <summary>
/// ViewModel списка групп материалов.
/// </summary>
public sealed class MaterialGroupListViewModel : ObservableObject
{
    private readonly IMaterialGroupApiClient _apiClient;
    private bool _isLoading;
    private string? _errorMessage;

    public MaterialGroupListViewModel(IMaterialGroupApiClient apiClient)
    {
        _apiClient = apiClient;
        LoadCommand = new RelayCommand(LoadAsync);
        CreateCommand = new RelayCommand(CreateAsync);
    }

    public ObservableCollection<MaterialGroupDto> Groups { get; } = new();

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

    /// <summary>Действие при выборе группы (навигация к карточке). Устанавливается страницей.</summary>
    public Action<Guid>? OpenGroupAction { get; set; }

    /// <summary>Действие при создании новой группы. Устанавливается страницей.</summary>
    public Action? CreateGroupAction { get; set; }

    public void OpenGroup(MaterialGroupDto group)
    {
        OpenGroupAction?.Invoke(group.Id);
    }

    private async Task LoadAsync()
    {
        IsLoading = true;
        ErrorMessage = null;
        try
        {
            var result = await _apiClient.GetAllAsync();
            Groups.Clear();

            if (result.IsSuccess)
            {
                foreach (var group in result.Value)
                    Groups.Add(group);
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
        CreateGroupAction?.Invoke();
        return Task.CompletedTask;
    }
}
