using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MessagesController : ControllerBase
{
    private readonly IMessageService _service;

    public MessagesController(IMessageService service) => _service = service;

    [HttpGet("consultation/{consultationId}")]
    [Authorize(Roles = "Admin, Doctor, Patient")]
    public async Task<IActionResult> GetByConsultationId(int consultationId, [FromQuery] int page = 1, [FromQuery] int size = 10)
    {
        var result = await _service.GetByConsultationIdAsync(consultationId, page, size);
        return Ok(result);
    }

    [HttpGet("consultation/{consultationId}/latest/{count}")]
    [Authorize(Roles = "Admin, Doctor, Patient")]
    public async Task<IActionResult> GetLatest(int consultationId, int count)
    {
        var result = await _service.GetLatestAsync(consultationId, count);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin, Doctor, Patient")]
    public async Task<IActionResult> Create(InsertMessageDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPatch("consultation/{consultationId}/read/{readerId}")]
    [Authorize(Roles = "Admin, Doctor, Patient")]
    public async Task<IActionResult> MarkAsRead(int consultationId, string readerId)
    {
        var result = await _service.MarkAsReadAsync(consultationId, readerId);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("consultation/{consultationId}/unread/{userId}")]
    [Authorize(Roles = "Admin, Doctor, Patient")]
    public async Task<IActionResult> GetUnreadCount(int consultationId, string userId)
    {
        var result = await _service.GetUnreadCountAsync(consultationId, userId);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin, Doctor, Patient")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("{id}/exists")]
    [Authorize(Roles = "Admin, Doctor, Patient")]
    public async Task<IActionResult> Exists(int id)
    {
        var result = await _service.ExistsAsync(id);
        return Ok(result);
    }
}
