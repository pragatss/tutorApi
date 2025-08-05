using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TutorAPI.Models;
using TutorAPI.Models.DTOs;
using TutorAPI.Services.Interfaces;

namespace TutorAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ChatController : ControllerBase
    {
        private readonly IChatService _chatService;

        public ChatController(IChatService chatService)
        {
            _chatService = chatService;
        }

        private string GetUserId() => User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? throw new UnauthorizedAccessException("User ID not found");

        [HttpPost]
        public async Task<ActionResult<ChatResponseDto>> Chat([FromBody] ChatRequestDto request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                if (request.Messages == null || request.Messages.Count == 0)
                    return BadRequest(new { message = "At least one message is required" });

                var userId = GetUserId();
                var response = await _chatService.ChatAsync(request, userId);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while processing the chat", error = ex.Message });
            }
        }

        [HttpGet("conversations")]
        public async Task<ActionResult<IEnumerable<ChatConversation>>> GetConversations()
        {
            try
            {
                var userId = GetUserId();
                var conversations = await _chatService.GetUserConversationsAsync(userId);
                return Ok(conversations);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving conversations", error = ex.Message });
            }
        }

        [HttpGet("conversations/{conversationId}/messages")]
        public async Task<ActionResult<List<ChatMessage>>> GetConversationMessages(string conversationId)
        {
            try
            {
                var userId = GetUserId();
                var messages = await _chatService.GetConversationMessagesAsync(conversationId, userId);
                return Ok(messages);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving conversation messages", error = ex.Message });
            }
        }

        [HttpDelete("conversations/{conversationId}")]
        public async Task<IActionResult> DeleteConversation(string conversationId)
        {
            try
            {
                var userId = GetUserId();
                var result = await _chatService.DeleteConversationAsync(conversationId, userId);

                if (!result)
                    return NotFound(new { message = "Conversation not found" });

                return Ok(new { message = "Conversation deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while deleting the conversation", error = ex.Message });
            }
        }
    }
}
