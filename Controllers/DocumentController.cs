using Mawared.DTOs;
using Mawared.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mawared.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class DocumentsController : BaseApiController
    {
        private readonly IDocumentService _documentService;

        public DocumentsController(IDocumentService documentService)
        {
            _documentService = documentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDocuments()
        {
            var documents = await _documentService.GetAllDocumentsAsync();
            return Ok(documents);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDocumentById(Guid id)
        {
            var document = await _documentService.GetDocumentByIdAsync(id);
            if (document == null) return NotFound();
            return Ok(document);
        }

        [HttpGet("company/{companyId}")]
        public async Task<IActionResult> GetDocumentsByCompany(Guid companyId)
        {
            var documents = await _documentService.GetDocumentsByCompanyAsync(companyId);
            return Ok(documents);
        }

        [HttpPost]
        public async Task<IActionResult> AddDocument(DocumentDto documentDto)
        {
            var document = await _documentService.AddDocumentAsync(documentDto);
            return CreatedAtAction(nameof(GetDocumentById), new { id = document.Id }, document);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDocument(Guid id, DocumentDto documentDto)
        {
            var success = await _documentService.UpdateDocumentAsync(id, documentDto);
            if (!success) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDocument(Guid id)
        {
            var success = await _documentService.DeleteDocumentAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }

}
