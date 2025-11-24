using IndustrialSalesMaui.Models;

namespace IndustrialSalesMaui.Services
{
    public class SyncSaleRepository : ISaleRepository
    {
        private readonly ISaleRepository _local;
        private readonly ISaleRepository _remote;

        public SyncSaleRepository(ISaleRepository local, ISaleRepository remote)
        {
            _local = local;
            _remote = remote;
        }

        public async Task<List<Sale>> GetAllAsync()
        {
            var fromApi = await _remote.GetAllAsync();
            return fromApi;
        }

        public async Task<Sale?> GetByIdAsync(int id)
        {
            return await _remote.GetByIdAsync(id);
        }

        public async Task<Sale> SaveAsync(Sale sale)
        {
            var localSaved = await _local.SaveAsync(sale);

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
