using AutoMapper;
using Mawared.Data;
using Mawared.DTOs.Document;
using Mawared.Entities;
using Mawared.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Mawared.Services
{
    public class DocumentService : IDocumentService
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public DocumentService(IDocumentRepository documentRepository, IMapper mapper, IUnitOfWork unitOfWork)
        {

            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<DocumentDto>> GetAllDocumentsAsync()
        {
            var documents = await _unitOfWork.DocumentRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<DocumentDto>>(documents);
        }

        public async Task<DocumentDto> GetDocumentByIdAsync(Guid id)
        {
            var document = await _unitOfWork.DocumentRepository.GetByIdAsync(id);
            return _mapper.Map<DocumentDto>(document);
        }

        public async Task<IEnumerable<DocumentDto>> GetDocumentsByCompanyAsync(Guid companyId)
        {
            var documents = await _unitOfWork.DocumentRepository.GetByCompanyAsync(companyId);
            return _mapper.Map<IEnumerable<DocumentDto>>(documents);
        }

        public async Task<DocumentDto> UploadDocumentAsync(DocumentDto dto)
        {
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(dto.File.FileName)}";
            var folderPath = Path.Combine("wwwroot", "uploads", "documents");
            var filePath = Path.Combine(folderPath, fileName);

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await dto.File.CopyToAsync(stream);
            }

            var document = new Document
            {
                Id = Guid.NewGuid(),
                CompanyId = dto.CompanyId,
                Name = dto.Name,
                Description = dto.Description ?? string.Empty,
                ExpiryDate = dto.ExpiryDate,
                IncludeInEmployeeProfile = dto.IncludeInEmployeeProfile ?? false,
                Url = $"/uploads/documents/{fileName}"
            };

            await _unitOfWork.DocumentRepository.AddAsync(document);
            await _unitOfWork.Complete();

            return _mapper.Map<DocumentDto>(document);
        }


        public async Task<bool> UpdateDocumentAsync(Guid id, DocumentUpdateDto dto)
        {
            var document = await _unitOfWork.DocumentRepository.GetByIdAsync(id);
            if (document == null) 
                throw new BadHttpRequestException("document not found");

            if (dto.File != null && dto.File.Length > 0)
            {
                DeleteOldFile(document.Url);

                var fileName = await UploadNewFile(dto.File);
                document.Url = $"/uploads/documents/{fileName}";
            }
            _mapper.Map(dto, document);

            document.Id = id; 

            _unitOfWork.DocumentRepository.Update(document);
            return await _unitOfWork.Complete();
        }

        private async Task<string> UploadNewFile(IFormFile file)
        {
            var validExtensions = new[] { ".pdf", ".docx", ".jpg", ".png" };
            var fileExtension = Path.GetExtension(file.FileName).ToLower();

            if (!validExtensions.Contains(fileExtension))
                throw new ArgumentException("Invalid file type");

            var folderPath = Path.Combine("wwwroot", "uploads", "documents");
            Directory.CreateDirectory(folderPath);

            var fileName = $"{Guid.NewGuid()}{fileExtension}";
            var filePath = Path.Combine(folderPath, fileName);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return fileName;
        }

        private void DeleteOldFile(string relativeUrl)
        {
            if (string.IsNullOrEmpty(relativeUrl)) return;

            try
            {
                var oldFilePath = Path.Combine("wwwroot", relativeUrl.TrimStart('/'));
                if (File.Exists(oldFilePath))
                {
                    File.Delete(oldFilePath);
                }
            }
            catch (Exception ex)
            {
 
            }
        }

        public async Task<bool> DeleteDocumentAsync(Guid id)
        {
            var document = await _unitOfWork.DocumentRepository.GetByIdAsync(id);
            if (document == null) 
                throw new BadHttpRequestException("document not found");

            var fullPath = Path.Combine("wwwroot", document.Url.TrimStart('/'));
            if (File.Exists(fullPath)) File.Delete(fullPath);

            _unitOfWork.DocumentRepository.Delete(document);
            await _unitOfWork.Complete();
            return true;
        }
    }


}
