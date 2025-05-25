using Mawared.Entities;

namespace Mawared.Interfaces
{
    public interface IAssetRepository
    {
        Task AddAsync(Asset entity);
        void Delete(Asset entity);
        Task<Asset?> GetByIdAsync(Guid id);
        Task<List<Asset>> GetAllAsync(AssetStatus? status);
        void Update(Asset entity);
        Task<List<Asset>> FilterByStatusAsync(AssetStatus status);
        Task<IEnumerable<Asset>> GetAssetsByUserAsync(Guid userId, AssetStatus? status = null);
        Task<IEnumerable<Asset>> GetAssetsByCompanyIdAsync(Guid companyId, AssetStatus? status = null);

    }
}
