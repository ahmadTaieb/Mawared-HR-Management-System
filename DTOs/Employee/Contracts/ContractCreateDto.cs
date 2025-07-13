using Mawared.Entities;

namespace Mawared.DTOs.Employee.Contracts
{
    public class ContractCreateDto
    {
        public ContractType ContractType { get; set; }
        public DateOnly StartDate { get; set; }
        public TimeSpan? Period { get; set; }
        public TimeSpan? ContractReminder { get; set; } = TimeSpan.FromDays(90);
        public bool AutoReNew { get; set; } = false;
        public bool TurnContractToIndefinite { get; set; } = true;
        public string? ContractUrl { get; set; }
        public Guid AppUserId { get; set; }
    }
}
