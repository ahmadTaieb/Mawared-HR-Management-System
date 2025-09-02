using AutoMapper;
using Mawared.Entities;
using Mawared.Interfaces;

namespace Mawared.Services
{
    public class PolicyService : IPolicyService
    {
        private readonly ICompanyPolicyRepository _policyRepository;
        private readonly ILogger<PolicyService> _logger;
        private readonly IMapper _mapper;

        public PolicyService(
            ICompanyPolicyRepository policyRepository,
            ILogger<PolicyService> logger,
            IMapper mapper)
        {
            _policyRepository = policyRepository;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<CompanyPolicy> CreatePolicyAsync(CompanyPolicy policy)
        {
            try
            {
                if (await _policyRepository.PolicyExistsAsync(policy.CompanyId, policy.Key))
                {
                    throw new InvalidOperationException($"Policy with key '{policy.Key}' already exists.");
                }

                policy.CreatedAt = DateTime.UtcNow;
                policy.IsActive = true;
                await _policyRepository.AddAsync(policy);
                return policy;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating policy");
                throw;
            }
        }

        public async Task<CompanyPolicy> UpdatePolicyAsync(Guid id, CompanyPolicy policy)
        {
            try
            {
                var existingPolicy = await _policyRepository.GetByIdAsync(id);
                if (existingPolicy == null)
                {
                    throw new KeyNotFoundException($"Policy with ID {id} not found.");
                }

                _mapper.Map(policy, existingPolicy);
                existingPolicy.UpdatedAt = DateTime.UtcNow;

                await _policyRepository.UpdateAsync(existingPolicy);
                return existingPolicy;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating policy: {Id}", id);
                throw;
            }
        }

        public async Task DeletePolicyAsync(Guid id)
        {
            try
            {
                await _policyRepository.DeleteAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting policy: {Id}", id);
                throw;
            }
        }

        public async Task<CompanyPolicy> GetPolicyAsync(Guid id)
        {
            try
            {
                return await _policyRepository.GetByIdAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting policy: {Id}", id);
                throw;
            }
        }

        public async Task<IEnumerable<CompanyPolicy>> GetAllPoliciesAsync(Guid companyId)
        {
            try
            {
                return await _policyRepository.GetActivePoliciesAsync(companyId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all policies for company: {CompanyId}", companyId);
                throw;
            }
        }

        public async Task<string> GetPolicyValueAsync(Guid companyId, string key)
        {
            try
            {
                var policy = await _policyRepository.GetByKeyAsync(companyId, key);
                return policy?.Value;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting policy value for key: {Key} and company: {CompanyId}", key, companyId);
                throw;
            }
        }

        public async Task<bool> CheckPolicyComplianceAsync(Guid companyId, string policyKey, object contextData)
        {
            try
            {
                var policy = await _policyRepository.GetByKeyAsync(companyId, policyKey);
                if (policy == null) return true;

                var rules = await _policyRepository.GetRulesForPolicyAsync(policy.Id);
                foreach (var rule in rules.OrderBy(r => r.Priority))
                {
                    //if (!EvaluateCondition(rule.Condition, contextData))
                    //{
                    //    return false;
                    //}
                }
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking policy compliance for key: {Key} and company: {CompanyId}", policyKey, companyId);
                throw;
            }
        }

        public async Task<PolicyRule> AddPolicyRuleAsync(Guid policyId, PolicyRule rule)
        {
            try
            {
                rule.PolicyId = policyId;
                await _policyRepository.AddRuleAsync(rule);
                return rule;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding policy rule for policy: {PolicyId}", policyId);
                throw;
            }
        }

        public async Task RemovePolicyRuleAsync(Guid ruleId)
        {
            try
            {
                await _policyRepository.RemoveRuleAsync(ruleId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing policy rule: {RuleId}", ruleId);
                throw;
            }
        }

        public async Task<IEnumerable<PolicyRule>> GetPolicyRulesAsync(Guid policyId)
        {
            try
            {
                return await _policyRepository.GetRulesForPolicyAsync(policyId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting rules for policy: {PolicyId}", policyId);
                throw;
            }
        }

        //public async Task ApplyAttendancePoliciesAsync(Attendance attendance)
        //{
        //    try
        //    {
        //        var policies = await _policyRepository.GetByTypeAsync(attendance.CompanyId, "Attendance");
        //        foreach (var policy in policies)
        //        {
        //            var rules = await _policyRepository.GetRulesForPolicyAsync(policy.Id);
        //            foreach (var rule in rules.OrderBy(r => r.Priority))
        //            {
        //                if (EvaluateCondition(rule.Condition, attendance))
        //                {
        //                    ExecuteAction(rule.Action, attendance);
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error applying attendance policies");
        //        throw;
        //    }
        //}

        //public async Task ApplyLeavePoliciesAsync(LeaveRequest leaveRequest)
        //{
        //    try
        //    {
        //        var policies = await _policyRepository.GetByTypeAsync(leaveRequest.CompanyId, "Leave");
        //        foreach (var policy in policies)
        //        {
        //            if (policy.Key == "AnnualLeaveMax" && leaveRequest.Type == LeaveType.Annual)
        //            {
        //                var maxDays = int.Parse(policy.Value);
        //                if (leaveRequest.Days > maxDays)
        //                {
        //                    throw new PolicyViolationException(
        //                        $"Annual leave request exceeds maximum allowed days ({maxDays}).",
        //                        policy.Key,
        //                        policy.Value);
        //                }
        //            }

        //            var rules = await _policyRepository.GetRulesForPolicyAsync(policy.Id);
        //            foreach (var rule in rules.OrderBy(r => r.Priority))
        //            {
        //                if (EvaluateCondition(rule.Condition, leaveRequest))
        //                {
        //                    ExecuteAction(rule.Action, leaveRequest);
        //                }
        //            }
        //        }
        //    }
        //    catch (PolicyViolationException)
        //    {
        //        throw;
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error applying leave policies");
        //        throw;
        //    }
        //}

        //public async Task ApplyEmployeePoliciesAsync(AppUser employee)
        //{
        //    try
        //    {
        //        var policies = await _policyRepository.GetByTypeAsync((Guid)employee.CompanyId, "Employee");
        //        foreach (var policy in policies)
        //        {
        //            var rules = await _policyRepository.GetRulesForPolicyAsync(policy.Id);
        //            foreach (var rule in rules.OrderBy(r => r.Priority))
        //            {
        //                if (EvaluateCondition(rule.Condition, employee))
        //                {
        //                    ExecuteAction(rule.Action, employee);
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error applying employee policies");
        //        throw;
        //    }
        //}



        //private bool EvaluateCondition(string condition, object context)
        //{
        //    try
        //    {
        //        // تنفيذ فعلي لتقييم الشرط باستخدام مكتبة مثل DynamicExpresso
        //        // هذا مثال مبسط للتوضيح فقط
        //        if (condition.Contains("Request.Days >"))
        //        {
        //            var daysValue = int.Parse(condition.Split('>')[1].Trim());
        //            if (context is LeaveRequest leaveRequest)
        //            {
        //                return leaveRequest.Days > daysValue;
        //            }
        //        }
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error evaluating condition: {Condition}", condition);
        //        throw new Exception("Error evaluating policy condition", ex);
        //    }
        //}

        //private void ExecuteAction(string action, object context)
        //{
        //    try
        //    {
        //        // تنفيذ فعلي للإجراء
        //        switch (action)
        //        {
        //            case "RequireManagerApproval":
        //                if (context is LeaveRequest leaveRequest)
        //                {
        //                    leaveRequest.Status = LeaveStatus.PendingApproval;
        //                }
        //                break;

        //            case "RequireHRApproval":
        //                if (context is LeaveRequest leaveReq)
        //                {
        //                    leaveReq.Status = LeaveStatus.HRApprovalPending;
        //                }
        //                break;

        //            case "MarkAsLate":
        //                if (context is Attendance attendance)
        //                {
        //                    attendance.Status = AttendanceStatus.Late;
        //                }
        //                break;

        //                // يمكن إضافة المزيد من الإجراءات هنا
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error executing action: {Action}", action);
        //        throw new Exception("Error executing policy action", ex);
        //    }
        //}
    }
}
