namespace Mawared.Entities
{
    public class ScheduledChange
    {
        public Guid Id { get; set; }
        public Guid AppUserId {  get; set; }
        public AppUser AppUser { get; set; }
        public DateOnly EditDate { get ; set; }
        public DateOnly EffectiveDate { get ; set; }
        public string ChangedBy {  get ; set; }
        public string Reason { get ; set; }
        public string? AttachmentUrl {  get ; set; }
        public string EditItem { get ; set; }
        public string Old { get ; set; }
        public string New { get ; set; }

        
    }
}
