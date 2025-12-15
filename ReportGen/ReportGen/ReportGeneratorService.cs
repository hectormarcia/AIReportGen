namespace ReportGen
{
    using System.Net.Http.Headers;
    using System.Text;
    using System.Text.Json;
    using Microsoft.Extensions.Options;

    public class ReportGeneratorService
    {
        private readonly HttpClient _httpClient;
        private readonly OpenAiOptions _options;

        public ReportGeneratorService(HttpClient httpClient, IOptions<OpenAiOptions> options)
        {
            _httpClient = httpClient;
            _options = options.Value;

            _httpClient.BaseAddress = new Uri("https://api.openai.com/");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _options.ApiKey);
        }

        private record ChatMessage(string role, string content);

        private record ChatRequest(string model, ChatMessage[] messages);

        private record ChatChoice(ChatMessage message);

        private record ChatResponse(ChatChoice[] choices);

        public async Task<string> GenerateReportHtmlAsync(
            string siteName,
            string assetName,
            string technicianName,
            string notes,
            string csvContent)
        {
            var userPrompt = PromptBuilder.BuildUserPrompt(
                siteName,
                assetName,
                technicianName,
                notes,
                csvContent
            );

            var requestBody = new ChatRequest(
                model: _options.Model,
                messages: new[]
                {
                new ChatMessage("system", PromptBuilder.SystemPrompt),
                new ChatMessage("user", userPrompt)
                }
            );

            var json = JsonSerializer.Serialize(requestBody);
            using var content = new StringContent(json, Encoding.UTF8, "application/json");

            using var response = await _httpClient.PostAsync("v1/chat/completions", content);
            response.EnsureSuccessStatusCode();

            using var responseStream = await response.Content.ReadAsStreamAsync();

            var responseJson = await JsonSerializer.DeserializeAsync<JsonElement>(responseStream);

            // Adjust path if OpenAI changes the schema slightly
            var firstChoice = responseJson
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            return firstChoice ?? "<p>No content generated.</p>";
        }
    }

}
