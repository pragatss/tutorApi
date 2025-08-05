using System.Text;
using System.Text.Json;
using TutorAPI.Models;
using TutorAPI.Models.DTOs;
using TutorAPI.Services.Interfaces;

namespace TutorAPI.Services
{
    public class OpenAIService : IOpenAIService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly string _apiKey;

        public OpenAIService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _apiKey = _configuration["OpenAI:ApiKey"] ?? throw new InvalidOperationException("OpenAI API key not configured");

            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "TutorAPI/1.0");
        }

        public async Task<string> GenerateChatResponseAsync(List<ChatMessageDto> messages)
        {
            var systemMessage = new { role = "system", content = "You are an AI tutor, focused on providing educational assistance. Explain concepts clearly, use examples when helpful, and encourage critical thinking. If you don't know something, admit it rather than making up information." };

            var chatMessages = new List<object> { systemMessage };

            foreach (var message in messages)
            {
                chatMessages.Add(new { role = message.Role.ToLower(), content = message.Content });
            }

            var requestBody = new
            {
                model = "gpt-4",
                messages = chatMessages,
                temperature = 0.7,
                max_tokens = 1000
            };

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("https://api.openai.com/v1/chat/completions", content);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            var openAIResponse = JsonSerializer.Deserialize<OpenAIResponse>(responseContent);

            return openAIResponse?.Choices?.FirstOrDefault()?.Message?.Content ?? "No response generated";
        }

        public async Task<string> ProcessDocumentsWithAIAsync(string operation, List<Document> documents, string? customPrompt = null)
        {
            var combinedContent = string.Join("\n\n---\n\n", documents.Select(doc =>
                $"Document: {doc.Title}\nContent: {doc.Content}"));

            var systemPrompt = operation.ToLower() switch
            {
                "generate-questions" => "You are an educational AI that creates comprehensive practice questions from study materials. Generate a variety of question types including multiple choice, short answer, and essay questions.",
                "combine-documents" => "You are an AI that creates comprehensive study guides by combining multiple documents into a well-organized, coherent format.",
                "create-summary" => "You are an AI that creates concise, informative summaries that capture the essential information from multiple documents.",
                "extract-key-points" => "You are an AI that identifies and extracts the most important concepts, formulas, definitions, and key points from educational materials.",
                _ => "You are an educational AI assistant that helps process study materials."
            };

            var userPrompt = operation.ToLower() switch
            {
                "generate-questions" => $"Based on the following documents, create a set of practice questions that test understanding of the key concepts. Include different difficulty levels and question types.\n\n{combinedContent}",
                "combine-documents" => $"Combine the following documents into a comprehensive study guide. Organize the content logically, remove duplicates, and create clear sections with headings.\n\n{combinedContent}",
                "create-summary" => $"Create a comprehensive summary of the following documents. Focus on the main ideas, key concepts, and important details.\n\n{combinedContent}",
                "extract-key-points" => $"Extract and list the key points, important concepts, definitions, and formulas from the following documents. Organize them in a clear, structured format.\n\n{combinedContent}",
                _ => $"Process the following documents according to the operation: {operation}\n\n{combinedContent}"
            };

            if (!string.IsNullOrEmpty(customPrompt))
            {
                userPrompt += $"\n\nAdditional instructions: {customPrompt}";
            }

            var chatMessages = new List<object>
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = userPrompt }
            };

            var requestBody = new
            {
                model = "gpt-4",
                messages = chatMessages,
                temperature = 0.7,
                max_tokens = 2000
            };

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("https://api.openai.com/v1/chat/completions", content);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            var openAIResponse = JsonSerializer.Deserialize<OpenAIResponse>(responseContent);

            return openAIResponse?.Choices?.FirstOrDefault()?.Message?.Content ?? "No response generated";
        }

        public async Task<string> GenerateReviewFromMessagesAsync(List<ChatMessageDto> messages)
        {
            var systemPrompt = @"You are an AI tutor assistant that creates educational review documents. 
Based on the conversation provided, create a well-structured study guide that:
1. Identifies the main topics covered
2. Provides clear explanations of key concepts
3. Includes examples when applicable
4. Lists important points to remember
5. Adds relevant practice questions with answers if appropriate

Format your response in markdown with clear headings, bullet points, and sections.";

            var chatMessages = new List<object>
            {
                new { role = "system", content = systemPrompt }
            };

            foreach (var message in messages)
            {
                chatMessages.Add(new { role = message.Role.ToLower(), content = message.Content });
            }

            chatMessages.Add(new { role = "user", content = "Please generate a comprehensive review document based on our conversation above." });

            var requestBody = new
            {
                model = "gpt-4",
                messages = chatMessages,
                temperature = 0.7,
                max_tokens = 2000
            };

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("https://api.openai.com/v1/chat/completions", content);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            var openAIResponse = JsonSerializer.Deserialize<OpenAIResponse>(responseContent);

            return openAIResponse?.Choices?.FirstOrDefault()?.Message?.Content ?? "No response generated";
        }
    }

    // OpenAI API Response models
    public class OpenAIResponse
    {
        public List<OpenAIChoice>? Choices { get; set; }
    }

    public class OpenAIChoice
    {
        public OpenAIMessage? Message { get; set; }
    }

    public class OpenAIMessage
    {
        public string? Content { get; set; }
    }
}
