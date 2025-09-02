using Mawared.Entities;
using System.ComponentModel.DataAnnotations;

namespace Mawared.DTOs.Leaves
{
    public class LeaveRequestCreateDto
    {
        [Required]
        public LeaveType LeaveType { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        [MaxLength(500)]
        public string Reason { get; set; }

        public string? AttachmentUrl { get; set; }
        public string? MedicalReportUrl { get; set; }

        public bool IsHalfDay { get; set; } = false;
        public string? ContactNumber { get; set; }
    }

}
