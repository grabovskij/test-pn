using Microsoft.Extensions.DependencyInjection;
using PnMaterials.Client.Services.Api;
using PnMaterials.Client.ViewModels;

namespace PnMaterials.Client.Views;

public sealed partial class MaterialCardPage : Page
{
    private readonly MaterialCardViewModel _viewModel;

    public MaterialCardPage()
    {
        this.InitializeComponent();

        var apiClient = App.Services?.GetService<IMaterialApiClient>()
                        ?? new StubMaterialApiClient();
        var groupApiClient = App.Services?.GetService<IMaterialGroupApiClient>()
                             ?? new StubMaterialGroupApiClient();
        _viewModel = new MaterialCardViewModel(apiClient, groupApiClient);
        DataContext = _viewModel;

        _viewModel.ExitAction = () =>
        {
            if (Frame.CanGoBack)
                Frame.GoBack();
        };

        _viewModel.CreateRequestAction = (code, name, unit) =>
        {
            Frame.Navigate(typeof(PurchaseRequestCardPage),
                new MaterialForRequest(code, name, unit));
        };
    }

    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        if (e.Parameter is string code)
            await _viewModel.InitializeAsync(code);
        else
            await _viewModel.InitializeAsync();
    }
}
