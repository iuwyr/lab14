using IndustrialSalesMaui.Data;
using IndustrialSalesMaui.Models;
using Microsoft.EntityFrameworkCore;

namespace IndustrialSalesMaui.Services
{
    public class LocalCustomerRepository : ICustomerRepository
    {
        private readonly AppDbContext _db;

        public LocalCustomerRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<Customer>> GetAllAsync()
        {
            return await _db.Customers
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<Customer?> GetByIdAsync(int id)
        {
            return await _db.Customers.FindAsync(id);
        }

        public async Task<Customer> SaveAsync(Customer customer)
        {
            if (customer.Id == 0)
                _db.Customers.Add(customer);
            else
                _db.Customers.Update(customer);

            await _db.SaveChangesAsync();
            return customer;
        }

        public async Task DeleteAsync(int id)
        {
            var item = await _db.Customers.FindAsync(id);
            if (item != null)
            {
                _db.Customers.Remove(item);
                await _db.SaveChangesAsync();
            }
        }
    }
}
