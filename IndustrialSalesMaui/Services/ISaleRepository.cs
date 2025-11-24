using IndustrialSalesMaui.Models;

namespace IndustrialSalesMaui.Services
{
    public interface ISaleRepository
    {
        Task<List<Sale>> GetAllAsync();
        Task<Sale?> GetByIdAsync(int id);
        Task<Sale> SaveAsync(Sale sale);
        Task DeleteAsync(int id);
    }
}
