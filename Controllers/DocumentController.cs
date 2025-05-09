using Mawared.DTOs.Document;
using Mawared.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mawared.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentsController : ControllerBase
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

        [HttpPost("upload")]
        [RequestSizeLimit(104_857_600)]
        public async Task<IActionResult> UploadDocument([FromForm] DocumentDto dto)
        {
            var document = await _documentService.UploadDocumentAsync(dto);
            if (document is not null) return Ok(document);
            return BadRequest();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDocument(Guid id,[FromForm] DocumentUpdateDto dto)
        {
            var success = await _documentService.UpdateDocumentAsync(id, dto);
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
