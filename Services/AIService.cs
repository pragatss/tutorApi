using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TutorAPI.Data;
using TutorAPI.Models.DTOs;
using TutorAPI.Services.Interfaces;

namespace TutorAPI.Services
{
    public class AIService : IAIService
    {
        private readonly ApplicationDbContext _context;
        private readonly IOpenAIService _openAIService;
        private readonly IMapper _mapper;

        public AIService(ApplicationDbContext context, IOpenAIService openAIService, IMapper mapper)
        {
            _context = context;
            _openAIService = openAIService;
            _mapper = mapper;
        }

        public async Task<AIOperationResponseDto> ProcessDocumentsAsync(AIOperationRequestDto request, string userId)
        {
            var documents = await _context.Documents
                .Where(d => request.DocumentIds.Contains(d.Id) && d.UserId == userId)
                .ToListAsync();

            if (documents.Count != request.DocumentIds.Count)
            {
                throw new ArgumentException("One or more documents not found or not accessible.");
            }

            var result = await _openAIService.ProcessDocumentsWithAIAsync(
                request.Operation,
                documents,
                request.CustomPrompt);

            return new AIOperationResponseDto
            {
                Result = result,
                Operation = request.Operation,
                ProcessedDocuments = documents.Select(d => d.Title).ToList()
            };
        }

        public async Task<string> GenerateReviewDocumentAsync(List<ChatMessageDto> messages, string userId)
        {
            return await _openAIService.GenerateReviewFromMessagesAsync(messages);
        }
    }
}
