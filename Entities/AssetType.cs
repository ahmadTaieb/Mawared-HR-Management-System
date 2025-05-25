using System.ComponentModel.DataAnnotations;

namespace Mawared.Entities
{
    public class AssetType
    {
        public Guid Id { get; set; }
        public Guid CompanyId { get; set; }
        public Company? Company { get; set; }
        [Required]
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public bool AllowEmployeesToRequest { get; set; } = true;

    }
}
