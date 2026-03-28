using Application.DTOs.Ai;
using Application.Interfaces.Services;
using Google.GenAI;
using Microsoft.Extensions.Options;
using WebApi.Entities;

namespace Application.Services;

public class AiService : IAiService
{
    private readonly GeminiSettings _settings;

    public AiService(IOptions<GeminiSettings> settings)
    {
        _settings = settings.Value;
    }

    public async Task<AiResponse> GenerateResponseAsync(AiPromptRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Prompt))
        {
            return new AiResponse { Response = "Prompt cannot be empty." };
        }

        var apiKey = _settings.ApiKey;
        var modelName = _settings.Model;

        var client = new Client(apiKey: apiKey);

        var generation = await client.Models.GenerateContentAsync(
            model: modelName,
            contents: request.Prompt
        );

        var text = generation?.Candidates?.FirstOrDefault()?.Content?.Parts?.FirstOrDefault()?.Text;

        return new AiResponse
        {
            Response = text ?? "No response generated."
        };
    }
}