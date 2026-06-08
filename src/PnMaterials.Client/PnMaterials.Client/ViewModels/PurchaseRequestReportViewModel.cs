using System.Collections.ObjectModel;
using PnMaterials.Client.Services.Api;
using PnMaterials.Contracts.Dto;

namespace PnMaterials.Client.ViewModels;

public sealed class ReportRowDisplay
{
    private static readonly Dictionary<string, string> StatusAbbreviations = new()
    {
        ["Created"] = "СЗДН",
        ["InProgress"] = "ВРБТ",
        ["Purchased"] = "ВПЛН",
        ["Deleted"] = "УДЛН",
    };

    public ReportRowDisplay(PurchaseRequestReportRowDto dto)
    {
        Number = dto.Number;
        DeliveryDateDisplay = dto.DeliveryDate.ToString("dd.MM.yyyy");
        StatusDisplay = StatusAbbreviations.GetValueOrDefault(dto.Status, dto.Status);
    }

    public string Number { get; }
    public string DeliveryDateDisplay { get; }
    public string StatusDisplay { get; }
}

public sealed class PurchaseRequestReportViewModel : ObservableObject
{
    private readonly IPurchaseRequestApiClient _apiClient;

    private string _numbersText = string.Empty;
    private string _materialCodesText = string.Empty;
    private string _materialNamePattern = string.Empty;
    private DateTime? _deliveryDateFrom;
    private DateTime? _deliveryDateTo;
    private int _selectedStatusIndex;
    private bool _isStatusNotEqual;
    private bool _isLoading;
    private string? _errorMessage;
    private bool _hasSearched;

    private static readonly string[] StatusValues = { "", "Created", "InProgress", "Purchased", "Deleted" };

    public PurchaseRequestReportViewModel(IPurchaseRequestApiClient apiClient)
    {
        _apiClient = apiClient;
        SearchCommand = new RelayCommand(SearchAsync);
    }

    public string NumbersText
    {
        get => _numbersText;
        set => SetProperty(ref _numbersText, value);
    }

    public string MaterialCodesText
    {
        get => _materialCodesText;
        set => SetProperty(ref _materialCodesText, value);
    }

    public string MaterialNamePattern
    {
        get => _materialNamePattern;
        set => SetProperty(ref _materialNamePattern, value);
    }

    public DateTime? DeliveryDateFrom
    {
        get => _deliveryDateFrom;
        set => SetProperty(ref _deliveryDateFrom, value);
    }

    public DateTime? DeliveryDateTo
    {
        get => _deliveryDateTo;
        set => SetProperty(ref _deliveryDateTo, value);
    }

    public DateTimeOffset? DeliveryDateFromOffset
    {
        get => _deliveryDateFrom.HasValue ? new DateTimeOffset(_deliveryDateFrom.Value) : null;
        set => DeliveryDateFrom = value?.DateTime;
    }

    public DateTimeOffset? DeliveryDateToOffset
    {
        get => _deliveryDateTo.HasValue ? new DateTimeOffset(_deliveryDateTo.Value) : null;
        set => DeliveryDateTo = value?.DateTime;
    }

    public int SelectedStatusIndex
    {
        get => _selectedStatusIndex;
        set => SetProperty(ref _selectedStatusIndex, value);
    }

    public string? SelectedStatus =>
        _selectedStatusIndex > 0 && _selectedStatusIndex < StatusValues.Length
            ? StatusValues[_selectedStatusIndex]
            : null;

    public bool IsStatusNotEqual
    {
        get => _isStatusNotEqual;
        set => SetProperty(ref _isStatusNotEqual, value);
    }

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

    public bool HasSearched
    {
        get => _hasSearched;
        private set => SetProperty(ref _hasSearched, value);
    }

    public bool ShowNoResults => HasSearched && Results.Count == 0 && !HasError;

    public ObservableCollection<ReportRowDisplay> Results { get; } = new();

    public RelayCommand SearchCommand { get; }

    private async Task SearchAsync()
    {
        IsLoading = true;
        ErrorMessage = null;

        try
        {
            var filter = BuildFilter();
            var result = await _apiClient.GetReportAsync(filter);

            Results.Clear();

            if (result.IsSuccess)
            {
                foreach (var row in result.Value)
                    Results.Add(new ReportRowDisplay(row));
            }
            else
            {
                ErrorMessage = result.Error.Message;
            }
        }
        finally
        {
            IsLoading = false;
            HasSearched = true;
            OnPropertyChanged(nameof(ShowNoResults));
        }
    }

    private PurchaseRequestFilterDto BuildFilter()
    {
        return new PurchaseRequestFilterDto
        {
            Numbers = ParseCommaSeparated(NumbersText),
            MaterialCodes = ParseCommaSeparated(MaterialCodesText),
            MaterialNamePattern = string.IsNullOrWhiteSpace(MaterialNamePattern) ? null : MaterialNamePattern.Trim(),
            DeliveryDateFrom = DeliveryDateFrom,
            DeliveryDateTo = DeliveryDateTo,
            Status = SelectedStatus,
            StatusNotEqual = IsStatusNotEqual,
        };
    }

    private static IReadOnlyList<string>? ParseCommaSeparated(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return null;

        var items = text.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(s => s.Length > 0)
            .ToList();

        return items.Count > 0 ? items : null;
    }
}
