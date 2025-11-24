using IndustrialSalesMaui.Services;
using Microsoft.Extensions.Logging;

namespace IndustrialSalesMaui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

        builder.Services.AddSingleton(sp =>
        {
            var client = new HttpClient
            {
                BaseAddress = new Uri("http://localhost:5072/")
            };
            return client;
        });

        builder.Services.AddScoped<IProductRepository, ApiProductRepository>();
        builder.Services.AddScoped<ICustomerRepository, ApiCustomerRepository>();
        builder.Services.AddScoped<ISaleRepository, ApiSaleRepository>();

        return builder.Build();
    }
}