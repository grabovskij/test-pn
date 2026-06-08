using Microsoft.Extensions.DependencyInjection;
using PnMaterials.Client.Services.Api;
using PnMaterials.Client.ViewModels;

namespace PnMaterials.Client.Views;

public sealed partial class PurchaseRequestReportPage : Page
{
    private readonly PurchaseRequestReportViewModel _viewModel;

    public PurchaseRequestReportPage()
    {
        this.InitializeComponent();

        var apiClient = App.Services?.GetService<IPurchaseRequestApiClient>()
                        ?? new StubPurchaseRequestApiClient();
        _viewModel = new PurchaseRequestReportViewModel(apiClient);
        DataContext = _viewModel;
    }
}
