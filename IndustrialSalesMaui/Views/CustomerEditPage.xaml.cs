using IndustrialSalesMaui.Models;
using IndustrialSalesMaui.Services;
using Microsoft.Extensions.DependencyInjection;

namespace IndustrialSalesMaui.Views;

public partial class CustomerEditPage : ContentPage
{
    private readonly int? _customerId;
    private ICustomerRepository? _repo;
    private Customer? _customer;

    public CustomerEditPage(int? customerId = null)
    {
        InitializeComponent();
        _customerId = customerId;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        _repo ??= Application.Current!
            .Handler!
            .MauiContext!
            .Services
            .GetRequiredService<ICustomerRepository>();

        await LoadCustomerAsync();
    }

    private async Task LoadCustomerAsync()
    {
        if (_repo == null) return;

        if (_customerId == null)
        {
            _customer = new Customer();
            DeleteButton.IsVisible = false;
        }
        else
        {
            _customer = await _repo.GetByIdAsync(_customerId.Value);
            if (_customer == null)
            {
                await DisplayAlert("Ошибка", "Покупатель не найден", "OK");
                await Navigation.PopAsync();
                return;
            }

            NameEntry.Text    = _customer.Name;
            InnEntry.Text     = _customer.Inn;
            CityEntry.Text    = _customer.City;
            ContactEntry.Text = _customer.ContactPerson;

            DeleteButton.IsVisible = true;
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (_repo == null || _customer == null) return;

        _customer.Name          = NameEntry.Text ?? string.Empty;
        _customer.Inn           = InnEntry.Text;
        _customer.City          = CityEntry.Text;
        _customer.ContactPerson = ContactEntry.Text;

        if (string.IsNullOrWhiteSpace(_customer.Name))
        {
            await DisplayAlert("Ошибка", "Название организации обязательно", "OK");
            return;
        }

        await _repo.SaveAsync(_customer);
        await Navigation.PopAsync();
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (_repo == null || _customer == null || _customer.Id == 0)
            return;

        var confirm = await DisplayAlert("Удаление", "Удалить покупателя?", "Да", "Нет");
        if (!confirm) return;

        await _repo.DeleteAsync(_customer.Id);
        await Navigation.PopAsync();
    }
}
