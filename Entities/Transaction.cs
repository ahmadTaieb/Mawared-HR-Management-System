using System.ComponentModel.DataAnnotations;

namespace Mawared.Entities
{
    public enum TransactionType
    {
        InPayroll,
        OutPayroll
    }

    public class Transaction
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        [Required]
        public TransactionType TransactionType { get; set; }
        [Required]
        public decimal Amount { get; set; }

        public bool IsInPayroll => TransactionType == TransactionType.InPayroll;

        public bool IsOutPayroll => TransactionType == TransactionType.OutPayroll;
        [Required]
        public DateOnly EffectiveDate { get; set; }

        public DateOnly? PaymentDate { get; set; } // Optional, only for OutPayroll

        public string? FileUrl { get; set; } // optional upload

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Guid AppUserId { get; set; }
        public AppUser? AppUser { get; set; }
    }
}
