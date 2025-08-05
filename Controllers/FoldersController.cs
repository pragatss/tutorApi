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
    public class FoldersController : ControllerBase
    {
        private readonly IFolderService _folderService;

        public FoldersController(IFolderService folderService)
        {
            _folderService = folderService;
        }

        private string GetUserId() => User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? throw new UnauthorizedAccessException("User ID not found");

        [HttpGet]
        public async Task<ActionResult<IEnumerable<FolderDto>>> GetFolders()
        {
            try
            {
                var userId = GetUserId();
                var folders = await _folderService.GetUserFoldersAsync(userId);
                return Ok(folders);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving folders", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<FolderDto>> GetFolder(string id)
        {
            try
            {
                var userId = GetUserId();
                var folder = await _folderService.GetFolderByIdAsync(id, userId);

                if (folder == null)
                    return NotFound(new { message = "Folder not found" });

                return Ok(folder);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving the folder", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<FolderDto>> CreateFolder([FromBody] CreateFolderDto createDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var userId = GetUserId();
                var folder = await _folderService.CreateFolderAsync(createDto, userId);
                return CreatedAtAction(nameof(GetFolder), new { id = folder.Id }, folder);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while creating the folder", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<FolderDto>> UpdateFolder(string id, [FromBody] CreateFolderDto updateDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var userId = GetUserId();
                var folder = await _folderService.UpdateFolderAsync(id, updateDto, userId);

                if (folder == null)
                    return NotFound(new { message = "Folder not found" });

                return Ok(folder);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while updating the folder", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFolder(string id)
        {
            try
            {
                var userId = GetUserId();
                var result = await _folderService.DeleteFolderAsync(id, userId);

                if (!result)
                    return NotFound(new { message = "Folder not found" });

                return Ok(new { message = "Folder deleted successfully" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while deleting the folder", error = ex.Message });
            }
        }

        [HttpGet("tree")]
        public async Task<ActionResult<FolderTreeDto>> GetFolderTree()
        {
            try
            {
                var userId = GetUserId();
                var folderTree = await _folderService.GetFolderTreeAsync(userId);
                return Ok(folderTree);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving the folder tree", error = ex.Message });
            }
        }
    }
}
