using IndustrialSalesMaui.Data;
using IndustrialSalesMaui.Models;
using Microsoft.EntityFrameworkCore;

namespace IndustrialSalesMaui.Services
{
    public class LocalProductRepository : IProductRepository
    {
        private readonly AppDbContext _db;

        public LocalProductRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<Product>> GetAllAsync()
        {
            return await _db.Products.OrderBy(p => p.Name).ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _db.Products.FindAsync(id);
        }

        public async Task<Product> SaveAsync(Product product)
        {
            if (product.Id == 0)
                _db.Products.Add(product);
            else
                _db.Products.Update(product);

            await _db.SaveChangesAsync();
            return product;
        }

        public async Task DeleteAsync(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product != null)
            {
                _db.Products.Remove(product);
                await _db.SaveChangesAsync();
            }
        }
    }
}
