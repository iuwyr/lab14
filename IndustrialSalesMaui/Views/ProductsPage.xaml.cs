using IndustrialSalesMaui.Models;
using IndustrialSalesMaui.Services;
using Microsoft.Extensions.DependencyInjection;

namespace IndustrialSalesMaui.Views;

public partial class ProductsPage : ContentPage
{
    private IProductRepository? _repo;

    public ProductsPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        _repo ??= Application.Current!
            .Handler!
            .MauiContext!
            .Services
            .GetRequiredService<IProductRepository>();

        await LoadProductsAsync();
    }

    private async Task LoadProductsAsync()
    {
        if (_repo == null) return;

        var list = await _repo.GetAllAsync();
        ProductsCollection.ItemsSource = list;
    }


    private async void OnAddClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ProductEditPage());
    }

    private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var product = e.CurrentSelection.FirstOrDefault() as Product;
        if (product == null) return;

        await Navigation.PushAsync(new ProductEditPage(product.Id));
        ProductsCollection.SelectedItem = null;
    }
}
