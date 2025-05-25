using Mawared.DTOs.DocumentType;
using Mawared.Entities;
using Mawared.Interfaces;

namespace Mawared.Services
{
    public class DocumentTypeService : IDocumentTypeService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DocumentTypeService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<DocumentType>> GetAllAsync()
        {
            return await _unitOfWork.DocumentTypeRepository.GetAllAsync();
        }

        public async Task<Guid> CreateAsync(DocumentTypeCreateDto dto)
        {
            var entity = new DocumentType
            {
                NameAr = dto.NameAr,
                NameEn = dto.NameEn,
                MustHaveExpiryDate = dto.MustHaveExpiryDate,
            };

            await _unitOfWork.DocumentTypeRepository.AddAsync(entity);
            var saved = await _unitOfWork.Complete();

            if (!saved)
                throw new Exception("error while saving data");

            return entity.Id;
        }
    }

}
