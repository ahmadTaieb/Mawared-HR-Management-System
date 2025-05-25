using Mawared.Entities;
using Mawared.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Mawared.Data
{
    public class AssetTypeRepository : IAssetTypeRepository
    {
        private readonly DataContext _context;
        public AssetTypeRepository(DataContext context)
        {
            _context = context;
        }

        public async Task<List<AssetType>> GetByCompanyIdAsync(Guid companyId)
        {
            return await _context.AssetTypes
                .Where(a => a.CompanyId == companyId)
                .ToListAsync();
        }

        public async Task<AssetType?> GetByIdAsync(Guid id)
        {
            return await _context.AssetTypes.FindAsync(id);
        }

        public async Task AddAsync(AssetType assetType)
        {
            await _context.AssetTypes.AddAsync(assetType);
        }

        public void Delete(AssetType assetType)
        {
            _context.AssetTypes.Remove(assetType);
        }
    }
}
