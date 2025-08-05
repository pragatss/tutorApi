using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TutorAPI.Data;
using TutorAPI.Models;
using TutorAPI.Models.DTOs;
using TutorAPI.Services.Interfaces;

namespace TutorAPI.Services
{
    public class ChatService : IChatService
    {
        private readonly ApplicationDbContext _context;
        private readonly IOpenAIService _openAIService;
        private readonly IS3Service _s3Service;
        private readonly IMapper _mapper;

        public ChatService(ApplicationDbContext context, IOpenAIService openAIService, IS3Service s3Service, IMapper mapper)
        {
            _context = context;
            _openAIService = openAIService;
            _s3Service = s3Service;
            _mapper = mapper;
        }

        public async Task<ChatResponseDto> ChatAsync(ChatRequestDto request, string userId)
        {
            var conversation = await GetOrCreateConversationAsync(request.ConversationId, userId);

            // Save user message
            var userMessage = new ChatMessage
            {
                Id = Guid.NewGuid().ToString(),
                Content = request.Messages.Last().Content,
                Role = "user",
                ConversationId = conversation.Id,
                Timestamp = DateTime.UtcNow
            };

            _context.ChatMessages.Add(userMessage);
            await _context.SaveChangesAsync();

            // Get AI response
            var aiResponse = await _openAIService.GenerateChatResponseAsync(request.Messages);

            // Save AI message
            var aiMessage = new ChatMessage
            {
                Id = Guid.NewGuid().ToString(),
                Content = aiResponse,
                Role = "assistant",
                ConversationId = conversation.Id,
                Timestamp = DateTime.UtcNow
            };

            _context.ChatMessages.Add(aiMessage);
            conversation.DateModified = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            // Store conversation in S3 if it doesn't have an S3 key yet
            if (string.IsNullOrEmpty(conversation.S3Key))
            {
                await SaveConversationToS3Async(conversation.Id);
            }

            return new ChatResponseDto
            {
                Content = aiResponse,
                Role = "assistant",
                ConversationId = conversation.Id
            };
        }

        public async Task<IEnumerable<ChatConversation>> GetUserConversationsAsync(string userId)
        {
            return await _context.ChatConversations
                .Where(c => c.UserId == userId)
                .OrderByDescending(c => c.DateModified)
                .ToListAsync();
        }

        public async Task<List<ChatMessage>> GetConversationMessagesAsync(string conversationId, string userId)
        {
            var conversation = await _context.ChatConversations
                .FirstOrDefaultAsync(c => c.Id == conversationId && c.UserId == userId);

            if (conversation == null)
                return new List<ChatMessage>();

            return await _context.ChatMessages
                .Where(m => m.ConversationId == conversationId)
                .OrderBy(m => m.Timestamp)
                .ToListAsync();
        }

        public async Task<bool> DeleteConversationAsync(string conversationId, string userId)
        {
            var conversation = await _context.ChatConversations
                .FirstOrDefaultAsync(c => c.Id == conversationId && c.UserId == userId);

            if (conversation == null)
                return false;

            // Delete messages
            var messages = await _context.ChatMessages
                .Where(m => m.ConversationId == conversationId)
                .ToListAsync();

            _context.ChatMessages.RemoveRange(messages);

            // Delete from S3 if exists
            if (!string.IsNullOrEmpty(conversation.S3Key))
            {
                await _s3Service.DeleteFileAsync(conversation.S3Key);
            }

            _context.ChatConversations.Remove(conversation);
            await _context.SaveChangesAsync();
            return true;
        }

        private async Task<ChatConversation> GetOrCreateConversationAsync(string? conversationId, string userId)
        {
            if (!string.IsNullOrEmpty(conversationId))
            {
                var existingConversation = await _context.ChatConversations
                    .FirstOrDefaultAsync(c => c.Id == conversationId && c.UserId == userId);

                if (existingConversation != null)
                    return existingConversation;
            }

            var newConversation = new ChatConversation
            {
                Id = Guid.NewGuid().ToString(),
                Title = "New Conversation",
                UserId = userId,
                DateCreated = DateTime.UtcNow,
                DateModified = DateTime.UtcNow
            };

            _context.ChatConversations.Add(newConversation);
            await _context.SaveChangesAsync();

            return newConversation;
        }

        private async Task SaveConversationToS3Async(string conversationId)
        {
            var messages = await _context.ChatMessages
                .Where(m => m.ConversationId == conversationId)
                .OrderBy(m => m.Timestamp)
                .ToListAsync();

            var conversationData = new
            {
                ConversationId = conversationId,
                Messages = messages.Select(m => new { m.Role, m.Content, m.Timestamp })
            };

            var json = System.Text.Json.JsonSerializer.Serialize(conversationData, new System.Text.Json.JsonSerializerOptions
            {
                WriteIndented = true
            });

            using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(json));
            var s3Key = await _s3Service.UploadFileAsync(stream, $"conversation-{conversationId}.json", "application/json");

            var conversation = await _context.ChatConversations.FindAsync(conversationId);
            if (conversation != null)
            {
                conversation.S3Key = s3Key;
                await _context.SaveChangesAsync();
            }
        }
    }
}
