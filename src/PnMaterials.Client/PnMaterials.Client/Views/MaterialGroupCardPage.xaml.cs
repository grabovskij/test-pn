using Microsoft.Extensions.DependencyInjection;
using PnMaterials.Client.Services.Api;
using PnMaterials.Client.ViewModels;

namespace PnMaterials.Client.Views;

public sealed partial class MaterialGroupCardPage : Page
{
    private readonly MaterialGroupCardViewModel _viewModel;

    public MaterialGroupCardPage()
    {
        this.InitializeComponent();

        var apiClient = App.Services?.GetService<IMaterialGroupApiClient>()
                        ?? new StubMaterialGroupApiClient();
        _viewModel = new MaterialGroupCardViewModel(apiClient);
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

        if (e.Parameter is Guid groupId)
            await _viewModel.InitializeAsync(groupId);
        else
            await _viewModel.InitializeAsync();
    }
}
