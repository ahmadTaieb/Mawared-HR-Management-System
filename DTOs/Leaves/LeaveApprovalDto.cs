using System.ComponentModel.DataAnnotations;

namespace Mawared.DTOs.Leaves
{
    public class LeaveApprovalDto
    {
        public string? Notes { get; set; }
    }

    public class LeaveRejectionDto
    {
        [Required]
        public string RejectionReason { get; set; }
    }
}
