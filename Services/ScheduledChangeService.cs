using Mawared.Entities;
using Mawared.Interfaces;

namespace Mawared.Services
{
    public class ScheduledChangeService : IScheduledChangeService
    {
        private readonly IUnitOfWork _unitOfWork;
        public ScheduledChangeService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task AddAsync(ScheduledChange scheduledChange)
        {
            var user = await _unitOfWork.UserRepository.GetByIdAsync(scheduledChange.AppUserId);
            if (user == null)
            {
                throw new KeyNotFoundException("employee not found");
            }
            await _unitOfWork.ScheduledChangeRepository.AddAsync(scheduledChange);
        }

        public async Task<IEnumerable<ScheduledChange>> GetAllByUserIdAsync(Guid id)
        {
            var user = await _unitOfWork.UserRepository.GetByIdAsync(id);
            if (user == null)
            {
                throw new KeyNotFoundException("employee not found");
            }
            return await _unitOfWork.ScheduledChangeRepository.GetAllByUserId(user.Id);
        }
    }
}
