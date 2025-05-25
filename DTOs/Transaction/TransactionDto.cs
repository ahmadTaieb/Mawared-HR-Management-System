using Mawared.Entities;
using System.ComponentModel.DataAnnotations;

namespace Mawared.DTOs.Transaction
{
    public class TransactionDto
    {
        public Guid Id { get; set; } 
        public TransactionType TransactionType { get; set; }
        public decimal Amount { get; set; }
        public bool IsInPayroll { get; set; }
        public bool IsOutPayroll {  get; set; }
        public DateOnly EffectiveDate { get; set; }

        public DateOnly? PaymentDate { get; set; } 

        public string? FileUrl { get; set; } 

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
