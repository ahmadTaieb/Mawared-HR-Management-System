using System.ComponentModel.DataAnnotations;

namespace Mawared.DTOs.Employee
{
    public class UpdateIdIqamaDto
    {
        [Required(ErrorMessage = "ID/Iqama number is required")]
        [MinLength(9, ErrorMessage = "ID/Iqama number must be at least 9 characters")]
        [MaxLength(20, ErrorMessage = "ID/Iqama number cannot exceed 20 characters")]
        public string Id_IqamaNumber { get; set; }

        [StringLength(100, ErrorMessage = "Issue place cannot exceed 100 characters")]
        public string? Id_IqamaIssuePlace { get; set; }

        public DateOnly? Id_IqamaIssueDate { get; set; }

        public DateOnly? Id_IqamaIssueExpiry { get; set; }

        [FileExtensions(Extensions = "jpg,jpeg,png,pdf", ErrorMessage = "Only jpg, jpeg, png, and pdf files are allowed")]
        public IFormFile? IqamaFile { get; set; }
    }
}
