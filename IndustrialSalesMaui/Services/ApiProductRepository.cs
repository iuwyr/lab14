using System.Net.Http.Json;
using IndustrialSalesMaui.Models;

namespace IndustrialSalesMaui.Services
{
    public class ApiProductRepository : IProductRepository
    {
        private readonly HttpClient _http;

        public ApiProductRepository(HttpClient httpClient)
        {
            _http = httpClient;
        }

        public async Task<List<Product>> GetAllAsync()
        {
            var result = await _http.GetFromJsonAsync<List<Product>>("api/products");
            return result ?? new List<Product>();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _http.GetFromJsonAsync<Product>($"api/products/{id}");
        }

        public async Task<Product> SaveAsync(Product product)
        {
            if (product.Id == 0)
            {
                var response = await _http.PostAsJsonAsync("api/products", product);
                response.EnsureSuccessStatusCode();
                var created = await response.Content.ReadFromJsonAsync<Product>();
                return created!;
            }
            else
            {
                var response = await _http.PutAsJsonAsync($"api/products/{product.Id}", product);
                response.EnsureSuccessStatusCode();
                return product;
            }
        }

        public async Task DeleteAsync(int id)
        {
            var response = await _http.DeleteAsync($"api/products/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}
