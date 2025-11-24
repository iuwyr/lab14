using IndustrialSalesMaui.Models;

namespace IndustrialSalesMaui.Services
{
    public class SyncProductRepository : IProductRepository
    {
        private readonly IProductRepository _local;
        private readonly IProductRepository _remote;

        public SyncProductRepository(IProductRepository local, IProductRepository remote)
        {
            _local = local;
            _remote = remote;
        }

        public async Task<List<Product>> GetAllAsync()
        {
            var fromApi = await _remote.GetAllAsync();
            return fromApi;
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _remote.GetByIdAsync(id);
        }

        public async Task<Product> SaveAsync(Product product)
        {
            var localSaved = await _local.SaveAsync(product);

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
