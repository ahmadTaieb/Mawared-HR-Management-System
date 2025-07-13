using Mawared.Entities;
using Mawared.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;

namespace Mawared.Data
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly DataContext _context;

        public TransactionRepository(DataContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Transaction entity)
        {
            await _context.Transactions.AddAsync(entity);
        }

        public async Task RemoveAsync(Transaction entity)
        {
            _context.Transactions.Remove(entity);
        }

        public async Task<Transaction?> GetByIdAsync(Guid id)
        {
            return await _context.Transactions.FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<IEnumerable<Transaction>> GetAllByUserAsync(Guid userId)
        {
            return await _context.Transactions.Where(x => x.AppUserId == userId).ToListAsync();
        }

        
        public async Task UpdateAsync(Transaction entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
        }
    }

}
