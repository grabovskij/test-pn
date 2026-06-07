using Microsoft.Extensions.DependencyInjection;
using PnMaterials.Client.Services.Api;
using PnMaterials.Client.ViewModels;
using PnMaterials.Contracts.Dto;

namespace PnMaterials.Client.Views;

public sealed partial class MaterialGroupListPage : Page
{
    private readonly MaterialGroupListViewModel _viewModel;

    public MaterialGroupListPage()
    {
        this.InitializeComponent();

        _viewModel = CreateViewModel();
        DataContext = _viewModel;

        _viewModel.OpenGroupAction = id => Frame.Navigate(typeof(MaterialGroupCardPage), id);
        _viewModel.CreateGroupAction = () => Frame.Navigate(typeof(MaterialGroupCardPage));

        Loaded += async (_, _) => await _viewModel.LoadCommand.ExecuteAsync();
    }

    private void OnGroupClicked(object sender, ItemClickEventArgs e)
    {
        if (e.ClickedItem is MaterialGroupDto group)
            _viewModel.OpenGroup(group);
    }

    private static MaterialGroupListViewModel CreateViewModel()
    {
        var apiClient = App.Services?.GetService<IMaterialGroupApiClient>()
                        ?? new StubMaterialGroupApiClient();
        return new MaterialGroupListViewModel(apiClient);
    }
}
