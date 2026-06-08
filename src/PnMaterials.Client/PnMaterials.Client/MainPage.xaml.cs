using PnMaterials.Client.Views;

namespace PnMaterials.Client;

public sealed partial class MainPage : Page
{
    public MainPage()
    {
        this.InitializeComponent();
    }

    private void OnMaterialsClick(object sender, RoutedEventArgs e)
    {
        ContentFrame.Navigate(typeof(MaterialListPage));
    }

    private void OnMaterialGroupsClick(object sender, RoutedEventArgs e)
    {
        ContentFrame.Navigate(typeof(MaterialGroupListPage));
    }

    private void OnPurchaseRequestReportClick(object sender, RoutedEventArgs e)
    {
        ContentFrame.Navigate(typeof(PurchaseRequestReportPage));
    }
}
