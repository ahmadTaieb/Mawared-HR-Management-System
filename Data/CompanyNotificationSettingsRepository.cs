using Mawared.DTOs;
using Mawared.Entities;
using Mawared.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Mawared.Data
{
    public class CompanyNotificationSettingsRepository : ICompanyNotificationSettingsRepository
    {
        private readonly DataContext _context;

        public CompanyNotificationSettingsRepository(DataContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(CompanyNotificationSettings companyNotificationSettings)
        {
             await _context.CompanyNotificationSettings.AddAsync(companyNotificationSettings);
        }

        public async Task<CompanyNotificationSettings> GetByCompanyIdAsync(Guid companyId)
        {
            return await _context.CompanyNotificationSettings.FirstOrDefaultAsync(n => n.CompanyId == companyId);
        }

        public async Task UpdateAsync(CompanyNotificationSettings settings)
        {
            _context.Entry(settings).State = EntityState.Modified;
            
        }
    }

}
