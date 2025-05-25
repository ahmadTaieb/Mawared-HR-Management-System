using AutoMapper;
using Mawared.Data;
using Mawared.DTOs.Asset;
using Mawared.Entities;
using Mawared.Helpers.Interfaces;
using Mawared.Interfaces;
using Microsoft.Identity.Client;

namespace Mawared.Services
{
    public class AssetService : IAssetService
    {
        private readonly IUnitOfWork _unit;
        private readonly IMapper _mapper;
        private readonly IFileStorageService _fileService;
        public AssetService(IUnitOfWork unit, IMapper mapper, IFileStorageService fileService)
        {
            _unit = unit;
            _mapper = mapper;
            _fileService = fileService;
        }

        public async Task<Guid> CreateAsync(AssetCreateDto dto)
        {
            var assetType = await _unit.AssetTypeRepository.GetByIdAsync(dto.AssetTypeId);
            if (assetType == null)
            {
                throw new KeyNotFoundException("Asset Type Not Found");
            }
            var user = await _unit.UserRepository.GetByIdAsync(dto.AppUserId);
            if (user == null)
            {
                throw new KeyNotFoundException("User Not Found");
            }
            var asset = _mapper.Map<Asset>(dto);
            asset.Id = Guid.NewGuid();
            if (dto.File != null)
            {
                asset.Url = await _fileService.SaveFileAsync(dto.File, "uploads/assets");

            }
            await _unit.AssetRepository.AddAsync(asset);
            await _unit.Complete();
            return asset.Id;
        }

        public async Task UpdateAsync( AssetUpdateDto dto)
        {
            var entity = await _unit.AssetRepository.GetByIdAsync(dto.Id);
            if (entity == null) throw new KeyNotFoundException("Asset not found");

            if (dto.AssetTypeId.HasValue) entity.AssetTypeId = dto.AssetTypeId.Value;
            if (!string.IsNullOrWhiteSpace(dto.NameAr)) entity.NameAr = dto.NameAr;
            if (!string.IsNullOrWhiteSpace(dto.NameEn)) entity.NameEn = dto.NameEn;
            if (!string.IsNullOrWhiteSpace(dto.SerialNumber)) entity.SerialNumber = dto.SerialNumber;
            if (!string.IsNullOrWhiteSpace(dto.Brand)) entity.Brand = dto.Brand;
            if (dto.PurchaseCost.HasValue) entity.PurchaseCost = dto.PurchaseCost.Value;
            if (dto.PurchaseDate.HasValue) entity.PurchaseDate = dto.PurchaseDate.Value;
            if (dto.WarrantyEndDate.HasValue) entity.WarrantyEndDate = dto.WarrantyEndDate.Value;
            if (!string.IsNullOrWhiteSpace(dto.Description)) entity.Description = dto.Description;
            if (dto.File != null)
                entity.Url = await _fileService.UpdateFileAsync(dto.File, entity.Url, "uploads/assets");
            if (dto.Status.HasValue) entity.Status = dto.Status.Value;
            if (dto.AppUserId.HasValue) entity.AppUserId = dto.AppUserId.Value;

            await _unit.Complete();
        }

        public async Task DeleteAsync(Guid id)
        {
            var asset = await _unit.AssetRepository.GetByIdAsync(id) ?? throw new KeyNotFoundException("Asset not found");
            await _fileService.DeleteFileAsync(asset.Url);
            _unit.AssetRepository.Delete(asset);
            await _unit.Complete();
        }

        public async Task<AssetDto> GetByIdAsync(Guid id)
        {
            var asset = await _unit.AssetRepository.GetByIdAsync(id) ?? throw new KeyNotFoundException("Asset not found");
            var dto = _mapper.Map<AssetDto>(asset);
            dto.AssetTypeName = asset.AssetType?.NameEn;
            return dto;
        }

        public async Task<List<AssetDto>> GetAllAsync(AssetStatus? status)
        {
            var assets = await _unit.AssetRepository.GetAllAsync(status);
            return assets.Select(a =>
            {
                var dto = _mapper.Map<AssetDto>(a);
                dto.AssetTypeName = a.AssetType?.NameEn;
                return dto;
            }).ToList();
        }
        public async Task<List<AssetDto>> FilterByStatusAsync(AssetStatus status)
        {
            var list = await _unit.AssetRepository.FilterByStatusAsync(status);
            return _mapper.Map<List<AssetDto>>(list);
        }
        public async Task<IEnumerable<AssetDto>> GetAssetsByUserAsync(Guid userId, AssetStatus? status = null)
        {
            var user = await _unit.UserRepository.GetUserByIdAsync(userId);
            if (user == null)
                throw new KeyNotFoundException("User Not Found");
            var assets = await _unit.AssetRepository.GetAssetsByUserAsync(userId, status);
            return _mapper.Map<IEnumerable<AssetDto>>(assets);
        }
        public async Task<IEnumerable<AssetDto>> GetAssetsByCompanyIdAsync(Guid companyId, AssetStatus? status = null)
        {
            var company = await _unit.CompanyRepository.GetCompanyByIdAsync(companyId);
            if (company == null)
                throw new KeyNotFoundException("Company Not Found");
            var assets = await _unit.AssetRepository.GetAssetsByCompanyIdAsync(companyId, status);
            return _mapper.Map<IEnumerable<AssetDto>>(assets);
        }

        
    }
}
