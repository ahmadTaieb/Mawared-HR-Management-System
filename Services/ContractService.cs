using AutoMapper;
using Mawared.DTOs.Employee.Contracts;
using Mawared.Entities;
using Mawared.Interfaces;

namespace Mawared.Services
{
    public class ContractService : IContractService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public ContractService(IUnitOfWork unitOfWork,IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Guid> CreateContractAsync(ContractCreateDto dto)
        {
            var user = await _unitOfWork.UserRepository.GetByIdAsync(dto.AppUserId);
            if (user == null) 
            {
                throw new KeyNotFoundException("employee with this id not found");
            }
            var contract = _mapper.Map<Contract>(dto) ;            
               
            await _unitOfWork.ContractRepository.AddAsync(contract);
            await _unitOfWork.Complete();
            return contract.Id;
        }

        public async Task<ContractResponseDto?> GetContractByIdAsync(Guid id)
        {
            var contract = await _unitOfWork.ContractRepository.GetByIdAsync(id);
            return _mapper.Map<ContractResponseDto>(contract);
        }

        public async Task<IEnumerable<ContractResponseDto>> GetAllContractsAsync(Guid userId)
        {
            var contracts = await _unitOfWork.ContractRepository.GetAllAsync(userId);
            return _mapper.Map<IEnumerable<ContractResponseDto>>(contracts);
        }

        public async Task<bool> DeleteContractAsync(Guid id)
        {
            var contract = await _unitOfWork.ContractRepository.GetByIdAsync(id);
            if (contract == null)
                return false;

            await _unitOfWork.ContractRepository.Remove(contract);
            await _unitOfWork.Complete();
            return true;
        }

        public async Task<bool> UpdateContractAsync(Guid id, ContractUpdateDto dto, string changedBy)
        {
            var contract = await _unitOfWork.ContractRepository.GetByIdAsync(id);
            if (contract == null)
                return false;

            var user = await _unitOfWork.UserRepository.GetByIdAsync(contract.AppUserId);
            if (user == null)
            {
                throw new KeyNotFoundException("con not found employee with that id");
            }

            var auditLogs = new List<AuditLog>();

            void TrackChange<T>(string property, T? oldVal, T? newVal)
            {
                if (newVal != null && !EqualityComparer<T>.Default.Equals(oldVal!, newVal))
                {
                    auditLogs.Add(new AuditLog
                    {
                        EntityName = nameof(Contract),
                        EntityId = contract.Id,
                        PropertyName = property,
                        OldValue = oldVal?.ToString(),
                        NewValue = newVal?.ToString(),
                        ChangedBy = changedBy
                    });
                }
            }

            if (dto.ContractType.HasValue)
            {
                TrackChange(nameof(contract.ContractType), contract.ContractType, dto.ContractType.Value);
                contract.ContractType = dto.ContractType.Value;
            }

            if (dto.StartDate.HasValue)
            {
                TrackChange(nameof(contract.StartDate), contract.StartDate, dto.StartDate.Value);
                contract.StartDate = dto.StartDate.Value;
            }

            if (dto.Period.HasValue)
            {
                TrackChange(nameof(contract.Period), contract.Period, dto.Period.Value);
                contract.Period = dto.Period.Value;
            }

            if (dto.ContractReminder.HasValue)
            {
                TrackChange(nameof(contract.ContractReminder), contract.ContractReminder, dto.ContractReminder.Value);
                contract.ContractReminder = dto.ContractReminder.Value;
            }

            if (dto.AutoReNew.HasValue)
            {
                TrackChange(nameof(contract.AutoReNew), contract.AutoReNew, dto.AutoReNew.Value);
                contract.AutoReNew = dto.AutoReNew.Value;
            }

            if (dto.TurnContractToIndefinite.HasValue)
            {
                TrackChange(nameof(contract.TurnContractToIndefinite), contract.TurnContractToIndefinite, dto.TurnContractToIndefinite.Value);
                contract.TurnContractToIndefinite = dto.TurnContractToIndefinite.Value;
            }

            if (dto.ContractUrl != null)
            {
                TrackChange(nameof(contract.ContractUrl), contract.ContractUrl, dto.ContractUrl);
                contract.ContractUrl = dto.ContractUrl;
            }

            if (dto.AppUserId.HasValue)
            {
                TrackChange(nameof(contract.AppUserId), contract.AppUserId, dto.AppUserId.Value);
                contract.AppUserId = dto.AppUserId.Value;
            }

            if (auditLogs.Any())
            {
                await _unitOfWork.AuditLogRepository.AddRangeAsync(auditLogs);
            }

            await _unitOfWork.Complete();
            return true;
        }

        public async Task<IEnumerable<AuditLog>> GetContractAuditLogAsync(Guid contractId)
        {
            var contract = await _unitOfWork.ContractRepository.GetByIdAsync(contractId);
            if (contract == null)
                throw new KeyNotFoundException("can not find this contract");

            return await _unitOfWork.AuditLogRepository.GetByEntityIdAsync("Contract", contractId);
        }
        public async Task<IEnumerable<AuditLog>> GetContractAuditLogsByUserIdAsync(Guid appUserId)
        {
            var user = await _unitOfWork.UserRepository.GetByIdAsync(appUserId);
            if (user == null)
                throw new KeyNotFoundException("can not find this employee");

            return await _unitOfWork.AuditLogRepository.GetContractAuditLogsByUserIdAsync(appUserId);
        }

    }

}
