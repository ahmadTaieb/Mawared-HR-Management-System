namespace Mawared.Entities
{
    public class Contract
    {
        public Guid Id { get; set; }
        public TimeSpan Period { get ; set; }
        public ContractType ContractType { get; set; }
        public DateOnly StartDate { get; set; }
        public TimeSpan? ProbationPeriod { get; set; }
        public TimeSpan ContractReminder { get; set; } = TimeSpan.FromDays(90);
        public bool AutoReNew {  get; set; } = false ;
        public bool TurnContractToIndefinite { get; set; } = true ;
        public string? ContractUrl { get; set; }
        public ContractStatus Status { get; set; } = ContractStatus.Active;
        public Guid AppUserId { get; set; }
        public AppUser? AppUser { get; set; }
    }

    public enum ContractType
    {
        FixedTerm,
        Indefinite ,

    }
    public enum ContractStatus
    {
        Active,
        Expired,
        Terminated,
        Pending
    }




}
