using IndustrialSalesMaui.Models;
using IndustrialSalesMaui.Services;
using Microsoft.Extensions.DependencyInjection;

namespace IndustrialSalesMaui.Views;

public partial class CustomersPage : ContentPage
{
    private ICustomerRepository? _repo;

    public CustomersPage()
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
            .GetRequiredService<ICustomerRepository>();

        await LoadCustomersAsync();
    }

    private async Task LoadCustomersAsync()
    {
        if (_repo == null) return;

        var list = await _repo.GetAllAsync();
        CustomersCollection.ItemsSource = list;
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new CustomerEditPage());
    }

    private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var customer = e.CurrentSelection.FirstOrDefault() as Customer;
        if (customer == null) return;

        await Navigation.PushAsync(new CustomerEditPage(customer.Id));

        CustomersCollection.SelectedItem = null;
    }
}
