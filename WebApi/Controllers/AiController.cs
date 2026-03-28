using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.Interfaces.Services;
using Application.DTOs.Ai;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AiController : ControllerBase
{
    private readonly IAiService _service;

    public AiController(IAiService service) => _service = service;

    [HttpPost("generate")]
    [Authorize(Roles = "Admin, Doctor, Patient")]
    public async Task<IActionResult> GenerateResponse([FromBody] AiPromptRequest request)
    {
        var result = await _service.GenerateResponseAsync(request);
        return Ok(result);
    }
}