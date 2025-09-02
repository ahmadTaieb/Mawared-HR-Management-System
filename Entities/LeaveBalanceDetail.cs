namespace Mawared.Entities
{
    public class LeaveBalanceDetail
    {
        public Guid Id { get; set; }
        public Guid LeaveBalanceId { get; set; }
        public LeaveBalance LeaveBalance { get; set; }
        public LeaveType Type { get; set; }
        public int Total { get; set; }
        public int Used { get; set; }
        public int Remaining => Total - Used;
    }

}
