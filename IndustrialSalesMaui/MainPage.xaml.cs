using IndustrialSalesMaui.Views;

namespace IndustrialSalesMaui;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnProductsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ProductsPage());
    }

    private async void OnCustomersClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new CustomersPage());
    }

    private async void OnSalesClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SalesPage());
    }
}
