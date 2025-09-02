using Mawared.Entities;

namespace Mawared.Interfaces
{
    public interface IPolicyService
    {
        // إدارة السياسات
        Task<CompanyPolicy> CreatePolicyAsync(CompanyPolicy policy);
        Task<CompanyPolicy> UpdatePolicyAsync(Guid id, CompanyPolicy policy);
        Task DeletePolicyAsync(Guid id);
        Task<CompanyPolicy> GetPolicyAsync(Guid id);
        Task<IEnumerable<CompanyPolicy>> GetAllPoliciesAsync(Guid companyId);

        // تطبيق السياسات
        Task<string> GetPolicyValueAsync(Guid companyId, string key);
        Task<bool> CheckPolicyComplianceAsync(Guid companyId, string policyKey, object contextData);

        // إدارة القواعد
        Task<PolicyRule> AddPolicyRuleAsync(Guid policyId, PolicyRule rule);
        Task RemovePolicyRuleAsync(Guid ruleId);
        Task<IEnumerable<PolicyRule>> GetPolicyRulesAsync(Guid policyId);

        // تطبيق السياسات على وحدات النظام
        //Task ApplyAttendancePoliciesAsync(Attendance attendance);
        //Task ApplyLeavePoliciesAsync(LeaveRequest leaveRequest);
        //Task ApplyEmployeePoliciesAsync(AppUser employee);
        //Task ApplyPayrollPoliciesAsync(Payroll payroll);
    }
}
