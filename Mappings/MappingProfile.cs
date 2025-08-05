using AutoMapper;
using TutorAPI.Models;
using TutorAPI.Models.DTOs;

namespace TutorAPI.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // User mappings
            CreateMap<ApplicationUser, UserDto>();

            // Document mappings
            CreateMap<Document, DocumentDto>()
                .ForMember(dest => dest.Size, opt => opt.MapFrom(src => FormatFileSize(src.Size)));
            CreateMap<CreateDocumentDto, Document>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(dest => dest.DateCreated, opt => opt.Ignore())
                .ForMember(dest => dest.DateModified, opt => opt.Ignore())
                .ForMember(dest => dest.Size, opt => opt.Ignore())
                .ForMember(dest => dest.S3Key, opt => opt.Ignore())
                .ForMember(dest => dest.MimeType, opt => opt.Ignore());

            // Folder mappings
            CreateMap<Folder, FolderDto>();
            CreateMap<CreateFolderDto, Folder>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(dest => dest.DateCreated, opt => opt.Ignore())
                .ForMember(dest => dest.DateModified, opt => opt.Ignore());
            CreateMap<Folder, FolderTreeDto>()
                .ForMember(dest => dest.Children, opt => opt.Ignore())
                .ForMember(dest => dest.Documents, opt => opt.Ignore());

            // Calendar event mappings
            CreateMap<CalendarEvent, CalendarEventDto>();
            CreateMap<CreateCalendarEventDto, CalendarEvent>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(dest => dest.DateCreated, opt => opt.Ignore());

            // Chat mappings
            CreateMap<ChatMessage, ChatMessageDto>()
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role))
                .ForMember(dest => dest.Content, opt => opt.MapFrom(src => src.Content));
        }

        private static string FormatFileSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB", "TB" };
            double len = bytes;
            int order = 0;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len = len / 1024;
            }
            return $"{len:0.##} {sizes[order]}";
        }
    }
}
