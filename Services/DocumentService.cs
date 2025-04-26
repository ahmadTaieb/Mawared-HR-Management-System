using AutoMapper;
using Mawared.DTOs.Document;
using Mawared.Entities;
using Mawared.Interfaces;
using System.ComponentModel.Design;

namespace Mawared.Services
{
    public class DocumentService : IDocumentService
    {
        private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;
    
    public DocumentService(IMapper mapper, IUnitOfWork unitOfWork)
        {

            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<DocumentDto>> GetAllDocumentsAsync()
        {
        var documents = await _unitOfWork.DocumentRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<DocumentDto>>(documents);
        }

    public async Task<DocumentDto?> GetDocumentByIdAsync(Guid id)
        {
        var document = await _unitOfWork.DocumentRepository.GetByIdAsync(id);
        return document == null ? null : _mapper.Map<DocumentDto>(document);
        }

        public async Task<IEnumerable<DocumentDto>> GetDocumentsByCompanyAsync(Guid companyId)
        {
        var company = _unitOfWork.CompanyRepository.GetCompanyByIdAsync(companyId);
        if (company == null)
        {
            throw new KeyNotFoundException($"company with id {companyId} not found");
        }
        var documents = await _unitOfWork.DocumentRepository.GetByCompanyAsync(companyId);
            return _mapper.Map<IEnumerable<DocumentDto>>(documents);
        }

    public async Task<DocumentDto?> UploadDocumentAsync(DocumentCreateDto dto)
        {
        if (dto.File == null || dto.File.Length == 0)
            return null;

        var company = _unitOfWork.CompanyRepository.GetCompanyByIdAsync(dto.CompanyId);
        if (company == null)
        {
            throw new KeyNotFoundException($"company with id {dto.CompanyId} not found");
        }

        var validExtensions = new[] { ".pdf", ".docx", ".jpg", ".png" };
        var ext = Path.GetExtension(dto.File.FileName).ToLower();

        if (!validExtensions.Contains(ext))
            return null;

        var fileName = $"{Guid.NewGuid()}{ext}";
        var folderPath = Path.Combine("wwwroot", "uploads", "documents");
        var filePath = Path.Combine(folderPath, fileName);

        Directory.CreateDirectory(folderPath);
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await dto.File.CopyToAsync(stream);
        }

        var document = new Document
        {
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
            return false;

        var company = _unitOfWork.CompanyRepository.GetCompanyByIdAsync(dto.CompanyId);
        if (company == null)
        {
            throw new KeyNotFoundException($"company with id {dto.CompanyId} not found");
        }


        if (!string.IsNullOrEmpty(dto.Name))
            document.Name = dto.Name;
        if (!string.IsNullOrEmpty(dto.Description))
            document.Description = dto.Description;
        if (dto.ExpiryDate.HasValue)
            document.ExpiryDate = dto.ExpiryDate.Value;
        if (dto.IncludeInEmployeeProfile.HasValue)
            document.IncludeInEmployeeProfile = dto.IncludeInEmployeeProfile.Value;

        if (dto.File != null && dto.File.Length > 0)
        {
            DeleteOldFile(document.Url);
            var fileName = await UploadNewFile(dto.File);
            document.Url = $"/uploads/documents/{fileName}";
        }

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
            return false;

        DeleteOldFile(document.Url);

        _unitOfWork.DocumentRepository.Delete(document);
        await _unitOfWork.Complete();
        return true;
        }

    private async Task<string> UploadNewFile(IFormFile file)
    {
        var fileExtension = Path.GetExtension(file.FileName).ToLower();
        var fileName = $"{Guid.NewGuid()}{fileExtension}";
        var folderPath = Path.Combine("wwwroot", "uploads", "documents");
        var filePath = Path.Combine(folderPath, fileName);

        Directory.CreateDirectory(folderPath);
        await using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        return fileName;
    }

    private void DeleteOldFile(string relativeUrl)
    {
        if (string.IsNullOrEmpty(relativeUrl)) return;

        var filePath = Path.Combine("wwwroot", relativeUrl.TrimStart('/'));
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }
    }
}
