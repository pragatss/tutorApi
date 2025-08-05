using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TutorAPI.Data;
using TutorAPI.Models;
using TutorAPI.Models.DTOs;
using TutorAPI.Services.Interfaces;

namespace TutorAPI.Services
{
    public class DocumentService : IDocumentService
    {
        private readonly ApplicationDbContext _context;
        private readonly IS3Service _s3Service;
        private readonly IMapper _mapper;

        public DocumentService(ApplicationDbContext context, IS3Service s3Service, IMapper mapper)
        {
            _context = context;
            _s3Service = s3Service;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DocumentDto>> GetUserDocumentsAsync(string userId)
        {
            var documents = await _context.Documents
                .Where(d => d.UserId == userId)
                .OrderByDescending(d => d.DateModified)
                .ToListAsync();

            return _mapper.Map<IEnumerable<DocumentDto>>(documents);
        }

        public async Task<DocumentDto?> GetDocumentByIdAsync(string documentId, string userId)
        {
            var document = await _context.Documents
                .FirstOrDefaultAsync(d => d.Id == documentId && d.UserId == userId);

            return document != null ? _mapper.Map<DocumentDto>(document) : null;
        }

        public async Task<DocumentDto> CreateDocumentAsync(CreateDocumentDto createDto, string userId)
        {
            var document = _mapper.Map<Document>(createDto);
            document.Id = Guid.NewGuid().ToString();
            document.UserId = userId;
            document.DateCreated = DateTime.UtcNow;
            document.DateModified = DateTime.UtcNow;

            _context.Documents.Add(document);
            await _context.SaveChangesAsync();

            return _mapper.Map<DocumentDto>(document);
        }

        public async Task<DocumentDto?> UpdateDocumentAsync(string documentId, UpdateDocumentDto updateDto, string userId)
        {
            var document = await _context.Documents
                .FirstOrDefaultAsync(d => d.Id == documentId && d.UserId == userId);

            if (document == null)
                return null;

            // Update only provided fields
            if (!string.IsNullOrEmpty(updateDto.Title))
                document.Title = updateDto.Title;
            if (updateDto.Description != null)
                document.Description = updateDto.Description;
            if (updateDto.Content != null)
                document.Content = updateDto.Content;
            if (updateDto.Type.HasValue)
                document.Type = updateDto.Type.Value;
            if (updateDto.FolderId != null)
                document.FolderId = updateDto.FolderId;
            if (updateDto.Tags != null)
                document.Tags = updateDto.Tags;
            if (updateDto.Category != null)
                document.Category = updateDto.Category;

            document.DateModified = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return _mapper.Map<DocumentDto>(document);
        }

        public async Task<bool> DeleteDocumentAsync(string documentId, string userId)
        {
            var document = await _context.Documents
                .FirstOrDefaultAsync(d => d.Id == documentId && d.UserId == userId);

            if (document == null)
                return false;

            // Delete from S3 if exists
            if (!string.IsNullOrEmpty(document.S3Key))
            {
                await _s3Service.DeleteFileAsync(document.S3Key);
            }

            _context.Documents.Remove(document);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<DocumentDto>> GetDocumentsByFolderAsync(string folderId, string userId)
        {
            var documents = await _context.Documents
                .Where(d => d.FolderId == folderId && d.UserId == userId)
                .OrderByDescending(d => d.DateModified)
                .ToListAsync();

            return _mapper.Map<IEnumerable<DocumentDto>>(documents);
        }

        public async Task<bool> MoveDocumentsAsync(List<string> documentIds, string? targetFolderId, string userId)
        {
            var documents = await _context.Documents
                .Where(d => documentIds.Contains(d.Id) && d.UserId == userId)
                .ToListAsync();

            if (documents.Count != documentIds.Count)
                return false;

            foreach (var document in documents)
            {
                document.FolderId = targetFolderId;
                document.DateModified = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<string> UploadDocumentAsync(IFormFile file, string userId, string? folderId = null)
        {
            using var stream = file.OpenReadStream();
            var s3Key = await _s3Service.UploadFileAsync(stream, file.FileName, file.ContentType);

            var document = new Document
            {
                Id = Guid.NewGuid().ToString(),
                Title = Path.GetFileNameWithoutExtension(file.FileName),
                Description = $"Uploaded file: {file.FileName}",
                UserId = userId,
                FolderId = folderId,
                Size = file.Length,
                Type = GetDocumentTypeFromFileName(file.FileName),
                S3Key = s3Key,
                MimeType = file.ContentType,
                DateCreated = DateTime.UtcNow,
                DateModified = DateTime.UtcNow
            };

            _context.Documents.Add(document);
            await _context.SaveChangesAsync();

            return document.Id;
        }

        public async Task<Stream?> DownloadDocumentAsync(string documentId, string userId)
        {
            var document = await _context.Documents
                .FirstOrDefaultAsync(d => d.Id == documentId && d.UserId == userId);

            if (document?.S3Key == null)
                return null;

            return await _s3Service.DownloadFileAsync(document.S3Key);
        }

        private static DocumentType GetDocumentTypeFromFileName(string fileName)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            return extension switch
            {
                ".pdf" => DocumentType.PDF,
                ".md" => DocumentType.Markdown,
                ".txt" => DocumentType.Text,
                ".doc" or ".docx" => DocumentType.Word,
                _ => DocumentType.Text
            };
        }
    }
}
