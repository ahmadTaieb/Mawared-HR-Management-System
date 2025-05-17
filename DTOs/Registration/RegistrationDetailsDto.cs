namespace Mawared.DTOs.Registration
{
    public class RegistrationDetailsDto : RegistrationUpdateDto
    {
        //public List<RegistrationCreateDto> SubRegistrations { get; set; } = [];
        public RegistrationDetailsDto? ParentRegistration { get; set; }
        public DateTime CreatedAt { get; set; } 
        public DateTime? UpdatedAt { get; set; }
    }

}
