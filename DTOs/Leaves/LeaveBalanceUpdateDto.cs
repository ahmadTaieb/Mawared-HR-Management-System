namespace Mawared.DTOs.Leaves
{
    public class LeaveBalanceUpdateDto
    {
        public int AnnualLeave { get; set; }
        public int SickLeave { get; set; }
        public int EmergencyLeave { get; set; }
        public int MaternityLeave { get; set; }
        public int UnpaidLeave { get; set; }
    }
}
