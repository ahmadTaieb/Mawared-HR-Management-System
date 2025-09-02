namespace Mawared.DTOs.Attenance
{

    public class BreakDto
    {
        public DateTime BreakTime { get; set; } = DateTime.UtcNow;
        public string? Reason { get; set; }
        public string? Location { get; set; }
        public DateTime? BreakOutTime { get; set; }   // أضفها لو حابب
    }

}
