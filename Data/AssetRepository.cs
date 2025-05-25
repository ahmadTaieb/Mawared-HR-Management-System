using Mawared.Entities;
using Mawared.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Mawared.Data
{
    public class AssetRepository : IAssetRepository
    {
        private readonly DataContext _context;
        public AssetRepository(DataContext context) => _context = context;

        public async Task AddAsync(Asset entity) => await _context.Assets.AddAsync(entity);
        public void Delete(Asset entity) => _context.Assets.Remove(entity);
        public async Task<Asset?> GetByIdAsync(Guid id) => await _context.Assets.Include(x => x.AssetType).FirstOrDefaultAsync(x => x.Id == id);
        public async Task<List<Asset>> GetAllAsync(AssetStatus? status)
        {
            var query = _context.Assets.Include(x => x.AssetType).AsQueryable();
            if (status.HasValue) query = query.Where(x => x.Status == status);
            return await query.ToListAsync();
        }
        public void Update(Asset entity) => _context.Assets.Update(entity);
        public async Task<IEnumerable<Asset>> GetAssetsByUserAsync(Guid userId, AssetStatus? status = null)
        {
            var user = await _context.Users
                .Include(u => u.Company)
                .FirstOrDefaultAsync(u => u.Id == userId);

            var query = _context.Assets
                .Include(a => a.AssetType)
                .Where(a => a.AppUserId == userId && a.AssetType.CompanyId == user.CompanyId);

            if (status.HasValue)
                query = query.Where(a => a.Status == status.Value);

            return await query.ToListAsync();
        }
        public async Task<IEnumerable<Asset>> GetAssetsByCompanyIdAsync(Guid companyId, AssetStatus? status = null)
        {
            var query = _context.Assets
                .Include(a => a.AssetType)
                .Where(a => a.AssetType.CompanyId == companyId);

            if (status.HasValue)
                query = query.Where(a => a.Status == status.Value);

            return await query.ToListAsync();
        }

        public async Task<List<Asset>> FilterByStatusAsync(AssetStatus status)
        {
            return await _context.Assets.Where(x => x.Status == status).ToListAsync();
        }
    }
}
