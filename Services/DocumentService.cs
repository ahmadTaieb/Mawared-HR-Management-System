using AutoMapper;
using Mawared.Data;
using Mawared.DTOs;
using Mawared.Entities;
using Mawared.Interfaces;

namespace Mawared.Services
{
    public class DocumentService : IDocumentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
    

        public DocumentService( IMapper mapper,IUnitOfWork unitOfWork)
        {
            
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            
        }

        public async Task<IEnumerable<DocumentDto>> GetAllDocumentsAsync()
        {
            var documents = await _unitOfWork.DocumentRepository.GetAllDocumentsAsync();
            return _mapper.Map<IEnumerable<DocumentDto>>(documents);
        }

        public async Task<DocumentDto> GetDocumentByIdAsync(Guid id)
        {
            var document = await _unitOfWork.DocumentRepository.GetDocumentByIdAsync(id);
            return _mapper.Map<DocumentDto>(document);
        }

        public async Task<IEnumerable<DocumentDto>> GetDocumentsByCompanyAsync(Guid companyId)
        {
            var documents = await _unitOfWork.DocumentRepository.GetDocumentsByCompanyAsync(companyId);
            return _mapper.Map<IEnumerable<DocumentDto>>(documents);
        }

        public async Task<DocumentDto> AddDocumentAsync(DocumentDto documentDto)
        {
            var document = _mapper.Map<Document>(documentDto);
            await _unitOfWork.DocumentRepository.AddDocumentAsync(document);
            await _unitOfWork.Complete();
            return _mapper.Map<DocumentDto>(document);
        }

        public async Task<bool> UpdateDocumentAsync(Guid id, DocumentDto documentDto)
        {
            var existingDocument = await _unitOfWork.DocumentRepository.GetDocumentByIdAsync(id);
            if (existingDocument == null) return false;

            _mapper.Map(documentDto, existingDocument);
            _unitOfWork.DocumentRepository.UpdateDocument(existingDocument);
            return await _unitOfWork.Complete();
        }

        public async Task<bool> DeleteDocumentAsync(Guid id)
        {
            var document = await _unitOfWork.DocumentRepository.GetDocumentByIdAsync(id);
            if (document == null) return false;

            _unitOfWork.DocumentRepository.DeleteDocument(document);
            return await _unitOfWork.Complete();
        }
    }

}
