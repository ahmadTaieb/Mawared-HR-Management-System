using System.ComponentModel.DataAnnotations;

namespace Mawared.Entities
{
    public class Education
    {
        public Guid Id { get; set; }
        [Required]
        public string Major { get; set; }
        [Required]
        public string Degree { get; set; }
        [Required]
        public DateOnly GraduationDate { get; set; }
        [Required]
        public string StudyLength { get; set; }
        [Required]
        public string InstituteName { get; set; }
        [Required]
        public string Location { get; set; }

        public Guid AppUserId { get; set; }
        public AppUser AppUser { get; set; }
    }
}
