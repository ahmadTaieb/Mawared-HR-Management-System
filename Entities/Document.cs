using System.ComponentModel.DataAnnotations;

namespace Mawared.Entities
{
    public class Document
    {
        public Guid Id { get; set; }
        [Required]
        public Guid CompanyId { get; set; }
        public Company Company { get; set; }
        [Required]
        public string Name { get; set; }
        public string? Description { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public bool IncludeInEmployeeProfile {  get; set; } = false;
        [Required]
        public string Url { get; set; }
    }
}
