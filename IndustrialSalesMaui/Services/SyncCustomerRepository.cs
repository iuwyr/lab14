using IndustrialSalesMaui.Models;

namespace IndustrialSalesMaui.Services
{
    public class SyncCustomerRepository : ICustomerRepository
    {
        private readonly ICustomerRepository _local;
        private readonly ICustomerRepository _remote;

        public SyncCustomerRepository(ICustomerRepository local, ICustomerRepository remote)
        {
            _local = local;
            _remote = remote;
        }

        public async Task<List<Customer>> GetAllAsync()
        {
            var fromApi = await _remote.GetAllAsync();
            return fromApi;
        }

        public async Task<Customer?> GetByIdAsync(int id)
        {
            return await _remote.GetByIdAsync(id);
        }

        public async Task<Customer> SaveAsync(Customer customer)
        {
            var localSaved = await _local.SaveAsync(customer);

            var remoteSaved = await _remote.SaveAsync(localSaved);

            if (localSaved.Id != remoteSaved.Id)
            {
                localSaved.Id = remoteSaved.Id;
                await _local.SaveAsync(localSaved);
            }

            return remoteSaved;
        }

        public async Task DeleteAsync(int id)
        {
            await _local.DeleteAsync(id);
            await _remote.DeleteAsync(id);
        }
    }
}
