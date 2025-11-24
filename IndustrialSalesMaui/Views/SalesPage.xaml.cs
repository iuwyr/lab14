using IndustrialSalesMaui.Models;
using IndustrialSalesMaui.Services;
using Microsoft.Extensions.DependencyInjection;

namespace IndustrialSalesMaui.Views;

public partial class SalesPage : ContentPage
{
    private ISaleRepository? _repo;

    public SalesPage()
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
            .GetRequiredService<ISaleRepository>();

        await LoadSalesAsync();
    }

    private async Task LoadSalesAsync()
    {
        if (_repo == null) return;

        var list = await _repo.GetAllAsync();
        SalesCollection.ItemsSource = list;
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SaleEditPage());
    }

    private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var sale = e.CurrentSelection.FirstOrDefault() as Sale;
        if (sale == null) return;

        await Navigation.PushAsync(new SaleEditPage(sale.Id));
        SalesCollection.SelectedItem = null;
    }
}
