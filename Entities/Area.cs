namespace Mawared.Entities
{
    public class Area
    {
        public Guid Id { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
        public string Region { get; set; }
        public string? AddressEn { get; set; }
        public string? AddressAr {  get; set; }

    }
}
