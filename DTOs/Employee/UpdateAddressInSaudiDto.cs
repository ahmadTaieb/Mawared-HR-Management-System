namespace Mawared.DTOs.Employee
{
    public class UpdateAddressInSaudiDto
    {
        public string? BuildingNumber { get; set; }
        public string? StreatName { get; set; }
        public string? District { get; set; }
        public string? PostalCode { get; set; }
        public string? ShortAddress { get; set; }
        public IFormFile? AddressAttachment { get; set; }
    }
}
