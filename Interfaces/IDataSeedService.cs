using Mawared.Entities;

namespace Mawared.Interfaces
{
    // Services/DataSeedService.cs
    public interface IDataSeedService
    {
        Task SeedAttendancePoliciesAsync(Guid companyId, Guid adminUserId);
        Task SeedAllPoliciesAsync(Guid companyId, Guid adminUserId);
        Task SeedAttendancePoliciesWithRulesAsync(Guid companyId, Guid adminUserId);
    }

    public class DataSeedService : IDataSeedService
    {
        private readonly ICompanyPolicyRepository _policyRepository;
        private readonly ILogger<DataSeedService> _logger;

        public DataSeedService(
            ICompanyPolicyRepository policyRepository,
            ILogger<DataSeedService> logger)
        {
            _policyRepository = policyRepository;
            _logger = logger;
        }
        // تحديث DataSeedService.cs
        public async Task SeedAttendancePoliciesWithRulesAsync(Guid companyId, Guid adminUserId)
        {
            try
            {
                var attendancePolicies = GetDefaultAttendancePolicies(companyId, adminUserId);

                foreach (var policy in attendancePolicies)
                {
                    if (!await _policyRepository.PolicyExistsAsync(companyId, policy.Key))
                    {
                        await _policyRepository.AddAsync(policy);

                        // إضافة القواعد المرتبطة بكل سياسة
                        if (policy.Key == "WorkingHours")
                        {
                            var rules = PolicyRulesExtensions.GetDefaultAttendanceRules(policy.Id);
                            foreach (var rule in rules)
                            {
                                await _policyRepository.AddRuleAsync(rule);
                            }
                        }

                        _logger.LogInformation("Seeded attendance policy with rules: {Key}", policy.Key);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error seeding attendance policies with rules");
                throw;
            }
        }
        public async Task SeedAttendancePoliciesAsync(Guid companyId, Guid adminUserId)
        {
            try
            {
                var attendancePolicies = GetDefaultAttendancePolicies(companyId, adminUserId);

                foreach (var policy in attendancePolicies)
                {
                    if (!await _policyRepository.PolicyExistsAsync(companyId, policy.Key))
                    {
                        await _policyRepository.AddAsync(policy);
                        _logger.LogInformation("Seeded attendance policy: {Key}", policy.Key);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error seeding attendance policies");
                throw;
            }
        }

        public async Task SeedAllPoliciesAsync(Guid companyId, Guid adminUserId)
        {
            await SeedAttendancePoliciesAsync(companyId, adminUserId);
            // يمكن إضافة سياسات أخرى هنا لاحقًا
        }

        private List<CompanyPolicy> GetDefaultAttendancePolicies(Guid companyId, Guid adminUserId)
        {
            var policies = new List<CompanyPolicy>
        {
            new CompanyPolicy
            {
                Id = Guid.NewGuid(),
                CompanyId = companyId,
                PolicyType = "Attendance",
                Key = "WorkingHours",
                Value = "08:00-17:00",
                Description = "ساعات العمل الرسمية من 8 صباحًا إلى 5 مساءً",
                AppliesTo = "All",
                IsActive = true,
                CreatedById = adminUserId,
                CreatedAt = DateTime.UtcNow
            },
            new CompanyPolicy
            {
                Id = Guid.NewGuid(),
                CompanyId = companyId,
                PolicyType = "Attendance",
                Key = "LateThreshold",
                Value = "15",
                Description = "عدد الدقائق المسموحة للتأخير بعد وقت الدوام",
                AppliesTo = "All",
                IsActive = true,
                CreatedById = adminUserId,
                CreatedAt = DateTime.UtcNow
            },
            new CompanyPolicy
            {
                Id = Guid.NewGuid(),
                CompanyId = companyId,
                PolicyType = "Attendance",
                Key = "EarlyDepartureThreshold",
                Value = "30",
                Description = "عدد الدقائق المسموحة للمغادرة المبكرة قبل نهاية الدوام",
                AppliesTo = "All",
                IsActive = true,
                CreatedById = adminUserId,
                CreatedAt = DateTime.UtcNow
            },
            new CompanyPolicy
            {
                Id = Guid.NewGuid(),
                CompanyId = companyId,
                PolicyType = "Attendance",
                Key = "BreakTime",
                Value = "60",
                Description = "مدة فترة الراحة بالدقائق",
                AppliesTo = "All",
                IsActive = true,
                CreatedById = adminUserId,
                CreatedAt = DateTime.UtcNow
            },
            new CompanyPolicy
            {
                Id = Guid.NewGuid(),
                CompanyId = companyId,
                PolicyType = "Attendance",
                Key = "OvertimeRate",
                Value = "1.5",
                Description = "معدل الأجر الإضافي (1.5 يعني 150% من الأجر العادي)",
                AppliesTo = "All",
                IsActive = true,
                CreatedById = adminUserId,
                CreatedAt = DateTime.UtcNow
            },
            new CompanyPolicy
            {
                Id = Guid.NewGuid(),
                CompanyId = companyId,
                PolicyType = "Attendance",
                Key = "MaxOvertimeHours",
                Value = "12",
                Description = "الحد الأقصى لساعات العمل الإضافي في الأسبوع",
                AppliesTo = "All",
                IsActive = true,
                CreatedById = adminUserId,
                CreatedAt = DateTime.UtcNow
            },
            new CompanyPolicy
            {
                Id = Guid.NewGuid(),
                CompanyId = companyId,
                PolicyType = "Attendance",
                Key = "AbsentPenalty",
                Value = "1",
                Description = "عدد أيام الرصيد المخصومة عند الغياب غير المبرر",
                AppliesTo = "All",
                IsActive = true,
                CreatedById = adminUserId,
                CreatedAt = DateTime.UtcNow
            },
            new CompanyPolicy
            {
                Id = Guid.NewGuid(),
                CompanyId = companyId,
                PolicyType = "Attendance",
                Key = "GeoFencingRadius",
                Value = "100",
                Description = "نصف قطر المساحة المسموح بها لتسجيل الحضور (بالأمتار)",
                AppliesTo = "All",
                IsActive = true,
                CreatedById = adminUserId,
                CreatedAt = DateTime.UtcNow
            },
            new CompanyPolicy
            {
                Id = Guid.NewGuid(),
                CompanyId = companyId,
                PolicyType = "Attendance",
                Key = "FlexibleHours",
                Value = "false",
                Description = "هل نظام الساعات المرنة مفعل؟",
                AppliesTo = "All",
                IsActive = true,
                CreatedById = adminUserId,
                CreatedAt = DateTime.UtcNow
            },
            new CompanyPolicy
            {
                Id = Guid.NewGuid(),
                CompanyId = companyId,
                PolicyType = "Attendance",
                Key = "RemoteWorkAllowed",
                Value = "true",
                Description = "هل العمل عن بُعد مسموح؟",
                AppliesTo = "All",
                IsActive = true,
                CreatedById = adminUserId,
                CreatedAt = DateTime.UtcNow
            }
        };

            return policies;
        }
    }
    // Extensions/PolicyRulesExtensions.cs
    public static class PolicyRulesExtensions
    {
        public static List<PolicyRule> GetDefaultAttendanceRules(Guid policyId)
        {
            return new List<PolicyRule>
        {
            new PolicyRule
            {
                Id = Guid.NewGuid(),
                PolicyId = policyId,
                Condition = "CheckInTime > WorkingHoursStart.AddMinutes(LateThreshold) && !IsRemoteWork",
                Action = "MarkAsLate",
                Priority = 1,
                ErrorMessage = "تم تسجيل الحضور متأخرًا"
            },
            new PolicyRule
            {
                Id = Guid.NewGuid(),
                PolicyId = policyId,
                Condition = "CheckOutTime < WorkingHoursEnd.AddMinutes(-EarlyDepartureThreshold) && !IsRemoteWork",
                Action = "MarkAsEarlyDeparture",
                Priority = 2,
                ErrorMessage = "تم تسجيل المغادرة مبكرًا"
            },
            new PolicyRule
            {
                Id = Guid.NewGuid(),
                PolicyId = policyId,
                Condition = "TotalWorkedHours < (WorkingHoursDuration - BreakTime) * 0.5",
                Action = "MarkAsHalfDayAbsent",
                Priority = 3,
                ErrorMessage = "تم تسجيل نصف يوم غياب"
            },
            new PolicyRule
            {
                Id = Guid.NewGuid(),
                PolicyId = policyId,
                Condition = "CheckInTime == null && CheckOutTime == null",
                Action = "MarkAsAbsent",
                Priority = 4,
                ErrorMessage = "تم تسجيل يوم غياب كامل"
            },
            new PolicyRule
            {
                Id = Guid.NewGuid(),
                PolicyId = policyId,
                Condition = "OvertimeHours > MaxOvertimeHours",
                Action = "RequireManagerOvertimeApproval",
                Priority = 5,
                ErrorMessage = "ساعات العمل الإضافي تتجاوز الحد المسموح، تحتاج موافقة المدير"
            },
            new PolicyRule
            {
                Id = Guid.NewGuid(),
                PolicyId = policyId,
                Condition = "DistanceFromOffice > GeoFencingRadius && !IsRemoteWork",
                Action = "FlagAsSuspiciousLocation",
                Priority = 6,
                ErrorMessage = "موقع تسجيل الحضور خارج النطاق المسموح"
            }
        };
        }
    }
}
