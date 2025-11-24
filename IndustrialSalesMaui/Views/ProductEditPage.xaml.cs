using IndustrialSalesMaui.Models;
using IndustrialSalesMaui.Services;
using Microsoft.Extensions.DependencyInjection;

namespace IndustrialSalesMaui.Views;

public partial class ProductEditPage : ContentPage
{
    private readonly int? _productId;
    private IProductRepository? _repo;
    private Product? _product;

    public ProductEditPage(int? productId = null)
    {
        InitializeComponent();
        _productId = productId;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        _repo ??= Application.Current!
            .Handler!
            .MauiContext!
            .Services
            .GetRequiredService<IProductRepository>();

        await LoadProductAsync();
    }

    private async Task LoadProductAsync()
    {
        if (_repo == null) return;

        if (_productId == null)
        {
            _product = new Product();
            DeleteButton.IsVisible = false;
        }
        else
        {
            _product = await _repo.GetByIdAsync(_productId.Value);
            if (_product == null)
            {
                await DisplayAlert("Ошибка", "Продукт не найден", "OK");
                await Navigation.PopAsync();
                return;
            }

            NameEntry.Text    = _product.Name;
            ArticleEntry.Text = _product.Article;
            PriceEntry.Text   = _product.Price.ToString();
            UnitEntry.Text    = _product.Unit;

            DeleteButton.IsVisible = true;
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (_repo == null || _product == null) return;

        _product.Name    = NameEntry.Text ?? string.Empty;
        _product.Article = ArticleEntry.Text ?? string.Empty;
        _product.Unit    = UnitEntry.Text ?? "шт";

        if (!decimal.TryParse(PriceEntry.Text, out var price) || price <= 0)
        {
            await DisplayAlert("Ошибка", "Некорректная цена", "OK");
            return;
        }

        _product.Price = price;

        await _repo.SaveAsync(_product);
        await Navigation.PopAsync();
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (_repo == null || _product == null || _product.Id == 0)
            return;

        var ok = await DisplayAlert("Удаление", "Удалить продукт?", "Да", "Нет");
        if (!ok) return;

        await _repo.DeleteAsync(_product.Id);
        await Navigation.PopAsync();
    }
}
