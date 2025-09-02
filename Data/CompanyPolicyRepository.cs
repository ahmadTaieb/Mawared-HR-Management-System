using Mawared.Entities;
using Mawared.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;

namespace Mawared.Data
{
    public class CompanyPolicyRepository : ICompanyPolicyRepository
    {
        private readonly DataContext _context;
        private readonly ILogger<CompanyPolicyRepository> _logger;

        public CompanyPolicyRepository(DataContext context, ILogger<CompanyPolicyRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<CompanyPolicy> GetByIdAsync(Guid id)
        {
            try
            {
                return await _context.CompanyPolicies
                    .Include(p => p.PolicyRules)
                    .Include(p => p.Company)
                    .FirstOrDefaultAsync(p => p.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting policy by ID: {Id}", id);
                throw;
            }
        }

        public async Task<IEnumerable<CompanyPolicy>> GetAllAsync()
        {
            try
            {
                return await _context.CompanyPolicies
                    .Include(p => p.PolicyRules)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all policies");
                throw;
            }
        }

        public async Task AddAsync(CompanyPolicy policy)
        {
            try
            {
                await _context.CompanyPolicies.AddAsync(policy);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding policy");
                throw;
            }
        }

        public async Task UpdateAsync(CompanyPolicy policy)
        {
            try
            {
                policy.UpdatedAt = DateTime.UtcNow;
                _context.CompanyPolicies.Update(policy);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating policy: {Id}", policy.Id);
                throw;
            }
        }

        public async Task DeleteAsync(Guid id)
        {
            try
            {
                var policy = await GetByIdAsync(id);
                if (policy != null)
                {
                    _context.CompanyPolicies.Remove(policy);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting policy: {Id}", id);
                throw;
            }
        }

        public async Task<CompanyPolicy> GetByKeyAsync(Guid companyId, string key)
        {
            try
            {
                return await _context.CompanyPolicies
                    .Include(p => p.PolicyRules)
                    .FirstOrDefaultAsync(p =>
                        p.CompanyId == companyId &&
                        p.Key == key &&
                        p.IsActive &&
                        (p.EffectiveFrom == null || p.EffectiveFrom <= DateTime.UtcNow) &&
                        (p.EffectiveTo == null || p.EffectiveTo >= DateTime.UtcNow));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting policy by key: {Key} for company: {CompanyId}", key, companyId);
                throw;
            }
        }

        public async Task<IEnumerable<CompanyPolicy>> GetByTypeAsync(Guid companyId, string policyType)
        {
            try
            {
                return await _context.CompanyPolicies
                    .Where(p =>
                        p.CompanyId == companyId &&
                        p.PolicyType == policyType &&
                        p.IsActive &&
                        (p.EffectiveFrom == null || p.EffectiveFrom <= DateTime.UtcNow) &&
                        (p.EffectiveTo == null || p.EffectiveTo >= DateTime.UtcNow))
                    .Include(p => p.PolicyRules)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting policies by type: {PolicyType} for company: {CompanyId}", policyType, companyId);
                throw;
            }
        }

        public async Task<IEnumerable<CompanyPolicy>> GetActivePoliciesAsync(Guid companyId)
        {
            try
            {
                return await _context.CompanyPolicies
                    .Where(p =>
                        p.CompanyId == companyId &&
                        p.IsActive &&
                        (p.EffectiveFrom == null || p.EffectiveFrom <= DateTime.UtcNow) &&
                        (p.EffectiveTo == null || p.EffectiveTo >= DateTime.UtcNow))
                    .Include(p => p.PolicyRules)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting active policies for company: {CompanyId}", companyId);
                throw;
            }
        }

        public async Task<bool> PolicyExistsAsync(Guid companyId, string key)
        {
            try
            {
                return await _context.CompanyPolicies
                    .AnyAsync(p =>
                        p.CompanyId == companyId &&
                        p.Key == key);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if policy exists: {Key} for company: {CompanyId}", key, companyId);
                throw;
            }
        }

        public async Task AddRuleAsync(PolicyRule rule)
        {
            try
            {
                await _context.PolicyRules.AddAsync(rule);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding policy rule");
                throw;
            }
        }

        public async Task<IEnumerable<PolicyRule>> GetRulesForPolicyAsync(Guid policyId)
        {
            try
            {
                return await _context.PolicyRules
                    .Where(r => r.PolicyId == policyId)
                    .OrderBy(r => r.Priority)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting rules for policy: {PolicyId}", policyId);
                throw;
            }
        }

        public async Task RemoveRuleAsync(Guid ruleId)
        {
            try
            {
                var rule = await _context.PolicyRules.FindAsync(ruleId);
                if (rule != null)
                {
                    _context.PolicyRules.Remove(rule);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing policy rule: {RuleId}", ruleId);
                throw;
            }
        }
    }
}
