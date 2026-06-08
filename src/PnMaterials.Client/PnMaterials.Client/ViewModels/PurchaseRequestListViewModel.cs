using System.Collections.ObjectModel;
using PnMaterials.Client.Services.Api;
using PnMaterials.Contracts.Dto;

namespace PnMaterials.Client.ViewModels;

/// <summary>
/// ViewModel списка заявок на закупку.
/// </summary>
public sealed class PurchaseRequestListViewModel : ObservableObject
{
    private readonly IPurchaseRequestApiClient _apiClient;
    private bool _isLoading;
    private string? _errorMessage;

    public PurchaseRequestListViewModel(IPurchaseRequestApiClient apiClient)
    {
        _apiClient = apiClient;
        LoadCommand = new RelayCommand(LoadAsync);
        CreateCommand = new RelayCommand(CreateAsync);
    }

    public ObservableCollection<PurchaseRequestDto> Requests { get; } = new();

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

    /// <summary>Действие при выборе заявки (навигация к карточке). Устанавливается страницей.</summary>
    public Action<string>? OpenRequestAction { get; set; }

    /// <summary>Действие при создании новой заявки. Устанавливается страницей.</summary>
    public Action? CreateRequestAction { get; set; }

    public void OpenRequest(PurchaseRequestDto request)
    {
        OpenRequestAction?.Invoke(request.Number);
    }

    private Task CreateAsync()
    {
        CreateRequestAction?.Invoke();
        return Task.CompletedTask;
    }

    private async Task LoadAsync()
    {
        IsLoading = true;
        ErrorMessage = null;
        try
        {
            var result = await _apiClient.GetAllAsync();
            Requests.Clear();

            if (result.IsSuccess)
            {
                foreach (var request in result.Value)
                    Requests.Add(request);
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
}
