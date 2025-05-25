using Mawared.DTOs.Asset;
using Mawared.Entities;

namespace Mawared.Interfaces
{
    public interface IAssetService
    {
        Task<Guid> CreateAsync(AssetCreateDto dto);
        Task UpdateAsync(AssetUpdateDto dto);
        Task DeleteAsync(Guid id);
        Task<AssetDto> GetByIdAsync(Guid id);
        Task<List<AssetDto>> GetAllAsync(AssetStatus? status);
        Task<List<AssetDto>> FilterByStatusAsync(AssetStatus status);
        Task<IEnumerable<AssetDto>> GetAssetsByUserAsync(Guid userId, AssetStatus? status = null);
        Task<IEnumerable<AssetDto>> GetAssetsByCompanyIdAsync(Guid companyId, AssetStatus? status = null);

    }
}
