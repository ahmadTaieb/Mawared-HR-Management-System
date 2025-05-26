using Mawared.Data;
using Mawared.Helpers.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Mawared.Helpers
{
    public class DuplicateChecker : IDuplicateChecker
    {
        private readonly DataContext _context;

        public DuplicateChecker(DataContext context)
        {
            _context = context;
        }

        public async Task<bool> IsDuplicateAsync<TEntity>(ICompanyNamedEntity entity)
            where TEntity : class, ICompanyNamedEntity
        {
            return await _context.Set<TEntity>().AnyAsync(e =>
                e.CompanyId == entity.CompanyId &&
                (e.NameAr == entity.NameAr || e.NameEn == entity.NameEn));
        }
    }

}
