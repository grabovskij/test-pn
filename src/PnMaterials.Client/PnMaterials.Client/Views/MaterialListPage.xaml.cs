using Microsoft.Extensions.DependencyInjection;
using PnMaterials.Client.Services.Api;
using PnMaterials.Client.ViewModels;
using PnMaterials.Contracts.Dto;

namespace PnMaterials.Client.Views;

public sealed partial class MaterialListPage : Page
{
    private readonly MaterialListViewModel _viewModel;

    public MaterialListPage()
    {
        this.InitializeComponent();

        _viewModel = CreateViewModel();
        DataContext = _viewModel;

        _viewModel.OpenMaterialAction = code => Frame.Navigate(typeof(MaterialCardPage), code);
        _viewModel.CreateMaterialAction = () => Frame.Navigate(typeof(MaterialCardPage));

        Loaded += async (_, _) => await _viewModel.LoadCommand.ExecuteAsync();
    }

    private void OnMaterialClicked(object sender, ItemClickEventArgs e)
    {
        if (e.ClickedItem is MaterialDto material)
            _viewModel.OpenMaterial(material);
    }

    private static MaterialListViewModel CreateViewModel()
    {
        var apiClient = App.Services?.GetService<IMaterialApiClient>()
                        ?? new StubMaterialApiClient();
        return new MaterialListViewModel(apiClient);
    }
}
