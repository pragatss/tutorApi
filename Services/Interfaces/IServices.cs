using TutorAPI.Models;
using TutorAPI.Models.DTOs;

namespace TutorAPI.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto);
        Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
        Task<AuthResponseDto> RefreshTokenAsync(string refreshToken);
        Task LogoutAsync(string userId);
    }

    public interface IDocumentService
    {
        Task<IEnumerable<DocumentDto>> GetUserDocumentsAsync(string userId);
        Task<DocumentDto?> GetDocumentByIdAsync(string documentId, string userId);
        Task<DocumentDto> CreateDocumentAsync(CreateDocumentDto createDto, string userId);
        Task<DocumentDto?> UpdateDocumentAsync(string documentId, UpdateDocumentDto updateDto, string userId);
        Task<bool> DeleteDocumentAsync(string documentId, string userId);
        Task<IEnumerable<DocumentDto>> GetDocumentsByFolderAsync(string folderId, string userId);
        Task<bool> MoveDocumentsAsync(List<string> documentIds, string? targetFolderId, string userId);
        Task<string> UploadDocumentAsync(IFormFile file, string userId, string? folderId = null);
        Task<Stream?> DownloadDocumentAsync(string documentId, string userId);
    }

    public interface IFolderService
    {
        Task<IEnumerable<FolderDto>> GetUserFoldersAsync(string userId);
        Task<FolderDto?> GetFolderByIdAsync(string folderId, string userId);
        Task<FolderDto> CreateFolderAsync(CreateFolderDto createDto, string userId);
        Task<FolderDto?> UpdateFolderAsync(string folderId, CreateFolderDto updateDto, string userId);
        Task<bool> DeleteFolderAsync(string folderId, string userId);
        Task<FolderTreeDto> GetFolderTreeAsync(string userId);
    }

    public interface ICalendarService
    {
        Task<IEnumerable<CalendarEventDto>> GetUserEventsAsync(string userId);
        Task<IEnumerable<CalendarEventDto>> GetEventsByDateRangeAsync(string userId, DateTime startDate, DateTime endDate);
        Task<CalendarEventDto?> GetEventByIdAsync(string eventId, string userId);
        Task<CalendarEventDto> CreateEventAsync(CreateCalendarEventDto createDto, string userId);
        Task<CalendarEventDto?> UpdateEventAsync(string eventId, CreateCalendarEventDto updateDto, string userId);
        Task<bool> DeleteEventAsync(string eventId, string userId);
    }

    public interface IChatService
    {
        Task<ChatResponseDto> ChatAsync(ChatRequestDto request, string userId);
        Task<IEnumerable<ChatConversation>> GetUserConversationsAsync(string userId);
        Task<List<ChatMessage>> GetConversationMessagesAsync(string conversationId, string userId);
        Task<bool> DeleteConversationAsync(string conversationId, string userId);
    }

    public interface IAIService
    {
        Task<AIOperationResponseDto> ProcessDocumentsAsync(AIOperationRequestDto request, string userId);
        Task<string> GenerateReviewDocumentAsync(List<ChatMessageDto> messages, string userId);
    }

    public interface IS3Service
    {
        Task<string> UploadFileAsync(Stream fileStream, string fileName, string contentType);
        Task<Stream?> DownloadFileAsync(string key);
        Task<bool> DeleteFileAsync(string key);
        Task<string> GetPresignedUrlAsync(string key, TimeSpan expiration);
    }

    public interface IOpenAIService
    {
        Task<string> GenerateChatResponseAsync(List<ChatMessageDto> messages);
        Task<string> ProcessDocumentsWithAIAsync(string operation, List<Document> documents, string? customPrompt = null);
        Task<string> GenerateReviewFromMessagesAsync(List<ChatMessageDto> messages);
    }
}
