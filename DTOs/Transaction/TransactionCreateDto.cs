using Mawared.Entities;

namespace Mawared.DTOs.Transaction
{
    public class TransactionCreateDto
    {
        public Guid AppUserId { get; set; }
        public TransactionType TransactionType { get; set; }
        public decimal Amount { get; set; }
        public DateOnly EffectiveDate { get; set; }
        public DateOnly? PaymentDate { get; set; }
        public IFormFile? File { get; set; }
        public string? Description { get; set; }
    }

}
