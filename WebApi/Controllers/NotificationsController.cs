using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly INotificationService _service;

    public NotificationsController(INotificationService service) => _service = service;

    [HttpGet("user/{userId}")]
    [Authorize(Roles = "Admin, Doctor, Patient, User")]
    public async Task<IActionResult> GetByUser(string userId, [FromQuery] int page = 1, [FromQuery] int size = 10)
    {
        var result = await _service.GetByUserAsync(userId, page, size);
        return Ok(result);
    }

    [HttpGet("user/{userId}/unread")]
    [Authorize(Roles = "Admin, Doctor, Patient, User")]
    public async Task<IActionResult> GetUnreadCount(string userId)
    {
        var result = await _service.GetUnreadCountAsync(userId);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(InsertNotificationDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost("range")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateRange(IEnumerable<Notification> items)
    {
        var result = await _service.CreateRangeAsync(items);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPatch("{id}/read")]
    [Authorize(Roles = "Admin, Doctor, Patient, User")]
    public async Task<IActionResult> MarkAsRead(int id)
    {
        var result = await _service.MarkAsReadAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPatch("user/{userId}/read-all")]
    [Authorize(Roles = "Admin, Doctor, Patient, User")]
    public async Task<IActionResult> MarkAllAsRead(string userId)
    {
        var result = await _service.MarkAllAsReadAsync(userId);
        return StatusCode(result.StatusCode, result);
    }
}
