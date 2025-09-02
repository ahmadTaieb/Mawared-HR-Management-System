using Mawared.Entities;

namespace Mawared.Interfaces
{
    public interface ICompanyPolicyRepository
    {
        // العمليات الأساسية
        Task<CompanyPolicy> GetByIdAsync(Guid id);
        Task<IEnumerable<CompanyPolicy>> GetAllAsync();
        Task AddAsync(CompanyPolicy policy);
        Task UpdateAsync(CompanyPolicy policy);
        Task DeleteAsync(Guid id);

        // العمليات المتخصصة
        Task<CompanyPolicy> GetByKeyAsync(Guid companyId, string key);
        Task<IEnumerable<CompanyPolicy>> GetByTypeAsync(Guid companyId, string policyType);
        Task<IEnumerable<CompanyPolicy>> GetActivePoliciesAsync(Guid companyId);
        Task<bool> PolicyExistsAsync(Guid companyId, string key);

        // القواعد المركبة
        Task AddRuleAsync(PolicyRule rule);
        Task<IEnumerable<PolicyRule>> GetRulesForPolicyAsync(Guid policyId);
        Task RemoveRuleAsync(Guid ruleId);
    }
}
