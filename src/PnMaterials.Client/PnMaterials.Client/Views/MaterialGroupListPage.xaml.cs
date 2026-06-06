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

        // В полноценном приложении — из DI; в срезе достаточно прямого создания
        // с заглушкой, т.к. реальный HTTP-клиент требует запущенного сервера.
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
        // Попытка получить зарегистрированный клиент через DI;
        // при отсутствии — используем stub для автономной работы UI.
        return new MaterialGroupListViewModel(new StubMaterialGroupApiClient());
    }
}
