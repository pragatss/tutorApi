using System.ComponentModel.DataAnnotations;

namespace TutorAPI.Models.DTOs
{
    public class RegisterDto
    {
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 6)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [Compare("Password")]
        public string ConfirmPassword { get; set; } = string.Empty;

        public bool AgreeToTerms { get; set; }
    }

    public class LoginDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }

    public class AuthResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime Expiration { get; set; }
        public UserDto User { get; set; } = new();
    }

    public class UserDto
    {
        public string Id { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime DateCreated { get; set; }
        public DateTime LastLoginDate { get; set; }
    }

    public class DocumentDto
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? Content { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime DateModified { get; set; }
        public string Size { get; set; } = string.Empty;
        public DocumentType Type { get; set; }
        public string? FolderId { get; set; }
        public List<string> Tags { get; set; } = new();
        public string? Category { get; set; }
    }

    public class CreateDocumentDto
    {
        [Required]
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? Content { get; set; }
        public DocumentType Type { get; set; }
        public string? FolderId { get; set; }
        public List<string> Tags { get; set; } = new();
        public string? Category { get; set; }
    }

    public class UpdateDocumentDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Content { get; set; }
        public DocumentType? Type { get; set; }
        public string? FolderId { get; set; }
        public List<string>? Tags { get; set; }
        public string? Category { get; set; }
    }

    public class FolderDto
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? ParentId { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime DateModified { get; set; }
        public string? Color { get; set; }
        public string? Description { get; set; }
        public string? Category { get; set; }
    }

    public class CreateFolderDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        public string? ParentId { get; set; }
        public string? Color { get; set; }
        public string? Description { get; set; }
        public string? Category { get; set; }
    }

    public class CalendarEventDto
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public EventPriority Priority { get; set; }
        public string? Description { get; set; }
        public DateTime DateCreated { get; set; }
    }

    public class CreateCalendarEventDto
    {
        [Required]
        public string Title { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public EventPriority Priority { get; set; }
        public string? Description { get; set; }
    }

    public class ChatMessageDto
    {
        public string Role { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }

    public class ChatRequestDto
    {
        public List<ChatMessageDto> Messages { get; set; } = new();
        public string? ConversationId { get; set; }
    }

    public class ChatResponseDto
    {
        public string Content { get; set; } = string.Empty;
        public string Role { get; set; } = "assistant";
        public string ConversationId { get; set; } = string.Empty;
    }

    public class AIOperationRequestDto
    {
        [Required]
        public string Operation { get; set; } = string.Empty;
        [Required]
        public List<string> DocumentIds { get; set; } = new();
        public string? CustomPrompt { get; set; }
    }

    public class AIOperationResponseDto
    {
        public string Result { get; set; } = string.Empty;
        public string Operation { get; set; } = string.Empty;
        public List<string> ProcessedDocuments { get; set; } = new();
    }

    public class FolderTreeDto
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? ParentId { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime DateModified { get; set; }
        public string? Color { get; set; }
        public string? Description { get; set; }
        public string? Category { get; set; }
        public List<FolderTreeDto> Children { get; set; } = new();
        public List<DocumentDto> Documents { get; set; } = new();
    }
}
