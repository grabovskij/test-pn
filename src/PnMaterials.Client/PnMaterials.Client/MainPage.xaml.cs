using PnMaterials.Client.Views;

namespace PnMaterials.Client;

public sealed partial class MainPage : Page
{
    public MainPage()
    {
        this.InitializeComponent();
    }

    private void OnMaterialGroupsClick(object sender, RoutedEventArgs e)
    {
        Frame.Navigate(typeof(MaterialGroupListPage));
    }

    private void OnPurchaseRequestsClick(object sender, RoutedEventArgs e)
    {
        Frame.Navigate(typeof(PurchaseRequestListPage));
    }
}
