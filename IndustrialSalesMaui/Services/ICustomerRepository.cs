using IndustrialSalesMaui.Models;

namespace IndustrialSalesMaui.Services
{
    public interface ICustomerRepository
    {
        Task<List<Customer>> GetAllAsync();
        Task<Customer?> GetByIdAsync(int id);
        Task<Customer> SaveAsync(Customer customer); 
        Task DeleteAsync(int id);
    }
}
