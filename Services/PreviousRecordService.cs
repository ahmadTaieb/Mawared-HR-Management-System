using Mawared.Entities;
using Mawared.Interfaces;

namespace Mawared.Services
{
    public class PreviousRecordService : IPreviousRecordService
    {
        private readonly IUnitOfWork _unitOfWork;
        public PreviousRecordService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task AddAsync(PreviousRecord previousRecord)
        {
            var user = await _unitOfWork.UserRepository.GetByIdAsync(previousRecord.AppUserId);
            if (user == null)
            {
                throw new KeyNotFoundException("employee not found");
            }
            await _unitOfWork.PreviousRecordRepository.AddAsync(previousRecord);
        }

        public async Task<IEnumerable<PreviousRecord>> GetAllByUserIdAsync(Guid id)
        {
            var user = await _unitOfWork.UserRepository.GetByIdAsync(id);
            if (user == null)
            {
                throw new KeyNotFoundException("employee not found");
            }
            return await _unitOfWork.PreviousRecordRepository.GetAllByUserId(user.Id);
        }
    }
}
