using PnMaterials.Client.Services.Api;
using PnMaterials.Client.ViewModels;

namespace PnMaterials.Client.Views;

public sealed partial class PurchaseRequestCardPage : Page
{
    private readonly PurchaseRequestCardViewModel _viewModel;

    public PurchaseRequestCardPage()
    {
        this.InitializeComponent();

        _viewModel = new PurchaseRequestCardViewModel(new StubPurchaseRequestApiClient());
        DataContext = _viewModel;

        _viewModel.ExitAction = () =>
        {
            if (Frame.CanGoBack)
                Frame.GoBack();
        };
    }

    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        if (e.Parameter is string number)
            await _viewModel.InitializeAsync(number);
    }
}
