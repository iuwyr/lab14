using System.Net.Http.Json;
using IndustrialSalesMaui.Models;

namespace IndustrialSalesMaui.Services
{
    public class ApiCustomerRepository : ICustomerRepository
    {
        private readonly HttpClient _http;

        public ApiCustomerRepository(HttpClient httpClient)
        {
            _http = httpClient;
        }

        public async Task<List<Customer>> GetAllAsync()
        {
            var result = await _http.GetFromJsonAsync<List<Customer>>("api/customers");
            return result ?? new List<Customer>();
        }

        public async Task<Customer?> GetByIdAsync(int id)
        {
            return await _http.GetFromJsonAsync<Customer>($"api/customers/{id}");
        }

        public async Task<Customer> SaveAsync(Customer customer)
        {
            if (customer.Id == 0)
            {
                var response = await _http.PostAsJsonAsync("api/customers", customer);
                response.EnsureSuccessStatusCode();
                var created = await response.Content.ReadFromJsonAsync<Customer>();
                return created!;
            }
            else
            {
                var response = await _http.PutAsJsonAsync($"api/customers/{customer.Id}", customer);
                response.EnsureSuccessStatusCode();
                return customer;
            }
        }

        public async Task DeleteAsync(int id)
        {
            var response = await _http.DeleteAsync($"api/customers/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}
