namespace Mawared.DTOs.Leaves
{
    public class LeaveBalanceDto
    {
        public Guid EmployeeId { get; set; }
        public string EmployeeName { get; set; }

        public int AnnualLeave { get; set; }
        public int UsedAnnualLeave { get; set; }
        public int RemainingAnnualLeave { get; set; }

        public int SickLeave { get; set; }
        public int UsedSickLeave { get; set; }
        public int RemainingSickLeave { get; set; }

        public int EmergencyLeave { get; set; }
        public int UsedEmergencyLeave { get; set; }
        public int RemainingEmergencyLeave { get; set; }

        public int MaternityLeave { get; set; }
        public int UsedMaternityLeave { get; set; }
        public int RemainingMaternityLeave { get; set; }

        public int UnpaidLeave { get; set; }
        public int UsedUnpaidLeave { get; set; }
        public int RemainingUnpaidLeave { get; set; }


        public DateTime LastUpdated { get; set; }
    }
}
