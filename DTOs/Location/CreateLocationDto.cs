using System;
using System.ComponentModel.DataAnnotations;

namespace Mawared.DTOs
{
    public class CreateLocationDto
    {
        [Required]
        public string NameAr { get; set; }
        [Required]
        public string NameEn { get; set; }
        [Required]
        public Guid CompanyId { get; set; }
        public Guid? ParentId { get; set; }
        public Guid? ManagerId { get; set; }
    }
}
