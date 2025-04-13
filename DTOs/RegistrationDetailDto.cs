namespace Mawared.DTOs
{
    public class RegistrationDetailDto : RegistrationDto
    {
        public Guid Id { get; set; }
        public List<RegistrationDto> SubRegistrations { get; set; } = new();
    }

}
