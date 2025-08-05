using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TutorAPI.Data;
using TutorAPI.Models;
using TutorAPI.Models.DTOs;
using TutorAPI.Services.Interfaces;

namespace TutorAPI.Services
{
    public class FolderService : IFolderService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public FolderService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<FolderDto>> GetUserFoldersAsync(string userId)
        {
            var folders = await _context.Folders
                .Where(f => f.UserId == userId)
                .OrderBy(f => f.Name)
                .ToListAsync();

            return _mapper.Map<IEnumerable<FolderDto>>(folders);
        }

        public async Task<FolderDto?> GetFolderByIdAsync(string folderId, string userId)
        {
            var folder = await _context.Folders
                .FirstOrDefaultAsync(f => f.Id == folderId && f.UserId == userId);

            return folder != null ? _mapper.Map<FolderDto>(folder) : null;
        }

        public async Task<FolderDto> CreateFolderAsync(CreateFolderDto createDto, string userId)
        {
            var folder = _mapper.Map<Folder>(createDto);
            folder.Id = Guid.NewGuid().ToString();
            folder.UserId = userId;
            folder.DateCreated = DateTime.UtcNow;
            folder.DateModified = DateTime.UtcNow;

            _context.Folders.Add(folder);
            await _context.SaveChangesAsync();

            return _mapper.Map<FolderDto>(folder);
        }

        public async Task<FolderDto?> UpdateFolderAsync(string folderId, CreateFolderDto updateDto, string userId)
        {
            var folder = await _context.Folders
                .FirstOrDefaultAsync(f => f.Id == folderId && f.UserId == userId);

            if (folder == null)
                return null;

            folder.Name = updateDto.Name;
            folder.ParentId = updateDto.ParentId;
            folder.Color = updateDto.Color;
            folder.Description = updateDto.Description;
            folder.Category = updateDto.Category;
            folder.DateModified = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return _mapper.Map<FolderDto>(folder);
        }

        public async Task<bool> DeleteFolderAsync(string folderId, string userId)
        {
            var folder = await _context.Folders
                .FirstOrDefaultAsync(f => f.Id == folderId && f.UserId == userId);

            if (folder == null)
                return false;

            // Check if folder has children or documents
            var hasChildren = await _context.Folders.AnyAsync(f => f.ParentId == folderId);
            var hasDocuments = await _context.Documents.AnyAsync(d => d.FolderId == folderId);

            if (hasChildren || hasDocuments)
            {
                throw new InvalidOperationException("Cannot delete folder that contains subfolders or documents.");
            }

            _context.Folders.Remove(folder);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<FolderTreeDto> GetFolderTreeAsync(string userId)
        {
            var folders = await _context.Folders
                .Where(f => f.UserId == userId)
                .ToListAsync();

            var documents = await _context.Documents
                .Where(d => d.UserId == userId)
                .ToListAsync();

            var rootFolders = folders.Where(f => string.IsNullOrEmpty(f.ParentId)).ToList();
            var folderTree = new FolderTreeDto
            {
                Id = "root",
                Name = "Root",
                DateCreated = DateTime.UtcNow,
                DateModified = DateTime.UtcNow,
                Children = BuildFolderTree(rootFolders, folders, documents),
                Documents = _mapper.Map<List<DocumentDto>>(documents.Where(d => string.IsNullOrEmpty(d.FolderId)))
            };

            return folderTree;
        }

        private List<FolderTreeDto> BuildFolderTree(List<Folder> currentLevelFolders, List<Folder> allFolders, List<Document> allDocuments)
        {
            var result = new List<FolderTreeDto>();

            foreach (var folder in currentLevelFolders)
            {
                var folderDto = _mapper.Map<FolderTreeDto>(folder);
                var childFolders = allFolders.Where(f => f.ParentId == folder.Id).ToList();
                var folderDocuments = allDocuments.Where(d => d.FolderId == folder.Id).ToList();

                folderDto.Children = BuildFolderTree(childFolders, allFolders, allDocuments);
                folderDto.Documents = _mapper.Map<List<DocumentDto>>(folderDocuments);

                result.Add(folderDto);
            }

            return result;
        }
    }
}
