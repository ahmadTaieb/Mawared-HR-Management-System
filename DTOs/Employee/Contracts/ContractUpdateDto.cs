using Mawared.Entities;

namespace Mawared.DTOs.Employee.Contracts
{
    public class ContractUpdateDto
    {
        public ContractType? ContractType { get; set; }
        public DateOnly? StartDate { get; set; }
        public TimeSpan? Period { get; set; }
        public TimeSpan? ContractReminder { get; set; }
        public bool? AutoReNew { get; set; }
        public bool? TurnContractToIndefinite { get; set; }
        public string? ContractUrl { get; set; }
        public Guid? AppUserId { get; set; }
    }
}
