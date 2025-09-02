using System.ComponentModel.DataAnnotations;

namespace Mawared.DTOs.Leaves
{
    public class LeaveRequestUpdateDto
    {
        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [MaxLength(500)]
        public string Reason { get; set; }

        public string? AttachmentUrl { get; set; }
        public string? MedicalReportUrl { get; set; }

        public bool IsHalfDay { get; set; }
        public string? ContactNumber { get; set; }
    }
}
