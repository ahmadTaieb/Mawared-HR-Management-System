using AutoMapper;
using Mawared.DTOs.CompanyPolicy;
using Mawared.Entities;
using Mawared.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Mawared.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize(Roles = "Admin")]
    public class CompanyPolicyController : ControllerBase
    {
        private readonly IPolicyService _policyService;
        private readonly ILogger<CompanyPolicyController> _logger;
        private readonly IMapper _mapper;

        public CompanyPolicyController(
            IPolicyService policyService,
            ILogger<CompanyPolicyController> logger,
            IMapper mapper)
        {
            _policyService = policyService;
            _logger = logger;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPolicies()
        {
            try
            {
                var companyId = GetCurrentUserCompanyId();
                var policies = await _policyService.GetAllPoliciesAsync(companyId);
                return Ok(policies);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all policies");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPolicyById(Guid id)
        {
            try
            {
                var policy = await _policyService.GetPolicyAsync(id);
                if (policy == null)
                {
                    return NotFound(new { Message = "Policy not found" });
                }
                return Ok(policy);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting policy by ID: {Id}", id);
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreatePolicy([FromBody] CompanyPolicyCreateDto createDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var policy = _mapper.Map<CompanyPolicy>(createDto);
                policy.CompanyId = GetCurrentUserCompanyId();
                policy.CreatedById = GetCurrentUserId();

                var createdPolicy = await _policyService.CreatePolicyAsync(policy);
                return CreatedAtAction(nameof(GetPolicyById),
                    new { id = createdPolicy.Id },
                    _mapper.Map<CompanyPolicyDto>(createdPolicy));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating policy");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePolicy(Guid id, [FromBody] CompanyPolicyUpdateDto updateDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var existingPolicy = await _policyService.GetPolicyAsync(id);
                if (existingPolicy == null)
                {
                    return NotFound(new { Message = "Policy not found" });
                }

                if (existingPolicy.CompanyId != GetCurrentUserCompanyId())
                {
                    return Forbid();
                }

                _mapper.Map(updateDto, existingPolicy);
                existingPolicy.UpdatedById = GetCurrentUserId();

                var updatedPolicy = await _policyService.UpdatePolicyAsync(id, existingPolicy);
                return Ok(_mapper.Map<CompanyPolicyDto>(updatedPolicy));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating policy: {Id}", id);
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePolicy(Guid id)
        {
            try
            {
                var policy = await _policyService.GetPolicyAsync(id);
                if (policy == null)
                {
                    return NotFound(new { Message = "Policy not found" });
                }

                if (policy.CompanyId != GetCurrentUserCompanyId())
                {
                    return Forbid();
                }

                await _policyService.DeletePolicyAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting policy: {Id}", id);
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        [HttpGet("{policyId}/rules")]
        public async Task<IActionResult> GetPolicyRules(Guid policyId)
        {
            try
            {
                var policy = await _policyService.GetPolicyAsync(policyId);
                if (policy == null || policy.CompanyId != GetCurrentUserCompanyId())
                {
                    return NotFound(new { Message = "Policy not found" });
                }

                var rules = await _policyService.GetPolicyRulesAsync(policyId);
                return Ok(_mapper.Map<IEnumerable<PolicyRuleDto>>(rules));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting rules for policy: {PolicyId}", policyId);
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        [HttpPost("{policyId}/rules")]
        public async Task<IActionResult> AddPolicyRule(Guid policyId, [FromBody] PolicyRuleCreateDto createDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var policy = await _policyService.GetPolicyAsync(policyId);
                if (policy == null || policy.CompanyId != GetCurrentUserCompanyId())
                {
                    return NotFound(new { Message = "Policy not found" });
                }

                var rule = _mapper.Map<PolicyRule>(createDto);
                var createdRule = await _policyService.AddPolicyRuleAsync(policyId, rule);

                return CreatedAtAction(nameof(GetPolicyRules),
                    new { policyId },
                    _mapper.Map<PolicyRuleDto>(createdRule));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding rule to policy: {PolicyId}", policyId);
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        [HttpDelete("rules/{ruleId}")]
        public async Task<IActionResult> RemovePolicyRule(Guid ruleId)
        {
            try
            {
                await _policyService.RemovePolicyRuleAsync(ruleId);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing policy rule: {RuleId}", ruleId);
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        [HttpGet("value/{key}")]
        public async Task<IActionResult> GetPolicyValue(string key)
        {
            try
            {
                var companyId = GetCurrentUserCompanyId();
                var value = await _policyService.GetPolicyValueAsync(companyId, key);
                if (value == null)
                {
                    return NotFound(new { Message = "Policy not found" });
                }
                return Ok(new { Key = key, Value = value });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting policy value for key: {Key}", key);
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        [HttpPost("compliance/{policyKey}")]
        public async Task<IActionResult> CheckPolicyCompliance(string policyKey, [FromBody] object contextData)
        {
            try
            {
                var companyId = GetCurrentUserCompanyId();
                var isCompliant = await _policyService.CheckPolicyComplianceAsync(companyId, policyKey, contextData);
                return Ok(new { IsCompliant = isCompliant });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking policy compliance for key: {Key}", policyKey);
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        private Guid GetCurrentUserCompanyId()
        {
            return Guid.Parse(User.Claims.FirstOrDefault(c => c.Type == "CompanyId")?.Value);
        }

        private Guid GetCurrentUserId()
        {
            return Guid.Parse(User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value);
        }
    }
}
