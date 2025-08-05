using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace TutorAPI.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        public DateTime DateCreated { get; set; } = DateTime.UtcNow;

        public DateTime LastLoginDate { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;
    }

    public class Document
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string? Content { get; set; }

        public DateTime DateCreated { get; set; } = DateTime.UtcNow;

        public DateTime DateModified { get; set; } = DateTime.UtcNow;

        public long Size { get; set; }

        [Required]
        public DocumentType Type { get; set; }

        public string? FolderId { get; set; }

        public List<string> Tags { get; set; } = new List<string>();

        public string? Category { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        public string? S3Key { get; set; }

        public string? MimeType { get; set; }
    }

    public class Folder
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public string Name { get; set; } = string.Empty;

        public string? ParentId { get; set; }

        public DateTime DateCreated { get; set; } = DateTime.UtcNow;

        public DateTime DateModified { get; set; } = DateTime.UtcNow;

        public string? Color { get; set; }

        public string? Description { get; set; }

        public string? Category { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;
    }

    public class CalendarEvent
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public string Title { get; set; } = string.Empty;

        public DateTime Date { get; set; }

        public EventPriority Priority { get; set; }

        public string? Description { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        public DateTime DateCreated { get; set; } = DateTime.UtcNow;
    }

    public class ChatConversation
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        public string? Title { get; set; }

        public DateTime DateCreated { get; set; } = DateTime.UtcNow;

        public DateTime DateModified { get; set; } = DateTime.UtcNow;

        [Required]
        public string UserId { get; set; } = string.Empty;

        public string? S3Key { get; set; }
    }

    public class ChatMessage
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public string Content { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = string.Empty; // user, assistant, system

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        [Required]
        public string ConversationId { get; set; } = string.Empty;
    }

    public enum DocumentType
    {
        PDF,
        Markdown,
        Text,
        Word
    }

    public enum EventPriority
    {
        Low,
        Medium,
        High
    }
}
