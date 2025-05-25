using AutoMapper;
using Mawared.DTOs.DocumentUser;
using Mawared.Entities;
using Mawared.Helpers.Interfaces;
using Mawared.Interfaces;

namespace Mawared.Services
{
    public class DocumentUserService : IDocumentUserService
    {
        private readonly IDocumentUserRepository _repo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileStorageService _fileService;
        private readonly IMapper _mapper;

        public DocumentUserService(IDocumentUserRepository repo, IUnitOfWork unitOfWork, IFileStorageService fileService, IMapper mapper)
        {
            _repo = repo;
            _unitOfWork = unitOfWork;
            _fileService = fileService;
            _mapper = mapper;
        }

        public async Task<Guid> CreateAsync(DocumentUserCreateDto dto)
        {
            var url = await _fileService.SaveFileAsync(dto.File, "uploads/UserDocs");
            var doc = _mapper.Map<DocumentUser>(dto);
            doc.Url = url;
            await _repo.AddAsync(doc);
            await _unitOfWork.Complete();
            return doc.Id;
        }

        public async Task UpdateAsync(Guid id, DocumentUserUpdateDto dto)
        {
            var doc = await _repo.GetByIdAsync(id);
            if (doc == null) throw new KeyNotFoundException("Document not found");

            if (dto.File != null)
            {
                doc.Url = await _fileService.UpdateFileAsync(dto.File, doc.Url, "uploads/UserDocs");
            }

            if (dto.Description != null)
            {
                doc.Description = dto.Description;
            }

            await _unitOfWork.Complete();
        }

        public async Task<IEnumerable<DocumentUserDto>> GetByUserIdAsync(Guid userId)
        {
            var docs = await _repo.GetByUserIdAsync(userId);
            return _mapper.Map<IEnumerable<DocumentUserDto>>(docs);
        }

        public async Task<DocumentUserDto> GetByIdAsync(Guid id)
        {
            var doc = await _repo.GetByIdAsync(id);
            if (doc == null) throw new KeyNotFoundException("Document not found");
            return _mapper.Map<DocumentUserDto>(doc);
        }

        public async Task DeleteAsync(Guid id)
        {
            var doc = await _repo.GetByIdAsync(id);
            if (doc == null) throw new KeyNotFoundException("Document not found");

            await _fileService.DeleteFileAsync(doc.Url);
            _repo.Remove(doc);
            await _unitOfWork.Complete();
        }
    }

}
