using Mawared.DTOs.Document;
using Mawared.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mawared.Controllers
{
    [Route("api/[controller]")]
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
        [RequestSizeLimit(104_857_600)] // 100 MB
        public async Task<IActionResult> UploadDocument([FromForm] DocumentCreateDto dto)
        {
            try
            {
                var document = await _documentService.UploadDocumentAsync(dto);
                if (document == null) return BadRequest("Invalid data or file");

                return Ok(document);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDocument(Guid id, [FromForm] DocumentUpdateDto dto)
        {
            try
        {
                var updated = await _documentService.UpdateDocumentAsync(id, dto);
                if (!updated) return NotFound();

            return NoContent();
        }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDocument(Guid id)
        {
            var deleted = await _documentService.DeleteDocumentAsync(id);
            if (!deleted) return NotFound();

            return NoContent();
        }
    }

}
