using System.ComponentModel.DataAnnotations;

namespace Mawared.DTOs.Employee
{
    public class EducationDto
    {
        public Guid? Id { get; set; }

        [Required(ErrorMessage = "Major is required")]
        public string Major { get; set; }

        [Required(ErrorMessage = "Degree is required")]
        public string Degree { get; set; }

        [Required(ErrorMessage = "Graduation date is required")]
        public DateOnly GraduationDate { get; set; }

        [Required(ErrorMessage = "Study length is required")]
        public string StudyLength { get; set; }

        [Required(ErrorMessage = "Institute name is required")]
        public string InstituteName { get; set; }

        [Required(ErrorMessage = "Location is required")]
        public string Location { get; set; }

        public Guid AppUserId { get; set; }
    }
}
