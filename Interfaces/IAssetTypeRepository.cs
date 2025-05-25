using Mawared.Entities;

namespace Mawared.Interfaces
{
    public interface IAssetTypeRepository
    {
        Task<List<AssetType>> GetByCompanyIdAsync(Guid companyId);
        Task<AssetType?> GetByIdAsync(Guid id);
        Task AddAsync(AssetType assetType);
        void Delete(AssetType assetType);
    }
}
