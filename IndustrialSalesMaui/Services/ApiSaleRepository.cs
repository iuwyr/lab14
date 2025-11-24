using System.Net.Http.Json;
using IndustrialSalesMaui.Models;

namespace IndustrialSalesMaui.Services
{
    public class ApiSaleRepository : ISaleRepository
    {
        private readonly HttpClient _http;

        public ApiSaleRepository(HttpClient httpClient)
        {
            _http = httpClient;
        }

        public async Task<List<Sale>> GetAllAsync()
        {
            var result = await _http.GetFromJsonAsync<List<Sale>>("api/sales");
            return result ?? new List<Sale>();
        }

        public async Task<Sale?> GetByIdAsync(int id)
        {
            return await _http.GetFromJsonAsync<Sale>($"api/sales/{id}");
        }

        public async Task<Sale> SaveAsync(Sale sale)
        {
            // сервер сам пересчитает TotalAmount на основе Product.Price и Quantity
            if (sale.Id == 0)
            {
                var response = await _http.PostAsJsonAsync("api/sales", sale);
                response.EnsureSuccessStatusCode();
                var created = await response.Content.ReadFromJsonAsync<Sale>();
                return created!;
            }
            else
            {
                var response = await _http.PutAsJsonAsync($"api/sales/{sale.Id}", sale);
                response.EnsureSuccessStatusCode();
                return sale;
            }
        }

        public async Task DeleteAsync(int id)
        {
            var response = await _http.DeleteAsync($"api/sales/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}
