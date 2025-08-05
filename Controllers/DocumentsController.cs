using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TutorAPI.Models.DTOs;
using TutorAPI.Services.Interfaces;

namespace TutorAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DocumentsController : ControllerBase
    {
        private readonly IDocumentService _documentService;

        public DocumentsController(IDocumentService documentService)
        {
            _documentService = documentService;
        }

        private string GetUserId() => User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? throw new UnauthorizedAccessException("User ID not found");

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DocumentDto>>> GetDocuments()
        {
            try
            {
                var userId = GetUserId();
                var documents = await _documentService.GetUserDocumentsAsync(userId);
                return Ok(documents);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving documents", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DocumentDto>> GetDocument(string id)
        {
            try
            {
                var userId = GetUserId();
                var document = await _documentService.GetDocumentByIdAsync(id, userId);

                if (document == null)
                    return NotFound(new { message = "Document not found" });

                return Ok(document);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving the document", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<DocumentDto>> CreateDocument([FromBody] CreateDocumentDto createDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var userId = GetUserId();
                var document = await _documentService.CreateDocumentAsync(createDto, userId);
                return CreatedAtAction(nameof(GetDocument), new { id = document.Id }, document);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while creating the document", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<DocumentDto>> UpdateDocument(string id, [FromBody] UpdateDocumentDto updateDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var userId = GetUserId();
                var document = await _documentService.UpdateDocumentAsync(id, updateDto, userId);

                if (document == null)
                    return NotFound(new { message = "Document not found" });

                return Ok(document);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while updating the document", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDocument(string id)
        {
            try
            {
                var userId = GetUserId();
                var result = await _documentService.DeleteDocumentAsync(id, userId);

                if (!result)
                    return NotFound(new { message = "Document not found" });

                return Ok(new { message = "Document deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while deleting the document", error = ex.Message });
            }
        }

        [HttpGet("folder/{folderId}")]
        public async Task<ActionResult<IEnumerable<DocumentDto>>> GetDocumentsByFolder(string folderId)
        {
            try
            {
                var userId = GetUserId();
                var documents = await _documentService.GetDocumentsByFolderAsync(folderId, userId);
                return Ok(documents);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving folder documents", error = ex.Message });
            }
        }

        [HttpPost("move")]
        public async Task<IActionResult> MoveDocuments([FromBody] MoveDocumentsRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var userId = GetUserId();
                var result = await _documentService.MoveDocumentsAsync(request.DocumentIds, request.TargetFolderId, userId);

                if (!result)
                    return BadRequest(new { message = "Failed to move documents" });

                return Ok(new { message = "Documents moved successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while moving documents", error = ex.Message });
            }
        }

        [HttpPost("upload")]
        public async Task<ActionResult<string>> UploadDocument(IFormFile file, [FromQuery] string? folderId = null)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest(new { message = "No file provided" });

                var userId = GetUserId();
                var documentId = await _documentService.UploadDocumentAsync(file, userId, folderId);
                return Ok(new { documentId, message = "File uploaded successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while uploading the file", error = ex.Message });
            }
        }

        [HttpGet("{id}/download")]
        public async Task<IActionResult> DownloadDocument(string id)
        {
            try
            {
                var userId = GetUserId();
                var document = await _documentService.GetDocumentByIdAsync(id, userId);
                if (document == null)
                    return NotFound(new { message = "Document not found" });

                var stream = await _documentService.DownloadDocumentAsync(id, userId);
                if (stream == null)
                    return NotFound(new { message = "File not found" });

                return File(stream, "application/octet-stream", document.Title);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while downloading the document", error = ex.Message });
            }
        }
    }

    public class MoveDocumentsRequest
    {
        public List<string> DocumentIds { get; set; } = new();
        public string? TargetFolderId { get; set; }
    }
}
