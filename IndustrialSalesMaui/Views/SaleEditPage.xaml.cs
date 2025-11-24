using IndustrialSalesMaui.Models;
using IndustrialSalesMaui.Services;
using Microsoft.Extensions.DependencyInjection;

namespace IndustrialSalesMaui.Views;

public partial class SaleEditPage : ContentPage
{
    private readonly int? _saleId;

    private ISaleRepository? _saleRepo;
    private ICustomerRepository? _customerRepo;
    private IProductRepository? _productRepo;

    private Sale? _sale;
    private List<Customer> _customers = new();
    private List<Product> _products = new();

    public SaleEditPage(int? saleId = null)
    {
        InitializeComponent();
        _saleId = saleId;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var services = Application.Current!
            .Handler!
            .MauiContext!
            .Services;

        _saleRepo     ??= services.GetRequiredService<ISaleRepository>();
        _customerRepo ??= services.GetRequiredService<ICustomerRepository>();
        _productRepo  ??= services.GetRequiredService<IProductRepository>();

        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        if (_saleRepo == null || _customerRepo == null || _productRepo == null)
            return;

        _customers = await _customerRepo.GetAllAsync();
        _products  = await _productRepo.GetAllAsync();

        CustomerPicker.ItemsSource = _customers;
        ProductPicker.ItemsSource  = _products;

        if (_saleId == null)
        {
            _sale = new Sale
            {
                OrderDate = DateTime.Today,
                Quantity  = 1
            };
            DeleteButton.IsVisible = false;
        }
        else
        {
            _sale = await _saleRepo.GetByIdAsync(_saleId.Value);
            if (_sale == null)
            {
                await DisplayAlert("Ошибка", "Продажа не найдена", "OK");
                await Navigation.PopAsync();
                return;
            }
            DeleteButton.IsVisible = true;
        }

        // заполнение UI
        DatePicker.Date = _sale!.OrderDate;
        QuantityEntry.Text = _sale.Quantity.ToString();

        if (_sale.CustomerId != 0)
        {
            var idx = _customers.FindIndex(c => c.Id == _sale.CustomerId);
            if (idx >= 0) CustomerPicker.SelectedIndex = idx;
        }

        if (_sale.ProductId != 0)
        {
            var idx = _products.FindIndex(p => p.Id == _sale.ProductId);
            if (idx >= 0) ProductPicker.SelectedIndex = idx;
        }

        UpdateTotalLabel();
    }

    private void OnProductChanged(object sender, EventArgs e)
    {
        UpdateTotalLabel();
    }

    private void OnQuantityChanged(object sender, TextChangedEventArgs e)
    {
        UpdateTotalLabel();
    }

    private void UpdateTotalLabel()
    {
        var product = ProductPicker.SelectedItem as Product;
        if (!int.TryParse(QuantityEntry.Text, out var qty))
            qty = 0;

        decimal total = 0;
        if (product != null)
        {
            total = product.Price * qty;
        }

        TotalLabel.Text = $"Сумма: {total:F2} ₽";
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (_saleRepo == null || _customerRepo == null || _productRepo == null || _sale == null)
            return;

        var product  = ProductPicker.SelectedItem as Product;
        var customer = CustomerPicker.SelectedItem as Customer;

        if (product == null || customer == null)
        {
            await DisplayAlert("Ошибка", "Выберите покупателя и продукцию", "OK");
            return;
        }

        if (!int.TryParse(QuantityEntry.Text, out var qty) || qty <= 0)
        {
            await DisplayAlert("Ошибка", "Некорректное количество", "OK");
            return;
        }

        _sale.OrderDate  = DatePicker.Date;
        _sale.ProductId  = product.Id;
        _sale.CustomerId = customer.Id;
        _sale.Quantity   = qty;

        _sale.TotalAmount = product.Price * qty;

        await _saleRepo.SaveAsync(_sale);

        await Navigation.PopAsync();
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (_saleRepo == null || _sale == null || _sale.Id == 0)
            return;

        var confirm = await DisplayAlert("Удаление", "Удалить продажу?", "Да", "Нет");
        if (!confirm) return;

        await _saleRepo.DeleteAsync(_sale.Id);
        await Navigation.PopAsync();
    }
}
