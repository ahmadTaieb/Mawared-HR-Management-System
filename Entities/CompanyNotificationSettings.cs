namespace Mawared.Entities
{
    public class CompanyNotificationSettings
    {
        public Guid Id { get; set; }
        public Guid CompanyId { get; set; }
        public Company Company { get; set; }

        public bool EnableBirthdayNotifications { get; set; } = true; 
        public bool EnableContractNotifications { get; set; } = true; 
        public bool EnableDocumentNotifications { get; set; } = true; 
        public bool EnableLeaveNotifications { get; set; } = true; 
        public bool EnableEvaluationNotifications { get; set; } = true; 
    }
}
