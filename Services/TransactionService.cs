using AutoMapper;
using Mawared.DTOs.Transaction;
using Mawared.Entities;
using Mawared.Helpers;
using Mawared.Interfaces;

namespace Mawared.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _environment;
        private readonly IMapper _mapper;

        public TransactionService(IUnitOfWork unitOfWork, IWebHostEnvironment environment , IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _environment = environment;
            _mapper = mapper;
        }

        public async Task<TransactionDto> CreateAsync(TransactionCreateDto dto)
        {
            try
            {
                var user = await _unitOfWork.UserRepository.GetByIdAsync(dto.AppUserId);
                if (user == null)
                {
                    throw new KeyNotFoundException("User Not Found");
                }

                var fileUrl = dto.File is not null ? await SaveFileAsync(dto.File) : null;

                var transaction = new Transaction
                {
                    Id = Guid.NewGuid(),
                    TransactionType = dto.TransactionType,
                    Amount = dto.Amount,
                    EffectiveDate = dto.EffectiveDate,
                    PaymentDate = dto.PaymentDate,
                    FileUrl = fileUrl,
                    Description = dto.Description,
                    CreatedAt = DateTime.UtcNow,
                    AppUserId = dto.AppUserId,
                };

                await _unitOfWork.TransactionRepository.AddAsync(transaction);
                await _unitOfWork.Complete();

                return _mapper.Map<TransactionDto>(transaction);
            }
            catch (Exception ex)
            {
                // اطبع الخطأ في اللوج أو ارمه من جديد مع الرسالة الداخلية
                throw new Exception("Error while creating transaction", ex);
            }
        }

        public async Task<bool> UpdateAsync( TransactionUpdateDto dto)
        {
            var transaction = await _unitOfWork.TransactionRepository.GetByIdAsync(dto.Id);
            if (transaction == null)
                throw new KeyNotFoundException("Transaction not found");

            if (dto.TransactionType.HasValue)
                transaction.TransactionType = dto.TransactionType.Value;

            if (dto.Amount.HasValue)
                transaction.Amount = dto.Amount.Value;

            if (dto.EffectiveDate.HasValue)
                transaction.EffectiveDate = dto.EffectiveDate.Value;

            if (dto.PaymentDate.HasValue)
                transaction.PaymentDate = dto.PaymentDate;

            if (!string.IsNullOrEmpty(dto.Description))
                transaction.Description = dto.Description;

            if (dto.File is not null)
            {
                var fileUrl = await SaveFileAsync(dto.File);
                transaction.FileUrl = fileUrl;
            }
            await _unitOfWork.TransactionRepository.UpdateAsync(transaction);
            await _unitOfWork.Complete();
            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var transaction = await _unitOfWork.TransactionRepository.GetByIdAsync(id);
            if (transaction == null)
                throw new KeyNotFoundException("Transaction not found");

            await _unitOfWork.TransactionRepository.RemoveAsync(transaction);
            await _unitOfWork.Complete();
            return true;
        }

        public async Task<TransactionDto?> GetByIdAsync(Guid id)
        {
            var transaction = await _unitOfWork.TransactionRepository.GetByIdAsync(id);
            return transaction is not null ? _mapper.Map<TransactionDto>(transaction) : null;
        }

        public async Task<IEnumerable<TransactionDto>> GetAllByUserAsync(Guid userId)
        {
            var user = await _unitOfWork.UserRepository.GetByIdAsync(userId);
            if (user == null)
            {
                throw new KeyNotFoundException("User Not Found");
            }
            var transactions = await _unitOfWork.TransactionRepository.GetAllByUserAsync(userId);
            return _mapper.Map<IEnumerable< TransactionDto>>(transactions);
        }

        

        private async Task<string> SaveFileAsync(IFormFile file)
        {
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/uploads/{uniqueFileName}";
        }
    }



}
