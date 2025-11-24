using IndustrialSalesMaui.Data;
using IndustrialSalesMaui.Models;
using Microsoft.EntityFrameworkCore;

namespace IndustrialSalesMaui.Services
{
    public class LocalSaleRepository : ISaleRepository
    {
        private readonly AppDbContext _db;

        public LocalSaleRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<Sale>> GetAllAsync()
        {
            return await _db.Sales
                .Include(s => s.Product)
                .Include(s => s.Customer)
                .OrderByDescending(s => s.OrderDate)
                .ToListAsync();
        }

        public async Task<Sale?> GetByIdAsync(int id)
        {
            return await _db.Sales
                .Include(s => s.Product)
                .Include(s => s.Customer)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Sale> SaveAsync(Sale sale)
        {
            if (sale.Id == 0)
                _db.Sales.Add(sale);
            else
                _db.Sales.Update(sale);

            await _db.SaveChangesAsync();
            return sale;
        }

        public async Task DeleteAsync(int id)
        {
            var sale = await _db.Sales.FindAsync(id);
            if (sale != null)
            {
                _db.Sales.Remove(sale);
                await _db.SaveChangesAsync();
            }
        }
    }
}
