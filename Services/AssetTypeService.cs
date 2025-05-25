using AutoMapper;
using Mawared.DTOs.AssetType;
using Mawared.Entities;
using Mawared.Interfaces;

namespace Mawared.Services
{
    public class AssetTypeService : IAssetTypeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public AssetTypeService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<AssetTypeDto>> GetByCompanyIdAsync(Guid companyId)
        {
            var entities = await _unitOfWork.AssetTypeRepository.GetByCompanyIdAsync(companyId);
            return _mapper.Map<List<AssetTypeDto>>(entities);
        }

        public async Task<AssetTypeDto> GetByIdAsync(Guid id)
        {
            var entity = await _unitOfWork.AssetTypeRepository.GetByIdAsync(id);
            if (entity == null) throw new KeyNotFoundException("Asset type not found");
            return _mapper.Map<AssetTypeDto>(entity);
        }

        public async Task<Guid> CreateAsync(AssetTypeCreateDto dto)
        {
            var entity = _mapper.Map<AssetType>(dto);
            entity.Id = Guid.NewGuid();
            await _unitOfWork.AssetTypeRepository.AddAsync(entity);
            await _unitOfWork.Complete();
            return entity.Id;
        }

        public async Task UpdateAsync(Guid id, AssetTypeUpdateDto dto)
        {
            var entity = await _unitOfWork.AssetTypeRepository.GetByIdAsync(id);
            if (entity == null) throw new KeyNotFoundException("Asset type not found");

            if (dto.NameEn != null) entity.NameEn = dto.NameEn;
            if (dto.NameAr != null) entity.NameAr = dto.NameAr;
            if (dto.AllowEmployeesToRequest.HasValue) entity.AllowEmployeesToRequest = dto.AllowEmployeesToRequest.Value;

            await _unitOfWork.Complete();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _unitOfWork.AssetTypeRepository.GetByIdAsync(id);
            if (entity == null) throw new KeyNotFoundException("Asset type not found");
            _unitOfWork.AssetTypeRepository.Delete(entity);
            await _unitOfWork.Complete();
        }
    }
}
