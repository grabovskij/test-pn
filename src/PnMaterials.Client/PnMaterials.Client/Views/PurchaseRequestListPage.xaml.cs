using PnMaterials.Client.Services.Api;
using PnMaterials.Client.ViewModels;
using PnMaterials.Contracts.Dto;

namespace PnMaterials.Client.Views;

public sealed partial class PurchaseRequestListPage : Page
{
    private readonly PurchaseRequestListViewModel _viewModel;

    public PurchaseRequestListPage()
    {
        this.InitializeComponent();

        _viewModel = new PurchaseRequestListViewModel(new StubPurchaseRequestApiClient());
        DataContext = _viewModel;

        _viewModel.OpenRequestAction = number =>
            Frame.Navigate(typeof(PurchaseRequestCardPage), number);

        Loaded += async (_, _) => await _viewModel.LoadCommand.ExecuteAsync();
    }

    private void OnRequestClicked(object sender, ItemClickEventArgs e)
    {
        if (e.ClickedItem is PurchaseRequestDto request)
            _viewModel.OpenRequest(request);
    }
}
