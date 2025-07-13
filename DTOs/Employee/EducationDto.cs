using System.ComponentModel.DataAnnotations;

namespace Mawared.DTOs.Employee
{
    public class EducationDto
    {
        public Guid Id { get; set; }

        public string Major { get; set; }

        public string Degree { get; set; }

        public DateOnly GraduationDate { get; set; }

        public string StudyLength { get; set; }

        public string InstituteName { get; set; }

        public string Location { get; set; }

        public Guid AppUserId { get; set; }

    }
}
