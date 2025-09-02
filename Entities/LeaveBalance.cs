namespace Mawared.Entities
{
    public class LeaveBalance
    {
        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }
        public AppUser Employee { get; set; }

        public int AnnualLeave { get; set; }
        public int SickLeave { get; set; }
        public int EmergencyLeave { get; set; }
        public int MaternityLeave { get; set; }
        public int UnpaidLeave { get; set; }

        public int UsedAnnualLeave { get; set; }
        public int UsedSickLeave { get; set; }
        public int UsedEmergencyLeave { get; set; }
        public int UsedMaternityLeave { get; set; }
        public int UsedUnpaidLeave { get; set; }

        public int RemainingAnnualLeave => AnnualLeave - UsedAnnualLeave;
        public int RemainingSickLeave => SickLeave - UsedSickLeave;
        public int RemainingEmergencyLeave => EmergencyLeave - UsedEmergencyLeave;
        public int RemainingMaternityLeave => MaternityLeave - UsedMaternityLeave;

        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }
}
