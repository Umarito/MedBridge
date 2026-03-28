using Application.DTOs.Ai;

namespace Application.Interfaces.Services;

public interface IAiService
{
    Task<AiResponse> GenerateResponseAsync(AiPromptRequest request);
}