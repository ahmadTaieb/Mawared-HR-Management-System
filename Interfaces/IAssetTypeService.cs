using Mawared.DTOs.AssetType;

namespace Mawared.Interfaces
{
    public interface IAssetTypeService
    {
        Task<List<AssetTypeDto>> GetByCompanyIdAsync(Guid companyId);
        Task<AssetTypeDto> GetByIdAsync(Guid id);
        Task<Guid> CreateAsync(AssetTypeCreateDto dto);
        Task UpdateAsync(Guid id, AssetTypeUpdateDto dto);
        Task DeleteAsync(Guid id);
    }

}
